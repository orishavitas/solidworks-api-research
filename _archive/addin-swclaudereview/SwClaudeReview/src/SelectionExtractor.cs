using System;
using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public class SelectionSummary
    {
        public int SelectionCount { get; set; }
        public List<SelectionItemSummary> Items { get; set; }
    }

    public class SelectionItemSummary
    {
        public int Index { get; set; }
        public string SelectionType { get; set; }
        public string Name { get; set; }
        public string ObjectKind { get; set; }
        public string OwningComponent { get; set; }
        public string OwningFeature { get; set; }
        public string BodyName { get; set; }
        public string FilePath { get; set; }
        public string Config { get; set; }
        public List<string> Notes { get; set; }
        public Dictionary<string, string> Properties { get; set; }
        public PointSummary SelectionPoint { get; set; }
    }

    public class PointSummary
    {
        public double Xmm { get; set; }
        public double Ymm { get; set; }
        public double Zmm { get; set; }
    }

    public static class SelectionExtractor
    {
        public static SelectionSummary Extract(ISldWorks swApp, ModelSummary model)
        {
            var summary = new SelectionSummary
            {
                Items = new List<SelectionItemSummary>()
            };

            if (swApp == null) return summary;

            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
            if (swDoc == null) return summary;

            ISelectionMgr selectionMgr = swDoc.SelectionManager as ISelectionMgr;
            if (selectionMgr == null) return summary;

            int count = SafeSelectionCount(selectionMgr);
            summary.SelectionCount = count;

            for (int i = 1; i <= count; i++)
            {
                SelectionItemSummary item = ExtractItem(selectionMgr, i, model);
                summary.Items.Add(item);
            }

            return summary;
        }

        private static int SafeSelectionCount(ISelectionMgr selectionMgr)
        {
            try
            {
                return selectionMgr.GetSelectedObjectCount2(-1);
            }
            catch
            {
                try
                {
                    return selectionMgr.GetSelectedObjectCount();
                }
                catch
                {
                    return 0;
                }
            }
        }

        private static SelectionItemSummary ExtractItem(ISelectionMgr selectionMgr, int index, ModelSummary model)
        {
            var item = new SelectionItemSummary
            {
                Index = index,
                Notes = new List<string>(),
                Properties = new Dictionary<string, string>()
            };

            int typeValue = SafeSelectionType(selectionMgr, index);
            item.SelectionType = FormatSelectionType(typeValue);
            item.SelectionPoint = ReadSelectionPoint(selectionMgr, index);

            object selected = SafeSelectedObject(selectionMgr, index);
            IComponent2 component = SafeSelectedComponent(selectionMgr, index);

            if (component != null)
            {
                PopulateComponent(item, component, model);
            }

            if (selected == null)
            {
                item.ObjectKind = "Unknown";
                item.Name = item.SelectionType;
                item.Notes.Add("Selection object was not available through GetSelectedObject6.");
                return item;
            }

            PopulateFromObject(item, selected, model);
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                item.Name = item.SelectionType;
            }

            return item;
        }

        private static int SafeSelectionType(ISelectionMgr selectionMgr, int index)
        {
            try
            {
                return selectionMgr.GetSelectedObjectType3(index, -1);
            }
            catch
            {
                try
                {
                    return selectionMgr.GetSelectedObjectType2(index);
                }
                catch
                {
                    return 0;
                }
            }
        }

        private static object SafeSelectedObject(ISelectionMgr selectionMgr, int index)
        {
            try
            {
                return selectionMgr.GetSelectedObject6(index, -1);
            }
            catch
            {
                try
                {
                    return selectionMgr.GetSelectedObject5(index);
                }
                catch
                {
                    return null;
                }
            }
        }

        private static IComponent2 SafeSelectedComponent(ISelectionMgr selectionMgr, int index)
        {
            try
            {
                return selectionMgr.GetSelectedObjectsComponent3(index, -1) as IComponent2;
            }
            catch
            {
                try
                {
                    return selectionMgr.GetSelectedObjectsComponent2(index) as IComponent2;
                }
                catch
                {
                    return null;
                }
            }
        }

        private static PointSummary ReadSelectionPoint(ISelectionMgr selectionMgr, int index)
        {
            try
            {
                double[] pt = selectionMgr.GetSelectionPoint2(index, -1) as double[];
                if (pt == null || pt.Length < 3) return null;

                return new PointSummary
                {
                    Xmm = pt[0] * 1000,
                    Ymm = pt[1] * 1000,
                    Zmm = pt[2] * 1000
                };
            }
            catch
            {
                return null;
            }
        }

        private static string FormatSelectionType(int typeValue)
        {
            try
            {
                string name = ((swSelectType_e)typeValue).ToString();
                const string prefix = "swSel";
                return name.StartsWith(prefix, StringComparison.Ordinal)
                    ? name.Substring(prefix.Length)
                    : name;
            }
            catch
            {
                return typeValue.ToString();
            }
        }

        private static void PopulateFromObject(SelectionItemSummary item, object selected, ModelSummary model)
        {
            IComponent2 component = selected as IComponent2;
            if (component != null)
            {
                PopulateComponent(item, component, model);
                return;
            }

            IFeature feature = selected as IFeature;
            if (feature != null)
            {
                item.ObjectKind = "Feature";
                item.Name = feature.Name;
                item.OwningFeature = feature.Name;
                item.Notes.Add("Feature type: " + SafeFeatureType(feature));
                return;
            }

            IFace2 face = selected as IFace2;
            if (face != null)
            {
                item.ObjectKind = "Face";
                PopulateFace(item, face);
                return;
            }

            IEdge edge = selected as IEdge;
            if (edge != null)
            {
                item.ObjectKind = "Edge";
                PopulateEdge(item, edge);
                return;
            }

            IBody2 body = selected as IBody2;
            if (body != null)
            {
                item.ObjectKind = "Body";
                item.BodyName = body.Name;
                item.Name = body.Name;
                item.Notes.Add("Body type: " + SafeBodyType(body));
                return;
            }

            IDisplayDimension displayDimension = selected as IDisplayDimension;
            if (displayDimension != null)
            {
                item.ObjectKind = "DisplayDimension";
                item.Name = SafeDimensionSelectionName(displayDimension);
                PopulateDimension(item, SafeDimension(displayDimension));
                return;
            }

            IDimension dimension = selected as IDimension;
            if (dimension != null)
            {
                item.ObjectKind = "Dimension";
                PopulateDimension(item, dimension);
                return;
            }

            IVertex vertex = selected as IVertex;
            if (vertex != null)
            {
                item.ObjectKind = "Vertex";
                item.Name = "Vertex";
                item.Notes.Add("Vertex selected.");
                return;
            }

            item.ObjectKind = selected.GetType().Name;
            item.Name = item.SelectionType;
            item.Notes.Add("Unhandled selected COM type: " + selected.GetType().FullName);
        }

        private static void PopulateComponent(SelectionItemSummary item, IComponent2 component, ModelSummary model)
        {
            item.ObjectKind = "Component";
            item.Name = component.Name2;
            item.OwningComponent = component.Name2;
            item.FilePath = SafeString(component.GetPathName);
            item.Config = SafeString(() => component.ReferencedConfiguration);

            ComponentSummary componentSummary = FindComponent(model, component.Name2);
            if (componentSummary != null)
            {
                item.Properties["IsVirtual"] = componentSummary.IsVirtual.ToString();
                item.Properties["IsSuppressed"] = componentSummary.IsSuppressed.ToString();
                if (componentSummary.Mass != null)
                {
                    item.Properties["MassKg"] = componentSummary.Mass.MassKg.ToString("G6");
                }
            }
        }

        private static void PopulateFace(SelectionItemSummary item, IFace2 face)
        {
            IFeature feature = SafeFeature(face);
            if (feature != null)
            {
                item.OwningFeature = feature.Name;
                item.Name = "Face of " + feature.Name;
                item.Notes.Add("Feature type: " + SafeFeatureType(feature));
            }
            else
            {
                item.Name = "Face";
            }

            IBody2 body = SafeBody(face);
            if (body != null)
            {
                item.BodyName = body.Name;
                if (!string.IsNullOrWhiteSpace(body.Name))
                {
                    item.Notes.Add("Body: " + body.Name);
                }
            }
        }

        private static void PopulateEdge(SelectionItemSummary item, IEdge edge)
        {
            item.Name = "Edge";
            IBody2 body = null;
            try
            {
                body = edge.GetBody() as IBody2;
            }
            catch
            {
                body = null;
            }

            if (body != null)
            {
                item.BodyName = body.Name;
                if (!string.IsNullOrWhiteSpace(body.Name))
                {
                    item.Notes.Add("Body: " + body.Name);
                }
            }

            double[] curveParams = null;
            try
            {
                curveParams = edge.GetCurveParams2() as double[];
            }
            catch
            {
                curveParams = null;
            }

            if (curveParams != null && curveParams.Length >= 2)
            {
                item.Notes.Add("Curve parameters available.");
            }
        }

        private static void PopulateDimension(SelectionItemSummary item, IDimension dimension)
        {
            if (dimension == null) return;

            item.Name = !string.IsNullOrWhiteSpace(dimension.FullName)
                ? dimension.FullName
                : dimension.Name;
            item.Properties["SystemValueMeters"] = dimension.SystemValue.ToString("G6");
            item.Properties["DisplayValue"] = dimension.Value.ToString("G6");
        }

        private static IFeature SafeFeature(IFace2 face)
        {
            try
            {
                return face.GetFeature() as IFeature;
            }
            catch
            {
                return null;
            }
        }

        private static IBody2 SafeBody(IFace2 face)
        {
            try
            {
                return face.GetBody() as IBody2;
            }
            catch
            {
                return null;
            }
        }

        private static string SafeFeatureType(IFeature feature)
        {
            try
            {
                return feature.GetTypeName2();
            }
            catch
            {
                return "Unknown";
            }
        }

        private static string SafeBodyType(IBody2 body)
        {
            try
            {
                return body.GetType().ToString();
            }
            catch
            {
                return "Unknown";
            }
        }

        private static string SafeDimensionSelectionName(IDisplayDimension dimension)
        {
            try
            {
                return dimension.GetNameForSelection();
            }
            catch
            {
                return "DisplayDimension";
            }
        }

        private static IDimension SafeDimension(IDisplayDimension dimension)
        {
            try
            {
                return dimension.GetDimension2(0) as IDimension;
            }
            catch
            {
                try
                {
                    return dimension.GetDimension() as IDimension;
                }
                catch
                {
                    return null;
                }
            }
        }

        private static string SafeString(Func<string> getter)
        {
            try
            {
                return getter() ?? "";
            }
            catch
            {
                return "";
            }
        }

        private static ComponentSummary FindComponent(ModelSummary model, string name)
        {
            if (model == null || model.Components == null || string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            return model.Components.FirstOrDefault(c =>
                c != null && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
