# A leader `rg` call with no path waited on standard input

- Date: 2026-11-08
- Claude Code version: 2.1.319.
- Setup: team leader session. A Bash call without a terminal. The same call also ran a worktree add.
- Observation: The leader ran `rg -n ... 'FRICTION.md|friction log|friction-log'` with no path argument.
  `rg` read standard input and waited.
  The Bash call hit its 120 s timeout and moved to the background.
  The leader stopped it with `TaskStop`.
  The leader reran with `.` as the path and `</dev/null`.
  The worktree add in the same call did not run.
  The call started at about 21:33 local time (UTC+1), from the `ps` start time. The `TaskStop` came after the 120 s timeout.
- Evidence: the command text is in the stopped task `b35tf1kte` in the leader session. NOT RE-DERIVED (second-hand — the leader saw it; the scribe did not).
  The documented behavior: `man rg | rg -n -i 'stdin'` (ripgrep 15.2.0) says: "ripgrep will automatically detect if stdin is a readable file and search stdin for a regex pattern, e.g. ls | rg foo. In some environments, stdin may exist when it shouldn't. To turn off stdin detection, one can explicitly specify the directory to search".
  `rg --help` does not state the rule in the lines that the scribe searched.
- Cause: verified for the rule in the man page. That the call had a readable stdin is inferred from the wait.
- Effect: About two minutes lost. The worktree add in the same call did not run.
- Status: open.
- Case 2 (2026-11-29, Claude Code 2.1.332, Windows): the leader session of team `session-85580af7`. The command was `cat`, not `rg`. The class is the same: a command with no input file waited on standard input.
  - Observation: The leader ran a Bash command chain that started with `cd <dir> && cat > /dev/null && true; ...`.
    The bare `cat` had no input file and no input redirect.
    The Bash call hit its 120 s timeout and moved to the background. The leader stopped it with `TaskStop`.
    A later `awk` command in the same chain had `< /dev/null`.
  - Timeline (UTC): 09:32:37 the call. 09:34:37 the move to the background. 09:34:40 the `TaskStop`.
  - Evidence: the scribe read these records on 2026-11-29: `rg -n 'cat > /dev/null && true|did not complete within its 120s' ~/.claude/projects/C--src-github-flatrick-claude-team--worktrees-fix-release-tag-untracked/85580af7-cbc2-4d83-9d40-f0f648b61009.jsonl`.
    The statement that no file changed: NOT RE-DERIVED (second-hand — the leader reported it; the scribe did not compare the files).
  - Cause: verified for the command text. The leader made the error. That `cat` waited for the end of standard input is inferred from the timeout and the missing input.
  - Effect: About two minutes lost. The commands after `cat` did not run before the `TaskStop` (inferred from the order of the chain).
