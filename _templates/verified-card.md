---
title: "<Task that was proven>"
type: recipe
layer: B
tasks: [task-slug, other-slug]
confidence: high
sw_checked: 29.5.1.1
verified_sw2021: true
status: verified
compiles_csharp5: true
sw_version: "<swApp.RevisionNumber()>"
date: YYYY-MM-DD
job: "<job name>"
measured_result: "<intended X mm, measured Y mm, 0 rebuild errors>"
code_path: "stages/03_build/output/<job>/<file>.cs"
---
# <Task that was proven>

## Signature
The exact calls used.

## Parameters
| Name | Value used | Why |
|---|---|---|

## Returns

## Example
```csharp
// the code that actually ran
```

## Pitfalls
- symptom -> fix

## Verified
- SolidWorks: <revision>, date: <YYYY-MM-DD>, job: <job>
- Intended vs measured: <values>
- Rebuild errors: 0. Result JSON: <path>
- Not verified: <list, or "nothing further">
