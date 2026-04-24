using Autodesk.Revit.UI;
using rvtPurgeFamilyDocument.Commands;
using rvtPurgeFamilyDocument.Models;
using rvtPurgeFamilyDocument.Services;
using rvtPurgeFamilyDocument.ViewModels.Base;
using rvtPurgeFamilyDocument.Views.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Documents;
using System.Windows.Input;

namespace rvtPurgeFamilyDocument.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        #region Constructors

        public MainWindowViewModel(RevitService revitService, string commandName)
        {
            _revitService = revitService;
            _commandName = commandName;

            GetFamilyElementGroups();
        }

        #endregion


        #region Fields/Properties

        private readonly RevitService _revitService;

        private readonly string _commandName;

        private ObservableCollection<FamilyElementGroupViewModel> _familyElements;
        public ObservableCollection<FamilyElementGroupViewModel> FamilyElementGroups
        {
            get => _familyElements;
            set => Set(ref _familyElements, value);
        }

        private IList _selectedFamilyElements;
        public IList SelectedFamilyElements
        {
            get => _selectedFamilyElements;
            set => Set(ref _selectedFamilyElements, value);
        }

        #endregion

        #region Methods/Commands

        public event EventHandler OnRequestShowDialog;


        public event EventHandler OnRequestHide;


        public event EventHandler OnRequestClose;


        private void GetFamilyElementGroups()
        {
            FamilyElementGroups = new ObservableCollection<FamilyElementGroupViewModel>();

            foreach (var group in _revitService.GetFamilyElements().GroupBy(e => e.ElementType))
            {
                FamilyElementGroups.Add(
                    new FamilyElementGroupViewModel(
                        group.Key,
                        group.Select(e => new FamilyElementViewModel(e)).ToList()
                        )
                    );
            }
        }


        public ICommand CloseCommand { get => new RelayCommand(e => OnCloseCommandExecuted()); }
        private void OnCloseCommandExecuted()
        {
            OnRequestClose(this, EventArgs.Empty);
        }


        public ICommand SetCheckedFamilyElementsCommand { get => new RelayCommand(e => OnSetCheckedFamilyElementsCommandExecuted(e)); }
        private void OnSetCheckedFamilyElementsCommandExecuted(object p)
        {
            FamilyElementViewModel sourceFamilyElement = p as FamilyElementViewModel;

            bool value = !sourceFamilyElement.IsChecked;

            if (SelectedFamilyElements?.Contains(sourceFamilyElement) == true)
            {
                foreach (object selectedObject in SelectedFamilyElements)
                {
                    if (selectedObject is FamilyElementViewModel selectedFamilyElement)
                    {
                        selectedFamilyElement.IsChecked = value;
                    }
                }
            }
            else
            {
                sourceFamilyElement.IsChecked = value;
            }
        }


        public ICommand RemoveElementsCommand { get => new RelayCommand(e => OnRemoveElementsCommandExecuted(e)); }
        private void OnRemoveElementsCommandExecuted(object p)
        {
            List<FamilyElement> checkedFamilyElement =
                FamilyElementGroups
                .SelectMany(g => g.FamilyElements)
                .Where(e => e.IsChecked)
                .Select(e => e.FamilyElement)
                .ToList();

            if (!checkedFamilyElement.Any())
            {
                new MessageWindow(_commandName, "Отметьте элементы для удаления.").ShowDialog();
                return;
            }

            try
            {
                OnRequestHide(this, EventArgs.Empty);

                _revitService.DeleteElements(checkedFamilyElement);

                GetFamilyElementGroups();

                OnRequestShowDialog(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                new MessageWindow(_commandName, ex.Message + "\n\n" + ex.StackTrace).ShowDialog();
            }
        }

        #endregion
    }
}