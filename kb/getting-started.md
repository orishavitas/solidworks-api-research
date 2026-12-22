---
title: "Getting Started with SOLIDWORKS API"
type: guide
layer: B
tasks: [getting-started, guide]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Getting Started with SOLIDWORKS API

A practical guide for developers new to SOLIDWORKS API automation. You'll go from zero to running code in under 30 minutes.

---

## What Is the SOLIDWORKS API?

The SOLIDWORKS API is a COM-based programming interface that allows you to control SOLIDWORKS programmatically. You can:

- Open, modify, and save documents (parts, assemblies, drawings)
- Read and write custom properties and metadata
- Traverse and modify the feature tree
- Navigate assembly structures and extract component data
- Export files to other formats (STEP, PDF, DXF, STL)
- Build custom tools that appear inside SOLIDWORKS (add-ins)
- React to user actions via events

The API is exposed as COM interfaces, which are accessible from **VBA** (the fastest way to test), **C#** (the most common production choice), and **VB.NET**.

---

## Choose Your Approach

Before writing any code, decide which development model fits your use case:

### VBA Macros

**Best for:** Quick automation, testing, one-off tasks

- Runs directly inside SOLIDWORKS (no separate project)
- Written in the SOLIDWORKS Macro Editor (Tools → Macro → New)
- No compilation or deployment required
- Access to SOLIDWORKS application and open documents instantly

**Limitation:** Not suitable for background processing, complex logic, or distribution to other users.

Start here: [VBA Macro Entry Point](./cookbook/connection-setup/connect-vba-macro.md)

---

### C# Standalone Application

**Best for:** Batch processing, file management, scheduled jobs, tools distributed to non-developers

- Runs as a separate `.exe` outside SOLIDWORKS
- Connects to a running SOLIDWORKS instance via COM
- Good for processing many files, property audits, export jobs

**Limitation:** Out-of-process means geometry operations are slow; not suitable for real-time UI integration.

