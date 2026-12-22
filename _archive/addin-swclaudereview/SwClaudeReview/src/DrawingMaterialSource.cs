using System;
using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;

namespace SwClaudeReview
{
    public static class DrawingMaterialSource
    {
        public static string CombineNotes(IEnumerable<string> notes)
        {
            return string.Join(System.Environment.NewLine, (notes ?? Enumerable.Empty<string>())
                .Where(note => !string.IsNullOrWhiteSpace(note))
                .Select(note => note.Trim()));
        }

        public static string ReadNotes(IDrawingDoc drawing)
        {
            var notes = new List<string>();
            foreach (IView view in ReadViews(drawing))
            {
                object rawNotes = view.GetNotes();
                foreach (object rawNote in rawNotes as object[] ?? new object[0])
                {
                    INote note = rawNote as INote;
                    if (note == null) continue;
                    string text = note.GetText();
                    if (!string.IsNullOrWhiteSpace(text)) notes.Add(text);
                }
            }
            return CombineNotes(notes);
        }

        public static bool TryResolveSingleReferencedPart(IDrawingDoc drawing, out IPartDoc part, out IModelDoc2 model, out string message)
        {
            part = null;
            model = null;
            message = "";
            var candidates = new List<IModelDoc2>();

            foreach (IView view in ReadViews(drawing))
            {
                IModelDoc2 referenced = view.ReferencedDocument as IModelDoc2;
                if (referenced == null || !(referenced is IPartDoc)) continue;

                string path = referenced.GetPathName() ?? "";
                bool duplicate = candidates.Any(existing =>
                    !string.IsNullOrWhiteSpace(path) &&
                    string.Equals(existing.GetPathName(), path, StringComparison.OrdinalIgnoreCase));
                if (!duplicate) candidates.Add(referenced);
            }

            if (candidates.Count != 1)
            {
                message = candidates.Count == 0
                    ? "The drawing has no loaded part view. Open the referenced part, or load a single part view before assigning material."
                    : "The drawing references multiple parts. Open the intended part and use its MATERIAL: text to avoid assigning material to the wrong component.";
                return false;
            }

            model = candidates[0];
            part = model as IPartDoc;
            return true;
        }

        private static IEnumerable<IView> ReadViews(IDrawingDoc drawing)
        {
            if (drawing == null) yield break;
            foreach (object value in Flatten(drawing.GetViews()))
            {
                IView view = value as IView;
                if (view != null) yield return view;
            }
        }

        private static IEnumerable<object> Flatten(object value)
        {
            object[] items = value as object[];
            if (items == null)
            {
                if (value != null) yield return value;
                yield break;
            }

            foreach (object item in items)
            {
                foreach (object nested in Flatten(item)) yield return nested;
            }
        }
    }
}
