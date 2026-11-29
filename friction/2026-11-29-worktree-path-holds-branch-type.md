# A worktree path holds the branch type, against the worktree rule

- Date: 2026-11-29
- Claude Code version: 2.1.332.
- Setup: Windows. The leader of team `session-85580af7` and its teammates work in the worktree `.worktrees/fix/release-tag-untracked`, branch `fix/release-tag-untracked`.
- Observation: The folder of the worktree is `.worktrees/fix/release-tag-untracked`.
  `.claude/rules/worktree-workflow.md` says that the folder is `.worktrees/<slug>/`, without the type prefix.
  The rule permits another location only for a specific need, and it asks for a stated reason. The scribe saw no stated reason.
- Evidence: the scribe ran these checks on 2026-11-29.
  - The path: `git worktree list` shows `.worktrees/fix/release-tag-untracked` with `[fix/release-tag-untracked]`.
  - The rule: `rg -n 'worktrees/<slug>|without the type prefix' .claude/rules/worktree-workflow.md`.
  - The first reflog record of the worktree: `git -C .worktrees/fix/release-tag-untracked reflog --date=iso` shows 2026-11-29 09:45:55 +0100 for the oldest record.
  - A search of the local Claude Code transcripts found no match: `rg -l 'worktree add[^"]{0,150}release-tag-untracked' ~/.claude/projects`. The scribe ran it before this entry existed. It does not find a command that uses variables, or a command that ran outside Claude Code.
  - A search of `src/` and `scripts/` found no `worktree add` command: `rg -n 'worktrees|worktree add' src scripts`. The only match is a line in `src/ClaudeTeam/team-leader.md` about the removal of a worktree.
- Cause: not verified. The scribe does not know who or what created the worktree.
- Effect: none observed.
- Status: open
