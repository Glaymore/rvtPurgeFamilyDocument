using rvtPurgeFamilyDocument.Models;
using rvtPurgeFamilyDocument.ViewModels.Base;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace rvtPurgeFamilyDocument.ViewModels
{
    public class FamilyElementGroupViewModel : BaseViewModel
    {
        #region Fields/Properties

        public ElementTypeEnum ElementType { get; private set; }
        public string Name { get; private set; }
        public ObservableCollection<FamilyElementViewModel> FamilyElements { get; private set; }
        public int Count => FamilyElements.Count;

        public bool? IsCheckedAllElements
        {
            get => FamilyElements.All(f => (bool)f.IsChecked) ? true :
                   FamilyElements.All(f => (bool)!f.IsChecked) ? false : (bool?)null;
            set
            {
                if (value.HasValue)
                {
                    foreach (FamilyElementViewModel familyElement in FamilyElements)
                    {
                        familyElement.IsChecked = value.Value;
                    }
                }
                OnPropertyChanged();
            }
        }

        #endregion

        #region Constructors

        public FamilyElementGroupViewModel(ElementTypeEnum elementType, List<FamilyElementViewModel> familyElements)
        {
            ElementType = elementType;

            FamilyElements = new ObservableCollection<FamilyElementViewModel>(familyElements);

            foreach (FamilyElementViewModel familyElement in FamilyElements)
            {
                familyElement.PropertyChanged += (sender, e) =>
                {
                    if (e.PropertyName == nameof(FamilyElementViewModel.IsChecked))
                        OnPropertyChanged(nameof(this.IsCheckedAllElements));
                };
            }

            switch (elementType)
            {
                case ElementTypeEnum.Material:
                    Name = "Материалы";
                    break;
                case ElementTypeEnum.MaterialProperty:
                    Name = "Набор характеристик материала";
                    break;
                case ElementTypeEnum.FillPattern:
                    Name = "Штриховки";
                    break;
                case ElementTypeEnum.LinePattern:
                    Name = "Стили линий";
                    break;
                case ElementTypeEnum.SubCategory:
                    Name = "Подкатегории";
                    break;
                case ElementTypeEnum.SharedParameter:
                    Name = "Общие параметры";
                    break;
                case ElementTypeEnum.Family:
                    Name = "Вложенные семейства";
                    break;
                case ElementTypeEnum.SizeTable:
                    Name = "Таблицы поиска";
                    break;
                default:
                    Name = elementType.ToString();
                    break;
            }
        }

        #endregion
    }
}
