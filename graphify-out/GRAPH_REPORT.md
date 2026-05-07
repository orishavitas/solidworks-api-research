# Graph Report - C:\Users\OriShavit\Documents\GitHub\solidworks-api-research  (2026-05-06)

## Corpus Check
- 19 files · ~250,873 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 132 nodes · 217 edges · 17 communities detected
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 8 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- [[_COMMUNITY_Community 0|Community 0]]
- [[_COMMUNITY_Community 1|Community 1]]
- [[_COMMUNITY_Community 2|Community 2]]
- [[_COMMUNITY_Community 3|Community 3]]
- [[_COMMUNITY_Community 4|Community 4]]
- [[_COMMUNITY_Community 5|Community 5]]
- [[_COMMUNITY_Community 6|Community 6]]
- [[_COMMUNITY_Community 7|Community 7]]
- [[_COMMUNITY_Community 8|Community 8]]
- [[_COMMUNITY_Community 9|Community 9]]
- [[_COMMUNITY_Community 10|Community 10]]
- [[_COMMUNITY_Community 11|Community 11]]
- [[_COMMUNITY_Community 12|Community 12]]
- [[_COMMUNITY_Community 13|Community 13]]
- [[_COMMUNITY_Community 14|Community 14]]
- [[_COMMUNITY_Community 15|Community 15]]
- [[_COMMUNITY_Community 16|Community 16]]

## God Nodes (most connected - your core abstractions)
1. `SelectionExtractor` - 22 edges
2. `ClaudeClient` - 10 edges
3. `MateExtractor` - 10 edges
4. `ReportBuilder` - 9 edges
5. `ReviewPanel` - 8 edges
6. `SwClaudeReviewAddin` - 6 edges
7. `validatePhaseStructure()` - 6 edges
8. `main()` - 6 edges
9. `ModelExtractor` - 6 edges
10. `validatePhaseReadiness()` - 5 edges

## Surprising Connections (you probably didn't know these)
- None detected - all connections are within the same source files.

## Communities

### Community 0 - "Community 0"
Cohesion: 0.18
Nodes (5): ClaudeClient, SwClaudeReview, ReviewPanel, SwClaudeReview, UserControl

### Community 1 - "Community 1"
Cohesion: 0.19
Nodes (1): SelectionExtractor

### Community 2 - "Community 2"
Cohesion: 0.23
Nodes (7): BoundingBoxSummary, ComponentSummary, ConnectionSummary, MassSummary, ModelExtractor, ModelSummary, SwClaudeReview

### Community 3 - "Community 3"
Cohesion: 0.29
Nodes (2): MateExtractor, SwClaudeReview

### Community 4 - "Community 4"
Cohesion: 0.33
Nodes (2): ReportBuilder, SwClaudeReview

### Community 5 - "Community 5"
Cohesion: 0.47
Nodes (9): checkFileExists(), checkOutputExists(), createPhaseTransitionLog(), createPromotionSummary(), displayPhaseStatus(), getPhasePath(), getProjectRoot(), main() (+1 more)

### Community 6 - "Community 6"
Cohesion: 0.42
Nodes (9): checkDirectory(), checkFile(), displayValidationResults(), getPhasePath(), getProjectRoot(), main(), saveValidationReport(), validateAllPhases() (+1 more)

### Community 7 - "Community 7"
Cohesion: 0.5
Nodes (8): displayPhaseInfo(), getPhasePath(), getProjectRoot(), loadPhaseAgent(), loadPhaseConfig(), logPhaseExecution(), main(), validatePhase()

### Community 8 - "Community 8"
Cohesion: 0.32
Nodes (3): ISwAddin, SwClaudeReview, SwClaudeReviewAddin

### Community 9 - "Community 9"
Cohesion: 0.4
Nodes (4): PointSummary, SelectionItemSummary, SelectionSummary, SwClaudeReview

### Community 10 - "Community 10"
Cohesion: 0.5
Nodes (2): ScreenshotCapture, SwClaudeReview

### Community 11 - "Community 11"
Cohesion: 1.0
Nodes (0): 

### Community 12 - "Community 12"
Cohesion: 1.0
Nodes (0): 

### Community 13 - "Community 13"
Cohesion: 1.0
Nodes (0): 

### Community 14 - "Community 14"
Cohesion: 1.0
Nodes (0): 

### Community 15 - "Community 15"
Cohesion: 1.0
Nodes (0): 

### Community 16 - "Community 16"
Cohesion: 1.0
Nodes (0): 

## Knowledge Gaps
- **14 isolated node(s):** `SwClaudeReview`, `SwClaudeReview`, `SwClaudeReview`, `ModelSummary`, `ComponentSummary` (+9 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **Thin community `Community 11`** (1 nodes): `AssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 12`** (1 nodes): `Register-Admin.ps1`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 13`** (1 nodes): `Register.ps1`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 14`** (1 nodes): `AssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 15`** (1 nodes): `Register-Admin.ps1`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 16`** (1 nodes): `Register.ps1`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `SelectionExtractor` connect `Community 1` to `Community 9`?**
  _High betweenness centrality (0.115) - this node is a cross-community bridge._
- **What connects `SwClaudeReview`, `SwClaudeReview`, `SwClaudeReview` to the rest of the system?**
  _14 weakly-connected nodes found - possible documentation gaps or missing edges._