using Autodesk.Revit.DB;

namespace rvtPurgeFamilyDocument.Models
{
    public class FamilyElement
    {
        public ElementId Id { get; private set; }
        public string Name { get; private set; }
        public ElementTypeEnum ElementType { get; set; }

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
    }
}
