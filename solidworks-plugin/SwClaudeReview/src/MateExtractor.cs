using System;
using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public static class MateExtractor
    {
        public static List<ConnectionSummary> Extract(IModelDoc2 swDoc, List<ComponentSummary> components)
        {
            var list = new List<ConnectionSummary>();
            if (swDoc == null) return list;

            IFeature feat = swDoc.FirstFeature() as IFeature;
            while (feat != null)
            {
                if (string.Equals(feat.GetTypeName2(), "MateGroup", StringComparison.OrdinalIgnoreCase))
                {
                    IFeature subFeat = feat.GetFirstSubFeature() as IFeature;
                    while (subFeat != null)
                    {
                        ProcessMate(subFeat, list);
                        subFeat = subFeat.GetNextSubFeature() as IFeature;
                    }
                }

                feat = feat.GetNextFeature() as IFeature;
            }

            AddUnconnectedComponentRows(list, components);
            return list;
        }

        private static void ProcessMate(IFeature feat, List<ConnectionSummary> list)
        {
            if (feat == null) return;

            var summary = new ConnectionSummary
            {
                ComponentA = "",
                ComponentB = "",
                MateType = ReadMateType(feat),
                MateEntities = new List<string>(),
                IsSuppressed = ReadSuppressed(feat)
            };

            IMate2 mate = feat.GetSpecificFeature2() as IMate2;
            if (mate != null)
            {
                summary.MateType = ReadMateType(mate, summary.MateType);
                ReadMateEntities(mate, summary);
            }

            if (string.IsNullOrWhiteSpace(summary.ComponentA) && string.IsNullOrWhiteSpace(summary.ComponentB))
            {
                string[] parsed = ParseFeatureName(feat.Name);
                summary.ComponentA = parsed[0];
                summary.ComponentB = parsed[1];
            }

            list.Add(summary);
        }

        private static string ReadMateType(IFeature feat)
        {
            string type = feat.GetTypeName2();
            return string.IsNullOrWhiteSpace(type) ? "Unknown" : type;
        }

        private static string ReadMateType(IMate2 mate, string fallback)
        {
            try
            {
                string enumName = ((swMateType_e)mate.Type).ToString();
                const string prefix = "swMate";
                return enumName.StartsWith(prefix, StringComparison.Ordinal)
                    ? enumName.Substring(prefix.Length)
                    : enumName;
            }
            catch
            {
                return fallback;
            }
        }

        private static bool ReadSuppressed(IFeature feat)
        {
            try
            {
                return feat.IsSuppressed();
            }
            catch
            {
                return false;
            }
        }

        private static void ReadMateEntities(IMate2 mate, ConnectionSummary summary)
        {
            int count = 0;
            try
            {
                count = mate.GetMateEntityCount();
            }
            catch
            {
                return;
            }

            var componentNames = new List<string>();
            for (int i = 0; i < count; i++)
            {
                IMateEntity2 entity = null;
                try
                {
                    entity = mate.MateEntity(i) as IMateEntity2;
                }
                catch
                {
                    continue;
                }

                if (entity == null) continue;

                IComponent2 comp = entity.ReferenceComponent as IComponent2;
                string compName = comp != null ? comp.Name2 : "";
                if (!string.IsNullOrWhiteSpace(compName) && !componentNames.Contains(compName))
                {
                    componentNames.Add(compName);
                }

                summary.MateEntities.Add(BuildEntityDescription(entity, compName, i));
            }

            if (componentNames.Count > 0) summary.ComponentA = componentNames[0];
            if (componentNames.Count > 1) summary.ComponentB = componentNames[1];
        }

        private static string BuildEntityDescription(IMateEntity2 entity, string compName, int index)
        {
            string label = string.IsNullOrWhiteSpace(compName) ? "model" : compName;
            string refType = SafeReferenceType(entity);
            return $"Entity {index + 1}: {label}, reference type {refType}";
        }

        private static string SafeReferenceType(IMateEntity2 entity)
        {
            try
            {
                return entity.ReferenceType2.ToString();
            }
            catch
            {
                return "unknown";
            }
        }

        private static string[] ParseFeatureName(string featureName)
        {
            if (string.IsNullOrWhiteSpace(featureName))
            {
                return new[] { "", "" };
            }

            string[] parts = featureName
                .Split(new[] { '-', '/', '\\', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => p.Length > 0)
                .ToArray();

            return new[]
            {
                parts.Length > 0 ? parts[0] : featureName,
                parts.Length > 1 ? parts[1] : ""
            };
        }

        private static void AddUnconnectedComponentRows(List<ConnectionSummary> list, List<ComponentSummary> components)
        {
            if (components == null || components.Count == 0) return;

            foreach (ComponentSummary component in components)
            {
                string name = component != null ? component.Name : "";
                if (string.IsNullOrWhiteSpace(name)) continue;

                bool hasConnection = list.Any(c =>
                    string.Equals(c.ComponentA, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(c.ComponentB, name, StringComparison.OrdinalIgnoreCase));

                if (!hasConnection)
                {
                    list.Add(new ConnectionSummary
                    {
                        ComponentA = name,
                        ComponentB = "",
                        MateType = "NONE",
                        MateEntities = new List<string>(),
                        IsSuppressed = component.IsSuppressed
                    });
                }
            }
        }
    }
}
