using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using rvtPurgeFamilyDocument.Services;
using rvtPurgeFamilyDocument.ViewModels;
using rvtPurgeFamilyDocument.Views.Windows;
using System;

namespace rvtPurgeFamilyDocument
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]

    public class Command : IExternalCommand
    {
        private static UIApplication _uiapp;
        private static Document _doc;

        private readonly string _commandName = "Установить изменение";

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uiapp = commandData.Application;
            _doc = _uiapp.ActiveUIDocument.Document;

            try
            {
                if (!_doc.IsFamilyDocument)
                {
                    new MessageWindow(_commandName, "Функция доступна только для семейств!").ShowDialog();
                    return Result.Cancelled;
                }

                RevitService revitService = new RevitService(_doc, _commandName);

                MainWindow mainWindow = new MainWindow(_commandName);
                MainWindowViewModel mainWindowViewModel = new MainWindowViewModel(revitService, _commandName);
                mainWindow.DataContext = mainWindowViewModel;
                mainWindowViewModel.OnRequestShowDialog += (s, e) => mainWindow.ShowDialog();
                mainWindowViewModel.OnRequestHide += (s, e) => mainWindow.Hide();
                mainWindowViewModel.OnRequestClose += (s, e) => mainWindow.Close();
                mainWindow.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                new MessageWindow(_commandName, ex.Message + "\n\n" + ex.StackTrace).ShowDialog();
                return Result.Cancelled;
            }
        }
    }
}
