using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public class ModelSummary
    {
        public string DocumentType { get; set; }
        public string FilePath { get; set; }
        public string ActiveConfig { get; set; }
        public List<string> AllConfigs { get; set; }
        public Dictionary<string, string> CustomProperties { get; set; }
        public List<ComponentSummary> Components { get; set; }
        public List<ConnectionSummary> Connections { get; set; }
        public MassSummary Mass { get; set; }
        public BoundingBoxSummary BoundingBox { get; set; }
    }

    public class ComponentSummary
    {
        public string Name { get; set; }
        public string FilePath { get; set; }
        public string Config { get; set; }
        public bool IsVirtual { get; set; }
        public bool IsSuppressed { get; set; }
        public Dictionary<string, string> CustomProperties { get; set; }
        public MassSummary Mass { get; set; }
    }

    public class MassSummary
    {
        public double MassKg { get; set; }
        public double VolumeM3 { get; set; }
        public double SurfaceAreaM2 { get; set; }
    }

    public class BoundingBoxSummary
    {
        public double WidthMm { get; set; }
        public double HeightMm { get; set; }
        public double DepthMm { get; set; }
    }

    public class ConnectionSummary
    {
        public string ComponentA { get; set; }
        public string ComponentB { get; set; }
        public string MateType { get; set; }
        public List<string> MateEntities { get; set; }
        public bool IsSuppressed { get; set; }
    }

    public static class ModelExtractor
    {
        public static ModelSummary Extract(ISldWorks swApp)
        {
            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
            if (swDoc == null)
            {
                Debug.Print("[SwClaudeReview] No active document.");
                return null;
            }

            IConfiguration activeConfig = swDoc.GetActiveConfiguration() as IConfiguration;
            object rawConfigs = swDoc.GetConfigurationNames();

            var summary = new ModelSummary
            {
                FilePath         = swDoc.GetPathName(),
                ActiveConfig     = activeConfig != null ? activeConfig.Name : "",
                AllConfigs       = rawConfigs != null ? ((string[])rawConfigs).ToList() : new List<string>(),
                CustomProperties = ReadProperties(swDoc.Extension.CustomPropertyManager[""]),
            };

            switch ((swDocumentTypes_e)swDoc.GetType())
            {
                case swDocumentTypes_e.swDocPART:
                    summary.DocumentType = "Part";
                    summary.Mass         = ReadMass(swDoc);
                    summary.BoundingBox  = ReadBoundingBox((IPartDoc)swDoc);
                    break;

                case swDocumentTypes_e.swDocASSEMBLY:
                    summary.DocumentType = "Assembly";
                    summary.Components   = ReadComponents((IAssemblyDoc)swDoc);
                    summary.Connections  = MateExtractor.Extract(swDoc, summary.Components);
                    summary.Mass         = ReadMass(swDoc);
                    break;

                case swDocumentTypes_e.swDocDRAWING:
                    summary.DocumentType = "Drawing";
                    break;

                default:
                    summary.DocumentType = "Unknown";
                    break;
            }

            Debug.Print("[SwClaudeReview] Extracted: " + Newtonsoft.Json.JsonConvert.SerializeObject(summary, Newtonsoft.Json.Formatting.Indented));
            return summary;
        }

        private static Dictionary<string, string> ReadProperties(ICustomPropertyManager propMgr)
        {
            var dict = new Dictionary<string, string>();
            if (propMgr == null) return dict;

            // GetNames is the correct method on the 29.5.1 interop (GetPropertyNames2 is newer)
            object rawNames = propMgr.GetNames();
            if (rawNames == null) return dict;

            foreach (string name in (string[])rawNames)
            {
                string val = "", resolved = "";
                propMgr.Get4(name, false, out val, out resolved);
                dict[name] = resolved ?? val ?? "";
            }
            return dict;
        }

        private static MassSummary ReadMass(IModelDoc2 swDoc)
        {
            // Use CreateMassProperty — NOT GetMassProperties() (unreliable SW 2014+)
            IMassProperty mp = swDoc.Extension.CreateMassProperty() as IMassProperty;
            if (mp == null) return null;

            mp.UseSystemUnits = true;
            return new MassSummary
            {
                MassKg        = mp.Mass,
                VolumeM3      = mp.Volume,
                SurfaceAreaM2 = mp.SurfaceArea
            };
        }

        private static BoundingBoxSummary ReadBoundingBox(IPartDoc partDoc)
        {
            // GetPartBox(true) = visible bodies only
            // Returns double[6]: [minX, minY, minZ, maxX, maxY, maxZ] in meters
            double[] bb = partDoc.GetPartBox(true) as double[];
            if (bb == null || bb.Length < 6) return null;

            return new BoundingBoxSummary
            {
                WidthMm  = (bb[3] - bb[0]) * 1000,
                HeightMm = (bb[4] - bb[1]) * 1000,
                DepthMm  = (bb[5] - bb[2]) * 1000
            };
        }

        private static List<ComponentSummary> ReadComponents(IAssemblyDoc swAsm)
        {
            var list = new List<ComponentSummary>();

            // GetComponents(true) = top-level only (true ≠ recursive — naming is counterintuitive)
            object[] comps = swAsm.GetComponents(true) as object[];
            if (comps == null) return list;

            foreach (IComponent2 comp in comps)
            {
                var cs = new ComponentSummary
                {
                    Name         = comp.Name2,
                    FilePath     = comp.GetPathName(),
                    Config       = comp.ReferencedConfiguration,
                    IsVirtual    = comp.IsVirtual,
                    IsSuppressed = comp.IsSuppressed(),
                };

                // GetModelDoc2() returns null for lightweight or suppressed — always null-check
                IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
                if (compDoc != null)
                {
                    cs.CustomProperties = ReadProperties(compDoc.Extension.CustomPropertyManager[""]);
                    cs.Mass = ReadMass(compDoc);
                }

                list.Add(cs);
            }
            return list;
        }
    }
}
