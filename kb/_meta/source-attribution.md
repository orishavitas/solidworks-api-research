# Source Attribution

All content in this knowledge base is synthesized from publicly available sources. This document records where each type of content originated.

**Last Updated:** 2026-03-26

---

## Primary Sources

### CodeStack (codestack.net)

**Type:** Community API reference website
**Role:** Primary reference for API patterns, code examples, and best practices
**Content contributed:** Connection patterns, feature iteration patterns, error handling approaches, add-in lifecycle documentation, community best practices
**License:** Content is publicly available; examples follow standard community sharing norms
**URL:** https://codestack.net
**GitHub mirror:** https://github.com/xarial/codestack

Sections of the knowledge base drawing heavily from CodeStack:
- All cookbook recipes (pattern basis)
- Patterns library (code snippets)
- Best practices (coding standards)
- API reference examples

---

### CADBooster

**Type:** Tutorial and documentation site
**Role:** Conceptual explanations, object model diagrams, beginner-oriented content
**Content contributed:** Object hierarchy explanations, document type relationships, beginner-facing descriptions of API concepts
**License:** Publicly available educational content
**URL:** https://cadbooster.com

Sections drawing from CADBooster:
- API reference — "What is this class" descriptions
- Getting started guide — conceptual framing
- Object hierarchy diagram

---

### GitHub: xarial/codestack

**Type:** Open-source code repository
**Role:** Verified, working code examples
**Content contributed:** Code patterns verified to compile and run; recipe code basis
**License:** MIT License
**URL:** https://github.com/xarial/codestack

Sections drawing from this repository:
- Cookbook recipe code (pattern basis)
- Patterns library code snippets

---

### SOLIDWORKS Official Developer Portal

**Type:** Official Dassault Systemes documentation
**Role:** Overview of development approaches, getting started documentation
**Content contributed:** Development approach descriptions (standalone vs. add-in vs. VBA), project setup guidance, version compatibility notes
**License:** Copyright Dassault Systemes; summarized and paraphrased
**URL:** https://developer.solidworks.com

Sections drawing from developer portal:
- Getting started guide (setup instructions)
- API reference — development approach section

---

### Stack Overflow [solidworks-api] Tag

**Type:** Developer Q&A community
**Role:** Practical solutions to real-world problems, edge cases, confirmed community patterns
**Content contributed:** Anti-patterns (documented from recurring questions), error handling patterns, interop configuration issues
**License:** CC BY-SA 4.0 (Stack Overflow content license); summarized and paraphrased
**URL:** https://stackoverflow.com/questions/tagged/solidworks-api

Sections drawing from Stack Overflow:
- Anti-patterns catalog (common failure patterns)
- Error handling — "Embed Interop Types" issue documentation
- Connection pattern selection guidance

---

### SOLIDWORKS User Forums

**Type:** Official Dassault Systemes community forum
**Role:** Real-world use case identification, community feature requests, version-specific behavior notes
**Content contributed:** Use case catalog basis, community demand ranking (most-requested automations), version-specific behavior notes
**License:** Copyright Dassault Systemes; summarized
**URL:** https://forum.solidworks.com

Sections drawing from forums:
- meta/gaps-and-next-steps.md — community demand ranking
- Workflow guides — use case prioritization
- Cookbook — recipe selection (what to cover first)

---

## Synthesis Layer

### NotebookLM (Google)

**Type:** AI synthesis tool
**Role:** Phase 2 synthesis — aggregated all Phase 1 source material into structured baseline summaries
**Content contributed:** 7 baseline documents that formed the foundation for Phase 3 specialist outputs
**URL:** https://notebooklm.google.com

All Phase 3 content was generated from Phase 2 NotebookLM baselines. The NotebookLM notebook synthesized the Phase 1 source documents listed above.

**Notebook URL:** ⚠️ Link not yet validated — see Phase 2 outputs for notebook reference

---

## Sources Not Acquired

### Official SOLIDWORKS API Help (help.solidworks.com)

**Status:** Not acquired in Phase 1
**Reason:** Requires active SOLIDWORKS subscription; offline help available with installation but not extracted
**Impact:** Method-level parameter types for several classes are inferred rather than official; two classes (IModelDocExtension, IFeatureManager) documented as stubs

**To access:** Install SOLIDWORKS and access Help → API Help, or navigate to help.solidworks.com with a valid subscription.

### SOLIDWORKS Object Model Reference

**Status:** Not acquired in Phase 1
**Reason:** Requires licensed access
**Impact:** Object model documentation generated from community sources; may miss some relationships

---

## Content Types and Their Sources

| Content Type | Primary Source | Secondary Source |
|---|---|---|
| API class descriptions | CADBooster, Developer Portal | CodeStack |
| Code examples | CodeStack / xarial/codestack | Stack Overflow |
| Error handling patterns | Stack Overflow, CodeStack | Forums |
| Anti-patterns | Stack Overflow | Forums |
| Best practices | CodeStack community standards | CADBooster |
| Object hierarchy | CADBooster, Developer Portal | NotebookLM synthesis |
| Use case catalog | Forums, CodeStack | Stack Overflow |
| Workflow guides | CodeStack, Developer Portal | Community patterns |
| Performance notes | CodeStack advanced content | Developer Portal |
| Deployment guidance | CodeStack, Community | Developer Portal |

---

## License Summary

| Source | License | Usage |
|---|---|---|
| CodeStack (codestack.net) | Public / MIT (GitHub) | Patterns and examples referenced; code paraphrased |
| CADBooster | Public educational | Concepts summarized and paraphrased |
| GitHub xarial/codestack | MIT License | Code patterns used as basis; not verbatim |
| SOLIDWORKS Developer Portal | Copyright Dassault | Summarized and paraphrased |
| Stack Overflow content | CC BY-SA 4.0 | Summarized; anti-patterns documented from patterns in answers |
| SOLIDWORKS Forums | Copyright Dassault | Summarized; use case identification only |

This knowledge base contains synthesized, paraphrased, and independently written content informed by these sources. It is not a verbatim reproduction of any source.

---

## Acknowledgments

This research project would not have been possible without the extensive community documentation efforts of:

- **Artem Taturevych** (CodeStack maintainer) — comprehensive SOLIDWORKS API examples library
- **Eddy Alleman** (CADBooster) — clear explanatory tutorials for SOLIDWORKS API
- The **Stack Overflow SOLIDWORKS API community** — real-world problem documentation
- The **SOLIDWORKS user forums** — use case identification and demand signals

---

## Reporting Inaccuracies

If you find content that conflicts with the official SOLIDWORKS API documentation:

1. Note the specific file path and section
2. Note what the official API Help says differently
3. Mark the discrepancy for the next update cycle

The most likely sources of inaccuracies are:
- Method parameter types (many inferred from examples rather than official signatures)
- Version-specific behavior (some content may apply only to certain SOLIDWORKS versions)
- IModelDocExtension and IFeatureManager stubs (these require official docs to complete)
