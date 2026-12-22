---
title: "Insert Text Note Annotation on Drawing"
type: recipe
layer: B
tasks: [insert-note-annotation, note-annotation, drawings, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Insert Text Note Annotation on Drawing

**Difficulty:** Intermediate
**Category:** drawings
**APIs Used:** IDrawingDoc, INote, IAnnotation, IModelDoc2.InsertNote
**Language:** C#

## Use Case
You need to programmatically add text notes or callouts to SOLIDWORKS drawings. This is essential for automating standard notes (e.g., material specifications, manufacturing instructions) and repeating annotations across multiple drawings.

## Prerequisites
- SOLIDWORKS 2020 or later
- An open SOLIDWORKS drawing (.slddrw) file
- An active drawing sheet
- .NET Framework 4.5+ or .NET 5.0+

## Code Example

### C#
```csharp
using System;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Manages note and annotation insertion on drawings
/// </summary>
public class DrawingNoteManager
{
    private readonly SldWorks _swApp;

    public DrawingNoteManager(SldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Inserts a text note at a specified location on the drawing.
    /// </summary>
    /// <param name="swDoc">The drawing document</param>
    /// <param name="noteText">Text to display</param>
    /// <param name="xPosition">X coordinate in inches</param>
    /// <param name="yPosition">Y coordinate in inches</param>
    /// <returns>True if successful</returns>
    public bool InsertNote(IModelDoc2 swDoc, string noteText, double xPosition, double yPosition)
    {
        if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocDRAWING)
        {
            Console.WriteLine("Error: Not a drawing document");
            return false;
        }

        try
        {
            IDrawingDoc swDrawing = (IDrawingDoc)swDoc;
            ISheet activeSheet = swDrawing.GetCurrentSheet();

            if (activeSheet == null)
            {
                Console.WriteLine("Error: No active sheet");
                return false;
            }

            // Insert note at position
            INote swNote = swDoc.InsertNote(noteText);

            if (swNote == null)
            {
                Console.WriteLine("Failed to insert note");
                return false;
            }

            // Set position (must get annotation and set its position)
            IAnnotation swAnnotation = swNote.GetAnnotation();
            if (swAnnotation != null)
            {
                // Position in inches from lower-left corner
                swAnnotation.SetPosition(xPosition, yPosition, 0);
            }

            Console.WriteLine($"Inserted note: {noteText} at ({xPosition}, {yPosition})");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inserting note: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Inserts a note with formatting options.
    /// </summary>
    public bool InsertFormattedNote(IModelDoc2 swDoc, string noteText, double x, double y,
        int fontSize = 10, bool isBold = false)
    {
        if (!InsertNote(swDoc, noteText, x, y))
            return false;

        try
        {
            IDrawingDoc swDrawing = (IDrawingDoc)swDoc;

            // Get the last added note (annotations are in reverse order)
            object[] annotations = (object[])swDrawing.GetCurrentSheet().GetAnnotations();

            if (annotations != null && annotations.Length > 0)
            {
                IAnnotation lastAnnotation = (IAnnotation)annotations[annotations.Length - 1];
                INote note = lastAnnotation.GetObject() as INote;

                if (note != null)
                {
                    // Format the note text
                    note.SetBold(isBold);
                    // Additional formatting would require accessing ITextFormat
                    Console.WriteLine("Applied formatting");
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error formatting note: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Inserts a standard title block note.
    /// </summary>
    public bool InsertTitleBlockNote(IModelDoc2 swDoc, string content)
    {
        // Common position for title block notes (lower right)
        // Adjust coordinates based on your sheet size
        return InsertNote(swDoc, content, 9.0, 0.5);
    }

    /// <summary>
    /// Inserts standard manufacturing notes.
    /// </summary>
    public int InsertStandardNotes(IModelDoc2 swDoc)
    {
        var standardNotes = new[]
        {
            ("BREAK ALL SHARP EDGES", 0.5, 8.0),
            ("REMOVE BURRS", 0.5, 7.5),
            ("ALL DIMENSIONS IN INCHES", 0.5, 7.0),
            ("TOLERANCE: ±0.01\" UNLESS OTHERWISE SPECIFIED", 0.5, 6.5)
        };

        int insertedCount = 0;

        foreach (var (text, x, y) in standardNotes)
        {
            if (InsertNote(swDoc, text, x, y))
            {
                insertedCount++;
            }
        }

        Console.WriteLine($"Inserted {insertedCount} standard notes");
        return insertedCount;
    }
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        try
        {
            var swApp = (SldWorks)System.Runtime.InteropServices.Marshal
                .GetActiveObject("SldWorks.Application");

            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

            if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocDRAWING)
            {
                Console.WriteLine("Please open a drawing");
                return;
            }

            var noteMgr = new DrawingNoteManager(swApp);

            // Example 1: Insert simple note
            Console.WriteLine("Example 1: Insert Simple Note");
            noteMgr.InsertNote(swDoc, "Reference only - not for manufacturing", 1.0, 1.0);

            // Example 2: Insert standard notes
            Console.WriteLine("\nExample 2: Insert Standard Notes");
            noteMgr.InsertStandardNotes(swDoc);

            // Example 3: Insert title block note
            Console.WriteLine("\nExample 3: Insert Title Block Note");
            noteMgr.InsertTitleBlockNote(swDoc, "DRAWN BY: Automation Script");

            swDoc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref int.Zero, ref int.Zero);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(swDoc);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(swApp);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
```

## How It Works

1. **InsertNote()** — Creates a new note object with text
2. **GetAnnotation()** — Wraps the note as an annotation for positioning
3. **SetPosition()** — Places note at X, Y coordinates (in inches from lower-left)
4. **GetCurrentSheet()** — Accesses the active drawing sheet

## Common Pitfalls

- **Problem:** Note inserted but not visible
  - **Fix:** Coordinates may be off-sheet. Sheet size is typically ~11" × 8.5". Test with small coordinates like (1.0, 1.0).

- **Problem:** Cannot format note text (color, font size)
  - **Fix:** Basic formatting has limited API support. For advanced formatting, consider pre-formatting in text before insertion.

- **Problem:** Note position is incorrect
  - **Fix:** Coordinates are in inches from lower-left corner. Convert from model units if needed.

## Variations

### Variation 1: Insert note with callout leader
```csharp
public void InsertCalloutNote(IModelDoc2 swDoc, string text, double x, double y)
{
    // Standard note with position
    // Leaders are typically added via annotation properties
}
```

## Related Recipes
- [batch-export-pdf.md](../document-management/batch-export-pdf.md) — Export drawings with notes
