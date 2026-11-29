# A large Bash command with heredocs failed with a quoting error

- Date: 2026-11-29
- Claude Code version: 2.1.332.
- Setup: Windows 11, team `session-85580af7`, teammate `friction-scribe`, preset `friction-scribe`, pane %4. The Bash tool runs Git Bash (`GNU bash, version 5.3.15`).
- Observation: The scribe sent one Bash command of 86 lines. It wrote three entry texts with heredocs (two `<<EOF`, one `<<'EOF'`) and then ran several checks.
  The tool returned exit code 2 and this error:

  ```
  /usr/bin/bash: -c: line 86: unexpected EOF while looking for matching `"'
  ```

  After the error, `git status --short` showed no change in the friction worktree. Thus no part of the command wrote a file there.
  `bash -n` on the command text from the transcript gave exit code 0. Thus Bash accepts the syntax of that text from a file.
- Timeline (UTC): 09:43:26 the call. 09:43:27 the error.
- Evidence: the scribe ran these checks on 2026-11-29.
  - The call and the error are in `~/.claude/projects/C--src-github-flatrick-claude-team--worktrees-fix-release-tag-untracked/431909f4-d3ed-4614-a643-a13f90255405.jsonl`, a local file on the Windows machine. Find them with `rg -n 'unexpected EOF while looking for matching' <file>`.
  - The syntax check: write the `command` value of that Bash call to a file, then run `bash -n <file>`.
  - The empty status: the `git status --short` call directly after the error, in the same transcript.
- Cause: not verified. The difference between the tool run and `bash -n` suggests a step of the Bash tool that quotes or wraps the command (inferred). The scribe did not test this.
- Effect: one failed call and one check call. The scribe then wrote the files with the `Write` and `Edit` tools, and these calls succeeded.
- Status: open
- Not isolated: the scribe did not run a smaller command to find the text that causes the error.
