# The validation rule names an older OpenSpec version than the installed one

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `req-release-tag`, preset `requirements-standard`, pane %1.
- Observation: On this machine, `openspec --version` prints `2.2.0`.
  [openspec-validation-warnings.md](../.claude/rules/openspec-validation-warnings.md) says: "OpenSpec 1.16.1 cannot check the content of archived changes again."
  The rule does not say if this limit applies to 2.2.0.
  `req-release-tag` reported the difference. The scribe re-derived both facts on 2026-11-26.
- Evidence:
  - The installed version: `openspec --version`.
  - The rule text, at commit `c739a85` of `origin/main`: `rg -n 'OpenSpec 1\.16\.1' .claude/rules/openspec-validation-warnings.md`.
- Not isolated: Nobody tested the limit of `--archived` on 2.2.0. The scribe did not test it.
- Cause: not verified.
- Effect: An agent that reads the rule cannot know if the limit is true for the installed version.
- Open questions: Does `openspec validate --archived` in 2.2.0 check the content of archived changes?
- Status: open
