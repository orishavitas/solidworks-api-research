# SOLIDWORKS API: Categories & Topic Areas

**Source:** NotebookLM Synthesis — Query 2
**Note Title:** A Comprehensive Guide to SOLIDWORKS API Architecture and Implementation

---

## API Category Reference

### 1. Document Management

**Interfaces:** `ISldWorks`, `IModelDoc2`, `IPartDoc`, `IAssemblyDoc`, `IDrawingDoc`

**Operations:**
- Opening, closing, creating, and saving documents
- Changing the active document
- Rebuilding documents
- Adding configurations
- Arranging windows and icons

**Typical Use Cases:**
- Batch export to IGES, STEP, Parasolid
- Bulk file management and conversion
- Automated document processing pipelines

---

### 2. Features & Sketches

**Interfaces:** `IExtrudeFeatureData2`, `ISketch`, Feature Data Objects, Specific Feature Objects

**Operations:**
- Creating and modifying model features
- Programmatic manipulation of the Feature Manager design tree
- Geometric operations

**Typical Use Cases:**
- Automating repetitive modeling tasks
- Converting solid bodies to surface bodies via macro features
- Distance heat mapping and face indexing algorithms
- In-process API calls for complex geometry

---

### 3. Assemblies

**Interfaces:** `IAssemblyDoc` (inherits from `IModelDoc2`)

**Operations:**
- Component manipulation
- Navigating the assembly tree
- Handling complex multi-part interactions

**Typical Use Cases:**
- Automating large assembly configurations
- Analyzing assembly structures
- Batch exporting components
- Performance optimization for large assemblies

---

### 4. Drawings

**Interfaces:** `IDrawingDoc` (inherits from `IModelDoc2`)

**Operations:**
- Creating and modifying drawings
- Managing annotations and views

**Typical Use Cases:**
- Automatically generating 2D drawings from 3D models
- Batch exporting drawing PDFs
- "Insert Note" automation for standardizing annotations
- Extracting markup data

---

### 5. Custom Properties

**Interfaces:** `IModelDoc2` (primary access point)

**Operations:**
- Reading, writing, managing custom document properties and metadata

**Typical Use Cases:**
- Standardizing metadata across company files
- Batch-updating title block information
- ERP/PLM system data integration
- BOM automation

---

### 6. Add-in Development & Custom User Interfaces

**Interfaces:** `IPropertyManagerPage2`, framework abstractions (SwEx, xCAD.NET, SolidDNA)

**Operations:**
- Creating persistent COM-based DLL add-ins
- Building custom UI panels in PropertyManager
- Integrating WPF task panes

**Typical Use Cases:**
- Full-featured custom tools native to SOLIDWORKS UI
- User workflow streamlining without standalone macros
- Company-specific design tools

---

### 7. Events

**Interfaces:** Application-level and document-level event handlers

**Operations:**
- Listening for and reacting to software triggers
- Document save events, user actions, button clicks

**Typical Use Cases:**
- Automated workflows triggered without user prompts
- Pre-save validation of custom properties
- Error recovery automation
- Reactive UI updates

---

### 8. PDM (Product Data Management)

**Interfaces:** SOLIDWORKS PDM Professional API, SOLIDWORKS Document Manager API

**Operations:**
- Interacting with vault files
- Extracting metadata
- Managing document references without full SOLIDWORKS load

**Typical Use Cases:**
- Automating vault state transitions
- Bulk-updating file data cards
- Synchronizing PDM variables with external databases
- Workflow automation

---

### 9. eDrawings

**Interfaces:** SOLIDWORKS eDrawings API

**Operations:**
- Hosting viewers in Windows Forms and WPF controls
- Exporting files
- Collecting measurement and markup data

**Typical Use Cases:**
- Custom viewing applications
- Batch PDF exports (no full SOLIDWORKS license needed)
- Client markup and measurement data collection

---

### 10. Custom Macro Features (Advanced)

**Interfaces:** Macro-based (embedded in document) or COM-based (separate DLLs)

**Operations:**
- Generating features that embed directly in the Feature Manager tree
- Custom rebuild logic

**Typical Use Cases:**
- Company-specific proprietary features
- Features that rebuild like native SOLIDWORKS features
- Custom geometric operations, surface conversions
- Complex parametric algorithms

---

## Object Hierarchy Quick Reference

```
ISldWorks (Application)
├── IModelDoc2 (Active Document)
│   ├── IPartDoc
│   ├── IAssemblyDoc
│   └── IDrawingDoc
├── Document Manager API (standalone, lightweight)
└── PDM Professional API (vault operations)

IModelDoc2
├── Custom Properties
├── Configurations
├── Features (IFeature)
│   ├── ISketch
│   ├── IExtrudeFeatureData2
│   └── ... (domain-specific feature data objects)
└── IModelDocExtension (300+ additional members)
```
