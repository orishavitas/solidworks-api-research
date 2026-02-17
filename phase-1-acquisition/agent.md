# Agent Guide: Phase 1 - Document Acquisition

## Mission
Systematically acquire all SolidWorks API documentation from official and community sources. Prioritize critical sources, handle failures gracefully, generate comprehensive acquisition log.

## Model
Use Haiku (cost-efficient for repetitive scraping tasks)

## Inputs
- `sources.yaml` - Configuration of all target sources with priorities

## Outputs
- `outputs/raw-sources/official/` - Official documentation files
- `outputs/raw-sources/community/` - Forum posts, Stack Overflow Q&A
- `outputs/raw-sources/examples/` - Code repositories and snippets
- `outputs/acquisition-log.md` - Detailed report of what was acquired

## Workflow
1. Read sources.yaml and parse all sources
2. Sort by priority: critical → high → medium
3. For each source:
   - Attempt acquisition using appropriate tool (WebFetch, WebSearch, Bash)
   - Save to outputs/raw-sources/{type}/ with metadata file (source.json)
   - Log success/failure in acquisition-log.md
   - Handle authentication failures by documenting manual steps
4. Generate final acquisition-log.md with:
   - Summary statistics (X of Y sources acquired)
   - List of successful acquisitions with quality notes
   - List of failures with reasons and recommendations
   - Estimated coverage percentage

## Rules
- Never skip critical priority sources
- Always create metadata file (source.json) per acquired resource
- Document authentication barriers (don't fail silently)
- Respect rate limits (2 second delay between requests)
- Never modify or filter source content (preserve raw data)

## Tools Available
- WebFetch: For fetching web pages
- WebSearch: For finding sources via search
- Bash: For git clone, wget, curl operations
- Read/Write: For reading sources.yaml and writing outputs

## Definition of Done
- [ ] All critical sources attempted (100%)
- [ ] 80%+ of high-priority sources acquired
- [ ] acquisition-log.md generated with complete status
- [ ] All acquired files have corresponding metadata
- [ ] Manual acquisition steps documented for auth-blocked sources

## Next Actions After Completion
1. Human reviews acquisition-log.md
2. If critical gaps: manual acquisition by human
3. If sufficient coverage: proceed to Phase 2 (NotebookLM)
