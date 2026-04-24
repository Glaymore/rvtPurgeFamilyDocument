using Autodesk.Revit.DB;
using System.Collections.Generic;
using System.Linq;

namespace rvtPurgeFamilyDocument.Models
{
    public class RevitModel
    {
        private Document _doc = null;

        private readonly string _commandName;


        public RevitModel(Document doc, string commandName)
        {
            _doc = doc;
            _commandName = commandName;
        }


        public List<FamilyElement> GetFamilyElements()
        {
            List<FamilyElement> familyElements = new List<FamilyElement>();

            familyElements.AddRange(
                new FilteredElementCollector(_doc)
                .OfCategory(BuiltInCategory.OST_Materials)
                .ToElements()
                .Select(e => new FamilyElement(e, ElementTypeEnum.Material))
                );

            familyElements.AddRange(
                new FilteredElementCollector(_doc)
                .OfClass(typeof(FillPatternElement))
                .ToElements()
                .Select(e => new FamilyElement(e, ElementTypeEnum.FillPattern))
                );

            familyElements.AddRange(
                new FilteredElementCollector(_doc)
                .OfClass(typeof(LinePatternElement))
                .ToElements()
                .Select(e => new FamilyElement(e, ElementTypeEnum.LinePattern))
                );


            foreach (Category objectStyle in _doc.Settings.Categories)
            {
                if (!objectStyle.SubCategories.IsEmpty)
                {
                    foreach (Category subCategory in objectStyle.SubCategories)
                    {
                        if (subCategory.Id.IntegerValue > 0)
                        {
                            familyElements.Add(
                                new FamilyElement(
                                    subCategory.Id,
                                    $"{subCategory.Name} | " +
                                    $"{subCategory.GetLineWeight(GraphicsStyleType.Projection).ToString() ?? "<null>"} | " +
                                    $"{subCategory.GetLineWeight(GraphicsStyleType.Cut).ToString() ?? "<null>"} | " +
                                    $"{subCategory.LineColor.ToString()} | " +
                                    $"{_doc.GetElement(subCategory.GetLinePatternId(GraphicsStyleType.Projection))?.Name.ToString() ?? "<built-in>"} | " +
                                    $"{subCategory.Material?.Name ?? "<null>"}",
                                    ElementTypeEnum.SubCategory
                                    )
                                );
                        }
                    }
                }
            }

            familyElements.AddRange(
                new FilteredElementCollector(_doc)
                .OfClass(typeof(SharedParameterElement))
                .ToElements()
                .Select(e => new FamilyElement(e, ElementTypeEnum.SharedParameter))
                );

            foreach (Family family in new FilteredElementCollector(_doc).OfClass(typeof(Family)).Cast<Family>().Where(f => f.IsEditable))
            {
                familyElements.Add(
                    new FamilyElement(
                        family.Id,
                        family.get_Parameter(BuiltInParameter.FAMILY_SHARED).AsInteger() == 1 ? "(ОБЩЕЕ) " : string.Empty + family.Name,
                        ElementTypeEnum.Family
                        )
                    );
            }

            foreach (string tableName in FamilySizeTableManager.GetFamilySizeTableManager(_doc, _doc.OwnerFamily.Id)?.GetAllSizeTableNames())
            {
                familyElements.Add(
                    new FamilyElement(
                        ElementId.InvalidElementId,
                        tableName,
                        ElementTypeEnum.SizeTable
                        )
                    );
            }

            return familyElements.OrderBy(e => e.ElementType).ThenBy(e => e.Name).ToList();
        }
    }
}

