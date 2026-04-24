using rvtPurgeFamilyDocument.Models;
using rvtPurgeFamilyDocument.ViewModels.Base;

namespace rvtPurgeFamilyDocument.ViewModels
{
    public class FamilyElementViewModel : BaseViewModel
    {
        #region Fields/Properties

        public FamilyElement FamilyElement { get; private set; }
        public string Name => FamilyElement.Name;

        private bool _isChecked = false;
        public bool IsChecked
        {
            get => _isChecked;
            set => Set(ref _isChecked, value);
        }

        #endregion

        #region Constructors

        public FamilyElementViewModel(FamilyElement familyElement)
        {
            FamilyElement = familyElement;
        }

        #endregion
    }
}
