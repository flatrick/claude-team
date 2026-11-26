# A search with `rg --hidden` skipped the git-ignored `.worktrees/` folder

- Old ID: F-005
- Date: 2026-11-07
- Observation: The leader searched for a term with `rg --hidden` only.
  The `rg` command skipped the git-ignored `.worktrees/` folder.
  The leader reported an unsure "no match" to the operator.
- Evidence: `.worktrees/` is listed in `.gitignore`.
  The global CLAUDE.md already says to add `--no-ignore` when git-ignored files matter.
  Check of 2026-11-25: `rg -n 'worktrees' .gitignore` in the main checkout still shows `.worktrees/` (line 8).
  `rg -n -e '--no-ignore' ~/.claude/CLAUDE.md` returned no match. The statement about the global file: NOT RE-DERIVED (conditions gone — the file no longer has the text `--no-ignore`).
- Effect: The leader made a possibly false completeness claim to the operator.
- Cause: verified. `rg` skips git-ignored paths unless the command has `--no-ignore`.
- Fix: A `ripgrep` skill now exists (agent-skills branch `feat/ripgrep`, copy in `~/.claude/skills/ripgrep`).
- Status: closed (fixed: the `ripgrep` skill, commit `656b9f7` in the `agent-skills` repository)
  The operator made this decision on 2026-11-26.
  The decision: NOT RE-DERIVED (second-hand — the operator told the team lead, and the team lead told the scribe).
  Re-derive the commit, in a checkout of `agent-skills`: `git log --all --format='%h %s' -- ripgrep` gave `656b9f7 feat: add ripgrep skill` on 2026-11-26.
  Check that its `main` has it: `git merge-base --is-ancestor 656b9f7 origin/main` gave exit code 0 on 2026-11-26, without a new fetch.
  The skill gives the flag: `rg -n -e '--no-ignore' ~/.claude/skills/ripgrep/SKILL.md`.
