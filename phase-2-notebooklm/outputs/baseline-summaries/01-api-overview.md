# SOLIDWORKS API: Overview & Architecture

**Source:** NotebookLM Synthesis — Query 1
**Note Title:** The SOLIDWORKS API: Architecture, Development and Automation Strategies

---

## What is the SOLIDWORKS API?

The SOLIDWORKS API is a programmable interface designed to allow users and developers to automate tasks, extend the software's functionality, and integrate SOLIDWORKS with external systems. It is primarily built around a comprehensive hierarchy of programming objects that mirrors the structure of the application itself.

## Overall Architecture

The API's architecture is rooted in an **Object Model containing 458 distinct interfaces**.

### Key Architectural Components

- **ISldWorks (Top-Level Object):** The root application object. Provides application-level functionality such as opening, closing, and creating documents, managing add-ins, manipulating toolbars, and arranging windows.

- **IModelDoc2:** Accessed directly through `ISldWorks`. Governs document-level actions like rebuilding the document, managing custom properties, and adding configurations.

- **Document Type Hierarchies:** Specialized document interfaces inherit from `IModelDoc2`:
  - `IPartDoc` — part files
  - `IAssemblyDoc` — assembly files
  - `IDrawingDoc` — drawing files

- **Feature Architecture:** Features are divided into:
  - Specific Feature Objects (represent the feature itself: extrude, sketch, etc.)
  - Feature Data Objects (contain the underlying parameters and settings)

- **IModelDocExtension:** Provides 300+ additional members beyond IModelDoc2.

## Main Development Approaches

Five primary approaches, each with specific advantages and tradeoffs:

### 1. VBA Macros
- **Strengths:** Highly beginner-friendly. Pre-installed in SOLIDWORKS (Tools > Macro > New). No external IDE needed. Easy deployment.
- **Limitations:** No code protection — source visible to anyone.
- **Best for:** Beginners, quick automations, internal tools.

### 2. Add-ins (COM DLLs)
- **Strengths:** Full API scope, strong reliability. Persistent, loads with SOLIDWORKS. Custom UI via `IPropertyManagerPage2`. WPF task panes.
- **Limitations:** Complex debugging. Potential multi-add-in conflicts if COM type libraries mismanaged.
- **Best for:** Production tools, custom UI, full-featured integrations.

### 3. Stand-Alone Applications
- **Strengths:** Simple to deploy (Visual Studio + C#/VB.NET). ROT pattern for multi-session management.
- **Limitations:** Must manage active instances manually. Connection method limitations.
- **Best for:** Batch processing, external integrations, utilities.

### 4. VSTA Macros
- **Strengths:** Binary code protection. Uses C# or VB.NET natively.
- **Limitations:** Moderate complexity vs VBA.
- **Best for:** IP-protected macros, advanced scripting.

### 5. Scripts
- **Strengths:** Most accessible for absolute beginners.
- **Limitations:** No code protection.
- **Best for:** Simple one-off automations.

## Types of Automation Enabled

- **Document & Property Management:** Batch open/save/create, custom property R/W
- **Batch Export/Conversion:** IGES, STEP, Parasolid, PDF batch export
- **Design & Feature Manipulation:** Create/modify features, Feature Manager automation
- **Assembly Operations:** Navigate tree, manipulate components, performance optimization
- **Drawing Automation:** Generate drawings, insert annotations, extract markup
- **Custom UI & Features:** PropertyManager pages, WPF task panes, Custom Macro Features
- **Advanced Analysis:** Distance heat mapping, geometric face indexing

## .NET Best Practice Note

When developing in .NET (Stand-alone apps or Add-ins), developers MUST:
- Use **Primary Interop Assemblies (PIA)** rather than COM type libraries
- Set **"Embed Interop Types" to False** for .NET Framework 4.0+
- Reference PIAs via NuGet or local third-party folders (NOT from SOLIDWORKS installation directories)
