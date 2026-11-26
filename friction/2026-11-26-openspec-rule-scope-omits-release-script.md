# The scope of the OpenSpec rule does not name the release script

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `req-release-tag`, preset `requirements-standard`, pane %1, OpenSpec change `release-tag-untracked`.
- Observation: The "Rule" section of [openspec-workflow.md](../.claude/rules/openspec-workflow.md) requires an OpenSpec change for behavior of `claude-team` or `scripts/install-tool.cs`.
  It does not name `scripts/release.cs`.
  The specs under `openspec/specs/tooling/release/` specify that script. For example, the `tag` spec says that it defines the `tag` mode of `scripts/release.cs`.
  `openspec/config.yaml` does not name the script either.
  `req-release-tag` reported the difference. The scribe re-derived these facts on 2026-11-26, at commit `c739a85` of `origin/main`.
- Evidence:
  - The scope text: `rg -n 'scripts/' .claude/rules/openspec-workflow.md`.
  - The specs: `ls openspec/specs/tooling/release` and `rg -n 'scripts/release\.cs' openspec/specs/tooling/release`.
  - The missing name: `rg -n 'release' .claude/rules/openspec-workflow.md openspec/config.yaml` finds nothing.
- Cause: not verified.
- Effect: The text of the rule does not require an OpenSpec change for a behavior change in `scripts/release.cs`, although specs describe that behavior.
  An agent that follows only the rule text can change the script and leave the specs out of date (inferred, not observed).
  In this trial, the change `release-tag-untracked` still used OpenSpec.
- Status: open
