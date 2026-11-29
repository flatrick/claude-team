# A teammate start failed on Windows: the pane shell did not know `exec`

- Date: 2026-11-29
- Claude Code version: 2.1.332.
- Setup: Windows 11, psmux.
  First attempt: team `session-1cd3c376`, teammate `windows-tests`, preset `test-runner`, pane `%5`. The leader started in the worktree `.worktrees/fix/release-tag-untracked`.
  Second attempt: a new leader, team `session-85580af7`, with the same goal.
- Observation: The Agent tool reported "Spawned successfully", and the team config listed the member with `tmuxPaneId` `%5` and `backendType` `tmux`.
  The pane existed, but the leader got no first message from the teammate.
  Start checks 1 and 2 passed. Check 3 (the first message) failed.
  The pane showed:

  ```
  C:\Users\patri\scoop\shims\fzf.exe
  PsFzf imported
  exec: The term 'exec' is not recognized as a name of a cmdlet, function, script file, or executable program.
  Check the spelling of the name, or if a path was included, verify that the path is correct and try again.
  ```

  The first two lines look like output of a PowerShell profile (inferred).
  At that time, `psmux -V` in the first leader session printed `psmux 3.4.0 (20aa1d7 2026-10-13)`.
  In the second session, the starts of `windows-tests` (pane `%2`), `windows-fix` (pane `%3`), and `friction-scribe` (pane `%4`) passed all three checks.
  There, `psmux -V` printed `psmux 3.4.0 (e0a65e53 2026-11-29)` at about 09:28Z.
  In the second session, `psmux show-options -g` gave `C:\Program Files\PowerShell\7\pwsh.exe` for `default-shell` and for `default-command`.
  Thus the later starts passed while these two options named PowerShell.
- Timeline (UTC on 2026-11-29):
  - 09:11:10 The first leader called the Agent tool for `windows-tests`.
  - 09:11:46 The first leader captured pane `%5` and the versions.
  - 09:21:16 The last write time of `~/.cargo/bin/psmux.exe`.
  - 09:28:59 The second leader started `windows-tests`. This start passed.
  - 09:35:04 It started `windows-fix`. This start passed.
  - 09:41:58 It started `friction-scribe`. This start passed.
- Evidence: the scribe ran these checks on 2026-11-29. The transcripts are local files on the Windows machine.
  In the commands, `P` is `~/.claude/projects/C--src-github-flatrick-claude-team--worktrees-fix-release-tag-untracked`.
  - The pane capture and the old version: `rg -n "exec: The term|20aa1d7" P/1cd3c376-97c7-436c-8b7b-5b4cc0c741c0.jsonl`. The record at 09:11:46Z holds the output of `psmux capture-pane -p -t %5`.
  - The Agent calls of both leaders: `rg -n '"name":"Agent"' P/1cd3c376-97c7-436c-8b7b-5b4cc0c741c0.jsonl P/85580af7-cbc2-4d83-9d40-f0f648b61009.jsonl`.
  - The first messages of the second session: `rg -n 'team-protocol loaded' P/85580af7-cbc2-4d83-9d40-f0f648b61009.jsonl` includes the messages from `windows-tests`, `windows-fix`, and `friction-scribe`.
  - The pane IDs and the three passed checks of each start in the second session. NOT RE-DERIVED (second-hand — the second leader recorded them in its spawn log, a temporary file; the scribe read the log and did not run the checks). The pane ID `%4` of the scribe is also in `~/.claude/teams/session-85580af7/config.json` while the team exists.
  - The installed builds: `Get-Command psmux -All` lists `~/.cargo/bin/psmux.exe` first and the scoop shim second. `Get-Item` on the first file gave the last write time 10:21:16 local (UTC+1). `ls -l ~/scoop/apps/psmux/3.4.0/` shows the date 2026-10-13 for the executables.
  - The shell options: `psmux show-options -g default-shell` and `psmux show-options -g default-command`. The team lead ran both at about 09:28Z, and the scribe ran both again later.
  - The live pane `%5`: NOT RE-DERIVED (conditions gone — the scribe has only the recorded capture).
- Cause: inferred, not verified.
  The pane command likely starts with the POSIX `exec`, and PowerShell has no `exec` command. The scribe found no record of the pane command.
  That the new psmux build removed the cause is also inferred. The build changed between the failed start and the first good start, but no test isolated it.
- Effect: The first leader could not use the teammate, and no Windows test ran in that session. The leader wrote a handoff, and a second session did the work.
- Status: open
- Not isolated: the psmux build and the leader session both differ between the failed start and the good starts.
- Open questions:
  - Which program writes the `exec` line: Claude Code or psmux?
  - Which psmux binary ran the server of each session?
  - Who built `~/.cargo/bin/psmux.exe`, and from which source?
- Collect next time, before any cleanup: the pane start command, `psmux -V`, `Get-Command psmux -All`, both shell options, and the pane capture.
