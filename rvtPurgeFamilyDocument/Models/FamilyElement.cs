using Autodesk.Revit.DB;

namespace rvtPurgeFamilyDocument.Models
{
    public class FamilyElement
    {
        #region Fields/Properties

        public ElementId Id { get; private set; }
        public string Name { get; private set; }
        public ElementTypeEnum ElementType { get; private set; }

        #endregion

        #region Constructors

        public FamilyElement(Element element, ElementTypeEnum elementType)
        {
            Id = element.Id;
            Name = element.Name;
            ElementType = elementType;
        }


        public FamilyElement(ElementId id, string name, ElementTypeEnum elementType)
        {
            Id = id;
            Name = name;
            ElementType = elementType;
        }

        #endregion
    }
}
