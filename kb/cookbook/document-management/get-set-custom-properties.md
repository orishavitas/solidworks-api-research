---
title: "Read and Write Custom Properties"
type: recipe
layer: B
tasks: [get-set-custom-properties, set-custom-properties, document-management, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Read and Write Custom Properties

**Difficulty:** Basic
**Category:** document-management
**APIs Used:** ICustomPropertyManager, IModelDoc2.Extension
**Language:** C# / VBA

## Use Case
You need to read and modify SOLIDWORKS custom properties (metadata) on parts, assemblies, or drawings. This is essential for ERP integration, automated part numbering, revision tracking, and compliance checking. Custom properties store information like material, cost, weight, revision, and custom part numbers.

## Prerequisites
- SOLIDWORKS 2020 or later
- .NET Framework 4.5+ or .NET 5.0+ (for C# examples)
- Connection to SOLIDWORKS established
- An open SOLIDWORKS document (part, assembly, or drawing)
- Understanding of property naming conventions used in your organization

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Manages custom properties in SOLIDWORKS documents
/// </summary>
public class CustomPropertyManager
{
    /// <summary>
    /// Gets all custom properties from a document.
    /// </summary>
    /// <param name="swDoc">The SOLIDWORKS document</param>
    /// <returns>Dictionary of property names and values</returns>
    public Dictionary<string, string> GetAllCustomProperties(IModelDoc2 swDoc)
    {
        var properties = new Dictionary<string, string>();

        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return properties;
        }

        try
        {
            // Get the custom property manager for the document (empty string = document scope)
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

            if (propMgr == null)
            {
                Console.WriteLine("Could not access custom property manager");
                return properties;
            }

            // Get count of properties
            int propCount = propMgr.Count;

            if (propCount == 0)
            {
                Console.WriteLine("No custom properties found");
                return properties;
            }

            // Iterate through all properties
            object propNames = null;
            propMgr.GetPropertyNames2(out propNames);

            if (propNames != null)
            {
                string[] names = (string[])propNames;
                foreach (string propName in names)
                {
                    string value = "";
                    string resolvedValue = "";

                    // Get property value
                    bool exists = propMgr.Get4(propName, false, out value, out resolvedValue);

                    if (exists)
                    {
                        properties[propName] = value ?? "";
                        Console.WriteLine($"  {propName}: {value}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading properties: {ex.Message}");
        }

        return properties;
    }

    /// <summary>
    /// Gets a single custom property value by name.
    /// </summary>
    /// <param name="swDoc">The SOLIDWORKS document</param>
    /// <param name="propertyName">Name of the property</param>
    /// <returns>Property value, or empty string if not found</returns>
    public string GetCustomProperty(IModelDoc2 swDoc, string propertyName)
    {
        if (swDoc == null || string.IsNullOrEmpty(propertyName))
        {
            return "";
        }

        try
        {
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

            if (propMgr == null)
                return "";

            string value = "";
            string resolvedValue = "";

            // Get4: Get with resolved value (expressions evaluated)
            // Second parameter: false = get expression, true = get resolved value
            bool exists = propMgr.Get4(propertyName, false, out value, out resolvedValue);

            return exists ? (value ?? "") : "";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading property '{propertyName}': {ex.Message}");
            return "";
        }
    }

    /// <summary>
    /// Sets a custom property value, creating it if it doesn't exist.
    /// </summary>
    /// <param name="swDoc">The SOLIDWORKS document</param>
    /// <param name="propertyName">Name of the property</param>
    /// <param name="value">Value to set</param>
    /// <returns>True if successful</returns>
    public bool SetCustomProperty(IModelDoc2 swDoc, string propertyName, string value)
    {
        if (swDoc == null || string.IsNullOrEmpty(propertyName))
        {
            Console.WriteLine("Error: Document or property name is invalid");
            return false;
        }

        try
        {
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

            if (propMgr == null)
            {
                Console.WriteLine("Could not access custom property manager");
                return false;
            }

            // Set2: Sets a property value
            // Returns 0 if successful, non-zero otherwise
            int result = propMgr.Set2(propertyName, value ?? "");

            if (result == 0)
            {
                Console.WriteLine($"Set property '{propertyName}' = '{value}'");
                return true;
            }
            else
            {
                Console.WriteLine($"Failed to set property '{propertyName}'. Error code: {result}");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting property '{propertyName}': {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Deletes a custom property.
    /// </summary>
    /// <param name="swDoc">The SOLIDWORKS document</param>
    /// <param name="propertyName">Name of the property to delete</param>
    /// <returns>True if successful</returns>
    public bool DeleteCustomProperty(IModelDoc2 swDoc, string propertyName)
    {
        if (swDoc == null || string.IsNullOrEmpty(propertyName))
        {
            return false;
        }

        try
        {
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

            if (propMgr == null)
                return false;

            // Delete the property
            int result = propMgr.Delete(propertyName);

            if (result == 0)
            {
                Console.WriteLine($"Deleted property '{propertyName}'");
                return true;
            }
            else
            {
                Console.WriteLine($"Failed to delete property '{propertyName}'");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting property: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Sets multiple properties at once from a dictionary.
    /// </summary>
    public bool SetMultipleProperties(IModelDoc2 swDoc, Dictionary<string, string> properties)
    {
        if (swDoc == null || properties == null || properties.Count == 0)
        {
            return false;
        }

        bool allSuccessful = true;

        foreach (var kvp in properties)
        {
            if (!SetCustomProperty(swDoc, kvp.Key, kvp.Value))
            {
                allSuccessful = false;
            }
        }

        return allSuccessful;
    }

    /// <summary>
    /// Validates that required properties exist.
    /// </summary>
    public List<string> ValidateRequiredProperties(IModelDoc2 swDoc, List<string> requiredProperties)
    {
        var missing = new List<string>();

        foreach (string propName in requiredProperties)
        {
            string value = GetCustomProperty(swDoc, propName);
            if (string.IsNullOrEmpty(value))
            {
                missing.Add(propName);
                Console.WriteLine($"✗ Missing required property: {propName}");
            }
            else
            {
                Console.WriteLine($"✓ Required property '{propName}' = '{value}'");
            }
        }

        return missing;
    }

    /// <summary>
    /// Gets custom properties from a specific configuration (assembly component).
    /// </summary>
    public string GetConfigurationProperty(IModelDoc2 swDoc, string configurationName, string propertyName)
    {
        if (swDoc == null)
            return "";

        try
        {
            // Get property manager for specific configuration
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[configurationName];

            if (propMgr == null)
                return "";

            string value = "";
            string resolvedValue = "";

            bool exists = propMgr.Get4(propertyName, false, out value, out resolvedValue);

            return exists ? value : "";
        }
        catch
        {
            return "";
        }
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

            if (swDoc == null)
            {
                Console.WriteLine("Please open a document first");
                return;
            }

            var propMgr = new CustomPropertyManager();

            // Example 1: Read all properties
            Console.WriteLine("=== All Properties ===");
            var allProps = propMgr.GetAllCustomProperties(swDoc);

            // Example 2: Read specific property
            Console.WriteLine("\n=== Specific Property ===");
            string revision = propMgr.GetCustomProperty(swDoc, "Revision");
            Console.WriteLine($"Current Revision: {revision}");

            // Example 3: Set properties
            Console.WriteLine("\n=== Setting Properties ===");
            propMgr.SetCustomProperty(swDoc, "Revision", "A");
            propMgr.SetCustomProperty(swDoc, "Material", "Steel");
            propMgr.SetCustomProperty(swDoc, "Weight", "2.5 kg");

            // Example 4: Bulk set properties
            Console.WriteLine("\n=== Bulk Set ===");
            var newProps = new Dictionary<string, string>
            {
                { "PartNumber", "PART-001" },
                { "Description", "Test Part" },
                { "Manufacturer", "ACME Corp" }
            };
            propMgr.SetMultipleProperties(swDoc, newProps);

            // Example 5: Validate required properties
            Console.WriteLine("\n=== Validation ===");
            var required = new List<string> { "PartNumber", "Material", "Revision" };
            var missing = propMgr.ValidateRequiredProperties(swDoc, required);

            if (missing.Count > 0)
            {
                Console.WriteLine($"\nMissing {missing.Count} required properties:");
                foreach (string prop in missing)
                {
                    propMgr.SetCustomProperty(swDoc, prop, "TBD");
                }
            }

            // Save document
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

### VBA
```vba
Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2

Sub main()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open a document first"
        Exit Sub
    End If

    ' Example 1: Get all properties
    GetAllProperties

    ' Example 2: Get specific property
    Dim revision As String
    revision = GetCustomProperty("Revision")
    Debug.Print "Revision: " & revision

    ' Example 3: Set properties
    SetCustomProperty "Revision", "B"
    SetCustomProperty "Material", "Aluminum"
    SetCustomProperty "Revision", "A"

    ' Example 4: Validate required properties
    ValidateProperties

    ' Save document
    swDoc.Save3 swSaveAsOptions_Silent, 0, 0

End Sub

' Gets a custom property value
Function GetCustomProperty(propName As String) As String
    Dim custPropMgr As SldWorks.CustomPropertyManager
    Dim value As String
    Dim resolvedValue As String

    Set custPropMgr = swDoc.Extension.CustomPropertyManager("")

    If custPropMgr Is Nothing Then
        GetCustomProperty = ""
        Exit Function
    End If

    custPropMgr.Get4 propName, False, value, resolvedValue
    GetCustomProperty = value
End Function

' Sets a custom property value
Sub SetCustomProperty(propName As String, value As String)
    Dim custPropMgr As SldWorks.CustomPropertyManager
    Dim result As Long

    Set custPropMgr = swDoc.Extension.CustomPropertyManager("")

    If custPropMgr Is Nothing Then
        Debug.Print "Property manager not available"
        Exit Sub
    End If

    result = custPropMgr.Set2(propName, value)

    If result = 0 Then
        Debug.Print "Set " & propName & " = " & value
    Else
        Debug.Print "Failed to set " & propName
    End If
End Sub

' Gets all custom properties
Sub GetAllProperties()
    Dim custPropMgr As SldWorks.CustomPropertyManager
    Dim propNames() As String
    Dim i As Integer
    Dim value As String
    Dim resolvedValue As String

    Set custPropMgr = swDoc.Extension.CustomPropertyManager("")

    If custPropMgr Is Nothing Then
        Debug.Print "Property manager not available"
        Exit Sub
    End If

    propNames = custPropMgr.GetPropertyNames2()

    If Not (Not propNames) Then
        For i = 0 To UBound(propNames)
            custPropMgr.Get4 propNames(i), False, value, resolvedValue
            Debug.Print propNames(i) & " = " & value
        Next i
    End If
End Sub

' Validates that required properties exist
Sub ValidateProperties()
    Dim requiredProps As Variant
    Dim i As Integer
    Dim value As String

    requiredProps = Array("PartNumber", "Material", "Revision")

    For i = 0 To UBound(requiredProps)
        value = GetCustomProperty(requiredProps(i))
        If Len(value) = 0 Then
            MsgBox "Missing required property: " & requiredProps(i), vbExclamation
        End If
    Next i
End Sub
```

## How It Works

1. **CustomPropertyManager** — Accessed via `IModelDoc2.Extension.CustomPropertyManager`
2. **Document Scope** — Empty string `""` in brackets gets document-level properties
3. **Get4()** — Retrieves property value with resolved expressions
4. **Set2()** — Creates or updates a property
5. **GetPropertyNames2()** — Returns array of all property names in the document
6. **Delete()** — Removes a property

## Common Pitfalls

- **Problem:** "Property manager is null"
  - **Fix:** Ensure document is fully loaded and you're accessing the correct scope. Use `swDoc.Extension.CustomPropertyManager[""]` for document scope.

- **Problem:** Property value appears to be set but doesn't persist
  - **Fix:** Call `swDoc.Save3()` to commit changes to disk. Setting properties in memory doesn't update the file.

- **Problem:** Get4() returns empty string but property exists in SOLIDWORKS
  - **Fix:** Check property name spelling and case sensitivity. Use `GetPropertyNames2()` to see exact property names.

- **Problem:** Trying to set a property on a read-only document
  - **Fix:** Open document in read-write mode. Check `swDoc.IsReadOnly()` first.

- **Problem:** Configuration-specific properties not accessible
  - **Fix:** Use configuration name instead of empty string: `CustomPropertyManager["ConfigName"]`

## Variations

### Variation 1: Batch Update Properties Across Multiple Files
```csharp
public void BatchUpdateProperties(List<string> filePaths, Dictionary<string, string> properties)
{
    var propMgr = new CustomPropertyManager();
    foreach (var filePath in filePaths)
    {
        var doc = _swApp.OpenDoc6(filePath, (int)swDocumentTypes_e.swDocPART,
            (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref int.Zero, ref int.Zero);
        if (doc != null)
        {
            propMgr.SetMultipleProperties(doc, properties);
            doc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref int.Zero, ref int.Zero);
            _swApp.CloseDoc(doc.GetTitle());
        }
    }
}
```

### Variation 2: Export Properties to CSV
```csharp
public void ExportPropertiesToCsv(IModelDoc2 swDoc, string csvPath)
{
    var props = GetAllCustomProperties(swDoc);
    using (var writer = new StreamWriter(csvPath))
    {
        writer.WriteLine("Property,Value");
        foreach (var kvp in props)
        {
            writer.WriteLine($"\"{kvp.Key}\",\"{kvp.Value}\"");
        }
    }
}
```

## Related Recipes
- [open-save-document.md](../document-management/open-save-document.md) — Opening documents to access properties
- [batch-export-step.md](../document-management/batch-export-step.md) — Export with custom properties preserved