Start here: [Connect to SOLIDWORKS from C# Standalone](./cookbook/connection-setup/connect-csharp-standalone.md)

---

### C# Add-in

**Best for:** Custom buttons, task panels, geometry analysis, real-time automation

- Compiled as a `.dll` that loads inside SOLIDWORKS
- Runs in the same process as SOLIDWORKS (full performance)
- Can add menus, toolbars, and PropertyManager panels
- Receives document events (open, save, close, rebuild)

**Limitation:** Requires COM registration, more complex setup, cannot run without SOLIDWORKS running.

Start here: [Basic Add-in Skeleton](./cookbook/add-ins/basic-addin-skeleton.md)

---

## Set Up Your Project (C#)

### Step 1: Install Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.7.2 SDK
- SOLIDWORKS installed (for testing)

### Step 2: Create a New Project

For standalone applications:
- Create a **Console App (.NET Framework)** project
- Target framework: **.NET Framework 4.7.2**

For add-ins:
- Create a **Class Library (.NET Framework)** project
- Target framework: **.NET Framework 4.7.2**

**Important:** Do not use .NET Core or .NET 5+. The SOLIDWORKS COM API requires full .NET Framework.

### Step 3: Install NuGet Packages

In the NuGet Package Manager, install:

```
SolidWorks.Interop.sldworks
SolidWorks.Interop.swconst
SolidWorks.Interop.swpublished  (add-ins only)
```

Use version matching your installed SOLIDWORKS. For SOLIDWORKS 2022, use version `30.x.x`.

### Step 4: Configure References (Critical)

After installing the NuGet packages, for **each SOLIDWORKS reference**:

1. In Solution Explorer, expand References
2. Right-click each `SolidWorks.Interop.*` reference
3. Select Properties
4. Set **"Embed Interop Types" = False**

Skipping this step causes runtime type casting failures that are difficult to diagnose.

See the complete setup guide: [.NET Project Setup](./cookbook/connection-setup/project-setup-dotnet.md)

---

## Your First Automation

The simplest possible C# automation connects to SOLIDWORKS and reads the title of the active document.

### Prerequisites
- SOLIDWORKS is running
- A document is open

### Code

```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Connect to running SOLIDWORKS
        SldWorks swApp;
        try
        {
            swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        }
        catch (COMException)
        {
            Console.WriteLine("SOLIDWORKS is not running. Start SOLIDWORKS first.");
            return;
        }

        // Step 2: Get the active document
        IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

        if (swDoc == null)
        {
            Console.WriteLine("No document is open. Open a part or assembly first.");
            return;
        }

        // Step 3: Read basic information
        Console.WriteLine($"Document: {swDoc.GetTitle()}");
        Console.WriteLine($"Path:     {swDoc.GetPathName()}");

        // Step 4: Determine document type
        switch ((swDocumentTypes_e)swDoc.GetType())
        {
            case swDocumentTypes_e.swDocPART:
                Console.WriteLine("Type: Part (.SLDPRT)");
                break;
            case swDocumentTypes_e.swDocASSEMBLY:
                Console.WriteLine("Type: Assembly (.SLDASM)");
                break;
            case swDocumentTypes_e.swDocDRAWING:
                Console.WriteLine("Type: Drawing (.SLDDRW)");
                break;
        }

        Console.WriteLine("Done.");
    }
}
```

This program demonstrates the three fundamental steps of every SOLIDWORKS automation:
1. Connect to the application (`ISldWorks`)
2. Get the active document (`IModelDoc2`)
3. Read or modify document data

---

## Where to Go from Here

### Recommended Learning Path for Beginners

**Week 1 — Connection and Documents**
1. [Connect to SOLIDWORKS from C#](./cookbook/connection-setup/connect-csharp-standalone.md)
2. [Open and Save Documents](./cookbook/document-management/open-save-document.md)
3. [Read and Write Custom Properties](./cookbook/document-management/get-set-custom-properties.md)

**Week 2 — Features and Structure**
4. [Iterate Feature Tree](./cookbook/features/iterate-feature-tree.md)
5. [Suppress/Unsuppress Features](./cookbook/features/suppress-unsuppress-feature.md)
6. [Get All Assembly Components](./cookbook/assemblies/get-components.md)

**Week 3 — Batch Processing**
7. [Batch Export to STEP](./cookbook/document-management/batch-export-step.md)
8. [Batch Export Drawings to PDF](./cookbook/document-management/batch-export-pdf.md)
9. Read [Batch File Processor workflow](./workflows/simple/batch-file-processor.md) for patterns

**Week 4 — Add-in Development (optional)**
10. [Basic Add-in Skeleton](./cookbook/add-ins/basic-addin-skeleton.md)
11. Read [Add-in Development Workflow](./workflows/intermediate/addin-development-workflow.md)

---

### Learning Path for Document Automation

If your goal is batch processing, property management, or export:

1. [Connect to SOLIDWORKS from C#](./cookbook/connection-setup/connect-csharp-standalone.md)
2. [Open and Save Documents](./cookbook/document-management/open-save-document.md)
3. [Batch Export to STEP](./cookbook/document-management/batch-export-step.md)
4. [Batch Export Drawings to PDF](./cookbook/document-management/batch-export-pdf.md)
5. Read [Batch File Processor workflow](./workflows/simple/batch-file-processor.md)
6. Read [Best Practices](./patterns/best-practices.md) — Document Operations section

---

### Learning Path for Assembly Analysis

If your goal is BOM extraction, component traversal, or assembly reporting:

1. [Connect to SOLIDWORKS from C#](./cookbook/connection-setup/connect-csharp-standalone.md)
2. [Get All Assembly Components](./cookbook/assemblies/get-components.md)
3. [Navigate Assembly Tree](./cookbook/assemblies/navigate-assembly-tree.md)
4. [Batch Export Components](./cookbook/assemblies/batch-export-components.md)
5. Read [Assembly Analysis Workflow](./workflows/intermediate/assembly-analysis-workflow.md)

---

### Learning Path for Add-in Development

If your goal is building tools that integrate into the SOLIDWORKS UI:

1. Start with the VBA approach first (fastest feedback loop)
2. [Basic Add-in Skeleton](./cookbook/add-ins/basic-addin-skeleton.md)
3. Read [Add-in Development Workflow](./workflows/intermediate/addin-development-workflow.md)
4. Read [Best Practices](./patterns/best-practices.md) — Event Handling and Deployment sections
5. Read [Anti-Patterns](./patterns/anti-patterns.md) — focus on .NET Interop section

---

## Common Pitfalls to Avoid

Before writing significant code, skim [Anti-Patterns](./patterns/anti-patterns.md). The top three pitfalls that catch every beginner:

1. **"Embed Interop Types" = True** — causes silent runtime crashes. Always set to False.
2. **Not checking return values** — SOLIDWORKS returns null on failure, not exceptions. Always check.
3. **Not closing documents** — leads to memory leaks in batch operations. Always use `try/finally`.

---

## API Reference

When you need to look up a specific class or method:

- [ISldWorks](./api-reference/document-management/ISldWorks.md) — application object
- [IModelDoc2](./api-reference/document-management/IModelDoc2.md) — document base
- [IFeature](./api-reference/features/IFeature.md) — feature tree
- [IAssemblyDoc](./api-reference/document-management/IAssemblyDoc.md) — assemblies
- [ICustomPropertyManager](./api-reference/custom-properties/ICustomPropertyManager.md) — properties

Full reference: [api-reference/index.md](./api-reference/index.md)

---

## Community Resources

- **CodeStack (codestack.net)** — best community reference for SOLIDWORKS API examples
- **CADBooster** — tutorials explaining API concepts with diagrams
- **Stack Overflow [solidworks-api]** — specific technical questions
- **SOLIDWORKS Forums** — official community forum
- **help.solidworks.com** — official API documentation (requires SOLIDWORKS subscription or offline help)
