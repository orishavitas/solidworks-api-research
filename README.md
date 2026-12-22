# SolidWorks API research

Claude-driven SolidWorks 2021 automation for Compulocks hardware design: a job pipeline that builds and checks CAD features by code, and the API knowledge base it reads.

Structured with the Interpretable Context Methodology (ICM, Van Clief & McDermott, arXiv:2603.16021): the folders are the agent architecture.

- Agents start at [AGENTS.md](AGENTS.md) (`CLAUDE.md` points there).
- The job pipeline is on one screen in [CONTEXT.md](CONTEXT.md).
- The knowledge base router is [kb/CONTEXT.md](kb/CONTEXT.md); the generated card list is `kb/_index.md`.
- The core rules every SolidWorks step loads are in `_shared/rules.md`.
- The retired SwClaudeReview add-in is in `_archive/addin-swclaudereview/`; its code is kept as proven SW2021 API usage.
- History: [CHANGELOG.md](CHANGELOG.md). The finished v1 research pipeline is in `_archive/pipeline-v1/`.

Requirements: Windows, SolidWorks 2021 (SP5.1), .NET Framework 4.x, Claude Code desktop in a local session with SolidWorks open.
