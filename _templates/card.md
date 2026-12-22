---
title: "<Card title>"
type: api-card            # api-card | recipe | workflow | pattern | guide
layer: B
interface: IExample       # api-card only
tasks: [task-slug, other-slug]
confidence: unknown       # high | medium | low | unknown
sw_checked: none          # none | interop version checked against, e.g. 29.5.1.1
verified_sw2021: false
status: unverified        # stub | unverified | verified
compiles_csharp5: unknown # true | false | unknown
---
# <Card title>

## Signature
`ReturnType IExample.Method(type Name, ref int Errors)`

## Parameters
| Name | Type | Unit / values | Meaning |
|---|---|---|---|

## Returns
What it returns, including the failure value (null, false, error code).

## Example
```csharp
// C# 5, meters, explicit casts, null checks
```

## Pitfalls
- symptom -> fix

## Verified
Not verified on SolidWorks 2021.
