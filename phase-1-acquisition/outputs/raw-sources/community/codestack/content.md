# CodeStack: SOLIDWORKS API Examples Repository

## Overview

CodeStack is a free online resource dedicated to learning and automating SOLIDWORKS engineering software. The repository hosts hundreds of code examples and useful macros available for download.

## Main Sections

The project is organized into six primary areas:

1. **SOLIDWORKS Tools** - Automation macros designed to enhance SOLIDWORKS productivity
2. **SOLIDWORKS API** - Examples and tutorials covering API usage and macro development
3. **SOLIDWORKS PDM Professional API** - Resources for automating PDM Professional systems
4. **SOLIDWORKS Document Manager API** - Guides for accessing file metadata via API
5. **SOLIDWORKS eDrawings API** - Examples for automating eDrawings functionality
6. **Visual Basic** - VBA tutorials applicable to CAD systems and office applications

## Repository Statistics

- **Stars:** 304
- **Forks:** 88
- **Contributors:** 9
- **Primary Language:** VBA (79.4%)
- **Secondary Languages:** C# (13.4%), Visual Basic .NET (5.3%)

## Community & Contribution

CodeStack welcomes contributions from developers who identify errors, typos, or wish to expand existing content. The repository operates under an MIT license and maintains active engagement with its user community through GitHub.

**Website:** https://www.codestack.net

---

## CodeStack SOLIDWORKS API Examples (SwEx Framework)

This GitHub repository contains practical implementations for SOLIDWORKS, eDrawings, and related APIs using the SwEx Framework.

### SwEx Framework Examples

The repository includes multiple add-in and macro feature projects demonstrating:

**Core Add-in Examples:**
- "quick exporting of the selected component in the assembly to one of neutral formats (IGES, STEP or Parasolid)"
- Insert Note functionality for drawing annotations
- Distance heat mapping for spatial analysis
- Custom API creation for geometric operations

**Advanced Features:**
- Converting solid bodies to surface bodies using macro features
- Face indexer demonstrations showing in-process API calls
- Issues manager with WPF task pane integration
- Linked geometry capabilities for external file references

### eDrawings API Section

The eDrawings examples focus on:
- Batch PDF export functionality via eDrawings printing
- Windows Forms and WPF control hosting
- Measurement and markup data collection

### Repository Statistics

The codebase comprises "C# 74.7%" and "Visual Basic .NET 24.8%" implementations, with 65 stars and 61 forks. All code is distributed under the MIT license, making it freely available for development purposes.

The project references the SwEx Framework at codestack.net for comprehensive documentation and additional resources.

---

## Getting Started: Developing Applications with SOLIDWORKS API

### Best Practices for .NET Development

#### Application Development Methods

Five primary approaches for SOLIDWORKS API development:

1. **VBA Macros** - Beginner-friendly with easy deployment but lacks code protection
2. **Add-ins** - Offers full API scope and strong reliability, though debugging is complex
3. **VSTA Macros** - Provides binary code protection with moderate difficulty
4. **Stand-Alone Applications** - Simple to deploy, requiring only a development IDE
5. **Scripts** - Most accessible for beginners but without code protection

#### .NET Project References

For .NET developers, two methods exist for enabling SOLIDWORKS COM communication:

**COM Type Libraries**: Direct reference to `.tlb` files through Visual Studio's COM tab. These generate unsigned interops, which can cause conflicts in multi-add-in environments.

**Primary Interop Assemblies (PIA)**: Pre-compiled interops shipped with SOLIDWORKS, offering "strong named" assemblies for enhanced reliability across versions.

**Recommended Approach:**
The guide emphasizes using "Primary Interop Assemblies (PIA) shipped with installation and avoid using the COM type libraries." Rather than referencing interops from installation directories, developers should leverage NuGet packaging or maintain local third-party folders to ensure cross-machine compatibility and support CI/CD workflows.

---

Sources:
- https://github.com/xarial/codestack
- https://www.codestack.net/
- https://www.codestack.net/solidworks-api/

Fetched: 2026-03-23
