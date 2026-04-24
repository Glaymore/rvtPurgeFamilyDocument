using rvtPurgeFamilyDocument.Commands;
using rvtPurgeFamilyDocument.Commands.Base;
using rvtPurgeFamilyDocument.Models;
using rvtPurgeFamilyDocument.Services;
using rvtPurgeFamilyDocument.ViewModels.Base;
using System.Threading.Tasks;
using System.Windows.Input;

namespace rvtPurgeFamilyDocument.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MainViewModel(RevitModel revitModel)
        {
            RevitModel = revitModel;
        }


        private RevitModel _revitModel;
        internal RevitModel RevitModel
        {
            get => _revitModel;
            set => Set(ref _revitModel, value);
        }


        public ICommand Command { get => new RelayCommand(e => OnCommandExecuted(e)); }
        private void OnCommandExecuted(object p)
        {

        }


        public AsyncRelayCommand AsyncCommand { get => new AsyncRelayCommand(OnAsyncCommandExecuted); }
        private async Task OnAsyncCommandExecuted()
        {
            await ExternalEventManager.Run(app => null);
        }
    }
}