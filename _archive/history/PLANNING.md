<!-- SEED: type=application, status=ideation, seeded=2026-03-28 -->
# SolidWorks API Automation — PLANNING.md

## Type
Application (greenfield — ideation stage)

## Problem Statement
Automate repetitive SolidWorks CAD operations for loudspeaker enclosure design. Ori is a professional product designer who uses SolidWorks daily. Manual operations (parametric part generation, BOM extraction, drawing automation, export) consume significant time. The SolidWorks COM API can automate these, but requires careful architecture decisions before building.

## Tech Stack [OPEN — needs decision]

### Host Model Options
| Option | Pros | Cons |
|--------|------|------|
| **COM Add-in (.NET DLL)** | Runs inside SolidWorks, full API access, best performance | Requires registration, version-coupled, harder to debug |
| **Standalone App (C#/.NET)** | Independent process, easier to debug, can have its own UI | Out-of-process COM marshalling, slower, STA threading required |
| **Python (win32com)** | Rapid prototyping, AI-friendly, easy to iterate | Weak COM typing, no IntelliSense, performance overhead |
| **Web Service Bridge** | Web dashboard triggers CAD operations, shareable | Complex architecture, SolidWorks must be running |

### Language Decision
- C# (.NET 8+) — best COM interop, typed interfaces, production quality
- Python (win32com / comtypes) — fastest to prototype, aligns with AI-assisted development
- VBA Macros — SolidWorks native, but limited, no version control friendly

**Recommendation for Phase 1**: Start with Python (win32com) for rapid prototyping and research. Migrate to C# for production if the automation scope warrants it.

## Data Model [TO BE DEFINED]
What flows between SolidWorks and the automation layer:
- Part parameters (dimensions, material, grade) → SolidWorks Custom Properties
- Assembly structure → BOM tables, component tree
- Drawing metadata → title block data, view configurations
- Export artifacts → PDF, DXF, STEP files

## API Surface [TO BE EXPLORED]
Key SolidWorks API interfaces:
- `ISldWorks` — application entry point
- `IModelDoc2` — active document
- `IFeatureManager` — feature creation (extrusions, cuts, fillets)
- `ISketchManager` — 2D sketch creation
- `IAssemblyDoc` — assembly operations
- `IDrawingDoc` — drawing operations
- `IModelDocExtension.SaveAs()` — export
- `ICustomPropertyManager` — custom properties (dimensions, BOM data)
- `IConfigurationManager` — configuration management

## Deployment Strategy [TO BE DECIDED]
- Local tool (scripts run on Ori's machine where SolidWorks is installed)
- Desktop app with UI (WPF/WinForms for C#, tkinter/Qt for Python)
- CLI tool (most likely for Phase 1)
- Web dashboard (future — if team needs access)

## Security Considerations
- SolidWorks COM API requires STA (Single Threaded Apartment) threading
- Version compatibility: API surface changes between SW versions (2024, 2025, 2026)
- File locking: SolidWorks holds exclusive locks on open documents
- No credentials or network access needed for local automation

## UI/UX Needs [TO BE DECIDED]
- Phase 1: CLI only (Python scripts with argparse)
- Phase 2: Simple GUI if warranted
- Future: Web dashboard if sharing with team

## Phase Breakdown

### Phase 1: Research & Architecture [NEXT]
- Decide host model (Python prototype vs C# production)
- Test COM connection: open SolidWorks, get ISldWorks, read active document
- Document API quirks (threading, version differences, error handling)
- Create typed wrapper for core interfaces
- AC: Given SolidWorks is installed, When Python script connects via win32com, Then ISldWorks object is obtained and active document name is printed

### Phase 2: Core API Wrapper
- Typed Python classes around untyped COM interfaces
- Error handling with IErrorInfo
- Configuration for target SW version
- AC: Given wrapper classes exist, When a test part is opened, Then all custom properties can be read and written without raw COM calls

### Phase 3: First Automation — Parametric Enclosure Generator
- Input: enclosure dimensions (H, W, D), material, wall thickness
- Output: SolidWorks part file with parametric features
- This directly connects to Apex Speaker domain
- AC: Given valid enclosure parameters, When generator runs, Then a .sldprt file is created with correct dimensions and features

### Phase 4: Testing with Real Parts
- Run against Ori's actual design library
- BOM extraction from real assemblies
- Drawing automation for production drawings
- AC: Given a real assembly file, When BOM extractor runs, Then all components are listed with correct quantities and properties

## Open Questions
- Which SolidWorks version is currently installed? (affects API compatibility)
- What are the top 3 most time-consuming manual CAD operations to automate first?
- Should the tool eventually integrate with Apex Speaker (e.g., acoustic simulation results → enclosure parameters → auto-generated CAD)?
- Is there an existing macro library or templates to build on?
- Python or C# for Phase 1? (recommend Python for speed, migrate later)

## Skill Loadout
- **SEED** (ideation) — this doc, plus `/seed add-type` for custom solidworks-macro type
- **Beads** (task tracking) — Phase 1 research tasks
- **GSD** (execution) — once architecture is decided
- **Haiku** (coding) — mass wrapper class generation around COM interfaces
