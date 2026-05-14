using Autodesk.Revit.DB;
using rvtPurgeFamilyDocument.Models;
using System.Collections.Generic;
using System.Linq;

namespace rvtPurgeFamilyDocument.Services
{
    public class RevitService
    {
        private Document _doc = null;

        private readonly string _commandName;


        public RevitService(Document doc, string commandName)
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
                .OfClass(typeof(AppearanceAssetElement))
                .ToElements()
                .Select(e => new FamilyElement(e, ElementTypeEnum.MaterialProperty))
                );

            familyElements.AddRange(
                new FilteredElementCollector(_doc)
                .OfClass(typeof(PropertySetElement))
                .ToElements()
                .Select(e => new FamilyElement(e, ElementTypeEnum.MaterialProperty))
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
                            Color color = subCategory.LineColor;

                            familyElements.Add(
                                new FamilyElement(
                                    subCategory.Id,
                                    $"({objectStyle.CategoryType}) {objectStyle.Name}: {subCategory.Name} | " +
                                    $"{subCategory.GetLineWeight(GraphicsStyleType.Projection).ToString() ?? "<null>"} | " +
                                    $"{subCategory.GetLineWeight(GraphicsStyleType.Cut).ToString() ?? "<null>"} | " +
                                    $"R:{color.Red} G:{color.Green} B:{color.Blue} | " +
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
                        (family.get_Parameter(BuiltInParameter.FAMILY_SHARED).AsInteger() == 1 ? "(ОБЩЕЕ) " : string.Empty) + family.Name,
                        ElementTypeEnum.Family
                        )
                    );
            }

            IList<string> tableNames = FamilySizeTableManager.GetFamilySizeTableManager(_doc, _doc.OwnerFamily.Id)?.GetAllSizeTableNames();

            if (tableNames != null && tableNames.Any())
            {
                foreach (string tableName in tableNames)
                {
                    familyElements.Add(
                        new FamilyElement(
                            ElementId.InvalidElementId,
                            tableName,
                            ElementTypeEnum.SizeTable
                            )
                        );
                }
            }

            return familyElements.OrderBy(e => e.ElementType).ThenBy(e => e.Name).ToList();
        }


        public void DeleteElements(List<FamilyElement> familyElements)
        {
            FamilySizeTableManager sizeTableManager = FamilySizeTableManager.GetFamilySizeTableManager(_doc, _doc.OwnerFamily.Id);

            using (Transaction transaction = new Transaction(_doc, "Удаление компонентов"))
            {
                transaction.Start();

                foreach (FamilyElement familyElement in familyElements)
                {
                    try
                    {
                        if (familyElement.ElementType == ElementTypeEnum.SizeTable)
                        {
                            sizeTableManager.RemoveSizeTable(familyElement.Name);
                        }
                        else
                        {
                            _doc.Delete(familyElement.Id);
                        }
                    }
                    catch { }
                }

                transaction.Commit();
            }
        }
    }
}

