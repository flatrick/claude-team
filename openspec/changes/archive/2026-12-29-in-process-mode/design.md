# Design

## Context

The launcher builds one `claude` command line in `LaunchPlan.Build` (`src/ClaudeTeam/LaunchPlan.cs`). It passes `--teammate-mode tmux` as a constant.
The shipped skills `start-teammate` and `end-teammate` are single `SKILL.md` files (`src/ClaudeTeam/skills/`). Their verification checks assume a pane.
The installer, the updater, the hash list, and the repository-copy test handle exactly one file for each skill: the `SKILL.md` (`src/ClaudeTeam/TeamSkills.cs`, `src/ClaudeTeam/ShippedFiles.cs`).

Observations behind this design:

- Claude Code 2.1.347 accepts the teammate modes `tmux`, `iterm2`, `in-process`, and `auto`.
  Re-derive: `rg -a -o --no-config '.{0,50}"in-process".{0,50}' "$(readlink -f "$(command -v claude)")"`. The output includes `How to run teammates: "tmux", "iterm2", "in-process", or "auto"`.
  The `grep` command can fail in a shell where `grep` is an alias of `ugrep`, so the command uses `rg`.
- A probe on Linux with Claude Code 2.1.347 and tmux 3.8a started one in-process teammate in a leader that ran inside tmux, with `--teammate-mode in-process`.
  The teammate got no pane. Its member entry had `backendType: "in-process"` and `tmuxPaneId: "in-process"`. The entry of the leader had `backendType: "in-process"` and `tmuxPaneId: "leader"`. A pane teammate has `backendType: "tmux"` and a real pane id.
  The inbox file of the teammate did not exist until the first message, and it was `[]` after the teammate read the message.
  The teammate answered the shutdown request with a response of type `shutdown_approved`, and its member entry was gone within seconds. No process was left.
  NOT RE-DERIVED (second-hand — a probe agent of the team made these observations, not the author of this design). The probe steps are in task 1.1, which repeats them.
- The documentation of Claude Code at `https://code.claude.com/docs/en/agent-teams.md` says: the mode `auto` gives split panes inside tmux or iTerm2. An in-process teammate takes its model and effort from its agent definition. The `skills` frontmatter does not apply to teammates, and `mcpServers` applies only to pane teammates.
  NOT RE-DERIVED (second-hand — a documentation lookup agent read the page, not the author of this design).
- On Windows 11, two runs used Claude Code 2.1.358 and psmux 3.4.0 (build 5fb99668). The `.claude/settings.json` of the repository had `"teammateMode": "tmux"` in both runs.
  - With `-ip`, the teammate had `backendType: "in-process"` and got no pane.
    Its inbox file did not exist before the first message of the leader, and it was `[]` after the teammate read the message.
    `ListAgents` listed the teammate, and the wait step confirmed the shutdown.
  - Without `-ip`, the teammate had `backendType: "tmux"` and got one new pane.
  - NOT RE-DERIVED (second-hand — two test leaders of the team observed this, not the author of this design). The steps are in "Windows re-derivation" below.
- With psmux 3.4.0 build 20aa1d7 (the scoop package), a leader with `--teammate-mode tmux` started its teammate in-process, with no message.
  That the build is the cause is inferred. No test isolated the cause.
  To re-derive, do the run without `-ip` with the directory of that build first on `PATH`.
  NOT RE-DERIVED (second-hand — the team lead observed this, not the author of this design).

Windows re-derivation:

1. Use a Windows host with psmux, and a checkout of this change whose `.claude/settings.json` has `"teammateMode": "tmux"`.
2. Install the tool from the checkout: `dotnet run --file scripts/install-tool.cs -- install`. This step writes outside the repository and needs approval.
3. Use a terminal that is not in a psmux pane, because inside a pane the launcher switches your client.
4. Start the leader with `claude-team -ip`. In the second run, use `claude-team` without `-ip`. If the session name exists, add `--session <name>`.
5. In the leader, record the versions: `claude --version`, `psmux -V`, and `(Get-Command psmux -All).Source`.
6. Record the pane list: `psmux list-panes -a -F '#{session_name} #{pane_id} #{pane_title}'`.
7. Ask the leader to start one teammate with the `start-teammate` skill, which reads `backendType`.
8. Record the pane list again.
9. Read `~/.claude/teams/<team>/inboxes/<name>.json` before and after the first message of the leader to the teammate.
10. In the run without `-ip`, capture the pane of the teammate: `psmux capture-pane -p -t <pane id>`.
11. Ask the leader to end the teammate with the `end-teammate` skill.

## Decisions

### D1. The launcher always starts a multiplexer session

Panes stay the default. The option changes only the value of `--teammate-mode`.
Reason: the operator detaches from and attaches to the session in both modes, and the change must not remove or replace panes.
Alternative that the operator did not choose: start `claude` without a multiplexer in in-process mode. It would give a second launch path with its own checks.

### D2. Option `--in-process`, alias `-ip`

The option takes no value. `Options.Parse` sets one flag for both spellings. `LaunchInputs` gets a new field, and `Build` writes `in-process` or `tmux` after `--teammate-mode`.
Reason: when pane teammates break, the operator relaunches with one flag. The mode is explicit, so the skills can rely on it.
The mode `auto` does not help, because inside tmux it selects panes.
The name matches the long-option style of `src/ClaudeTeam/Options.cs`. `-ip` is the short form that the operator asked for.
At the base commit of this change, `src/ClaudeTeam/Options.cs` used neither name.
To re-derive, run `git show de43336:src/ClaudeTeam/Options.cs | rg -n '"-ip"|in-process'`. It finds nothing.

### D3. What in-process mode must keep

In-process mode must keep the presets, the skills, the rules, the findings ledger, and the model of each teammate. It need not keep crash isolation or one terminal for each teammate.
Reason: these are what the operator needs. The model of each teammate makes the cost tiers of the presets work.
The skills and the ledger work in the same way in both modes, because they do not depend on the pane. Only the verification steps depend on it.

### D4. One skill each, with resource files for the modes

`start-teammate` and `end-teammate` stay one skill each. The `SKILL.md` holds every check that both modes use. The mode-specific steps go in `_resources/pane.md` and `_resources/in-process.md`, and the `SKILL.md` links to them.
The skill selects the file by the `backendType` of the member entry of the teammate.
Reason: each check has one home (`AGENTS.md`, "Where instructions live"), so the two modes cannot drift apart, and the `SKILL.md` stays short.
Alternatives that the operator did not choose: two separate skills for each role, and two full copies of the checks in one file.

Which text goes where:

| Skill | In `SKILL.md` (both modes) | In `pane.md` | In `in-process.md` |
|---|---|---|---|
| `start-teammate` | variable check, Agent call shape, one start per message, protocol-load confirmation, mode selection | pane list, `tmuxPaneId` checks, active check with empty inbox, pane capture, `TaskStop` rules | `backendType` check, active check without an inbox file |
| `end-teammate` | request steps, wait step for the member name, mode selection | pane-absent check | note on the `shutdown_approved` answer |

### D5. The member entry of the teammate selects the mode

The skills read `backendType` of the entry of the new teammate, after the Agent call (`start-teammate`) or before the request (`end-teammate`).
Reason: the entry of the leader says `backendType: "in-process"` and `tmuxPaneId: "leader"` in both modes, so only the entry of the teammate shows its mode.
The value `tmux` selects the pane steps and `in-process` selects the in-process steps. A missing entry or another value fails the check.
The read command uses `python3 -I -c` with the `json` module, and a PowerShell form with `ConvertFrom-Json`. It compares the `name` field only, as the wait step does.

### D6. How the leader learns the mode before a start

The operator chose option B: the launcher does not tell the leader the mode. The skills read the entry of the new teammate (D5).
Reason: the mode matters only at verification, and D5 already gives it. The `--append-system-prompt` marker stays `claude-team-leader`, so the peer-leader rule and its detection are unchanged.
Consequence: a pane start in a session that the operator launched with `-ip` passes as a pane start. The skill does not detect that mismatch.
The operator did not choose options A and C. They would add a mode word to the marker, a requirement in `launcher/session/start`, and a mismatch check in the skills.

### D7. Update never deletes a resource file

The operator chose option A: `--update` writes only shipped files and prints nothing for a file that a later version removes or renames.
Reason: the new `SKILL.md` no longer links an old file, so the file is not used. A delete can remove a user edit, and a delete is hard to undo. The existing updater never deletes.
The operator did not choose option B. In option B, the updater prints a line for each orphan file.
An orphan file has its path and hash in `shipped-hashes.txt`, but it is not in the current shipped list.
The operator did not choose option C, where the updater deletes an unedited orphan file.

### D8. Combinations of `--in-process`

The operator chose option B:

- With `--session` and `--dry-run` the option is independent. The session name does not change, and the dry run prints `--teammate-mode in-process`.
- With `--install-peer-rule`, `--install-leader-agent`, or `--update`, parsing fails with `Use --in-process only when you start a session.` These runs start no session. The rule matches the rule for `--force`. With `--help` and `--version`, parsing succeeds and help or version wins.
- The launcher forwards each argument after `--` unchanged. This includes a forwarded `--teammate-mode`.
  The forwarded value comes after the value that the launcher sets. Claude Code uses the last `--teammate-mode` value, so the forwarded value wins.
  With `-ip -- --teammate-mode tmux`, the teammate is a pane teammate (`backendType: "tmux"`).
- The option overrides a `teammateMode` setting. A repository whose `.claude/settings.json` has `"teammateMode": "tmux"` starts an in-process teammate with `-ip`, and a pane teammate without it.
- Re-derivation of both results. Measured on Linux with Claude Code 2.1.347 and tmux 3.8a. Do not run the launcher, because inside tmux it switches your client.
  1. In a checkout whose `.claude/settings.json` has `"teammateMode": "tmux"`, print the command: `dotnet run --project src/ClaudeTeam -- --dry-run -ip -- --model sonnet`. Append `--teammate-mode tmux` to the forwarded arguments for the forwarded case, and remove `-ip` for the control case.
  2. Run the printed `claude` command in a separate tmux server: `env -u TMUX tmux -L ct-probe new-session -d -s p -c "$PWD" -e CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1 '<claude command>'`.
  3. Attach with `tmux -L ct-probe attach`, and ask the leader to start one teammate named `probe-mate` with the Agent tool.
  4. Read the mode: `python3 -I -c 'import json,sys; [print(m.get("backendType")) for m in json.load(open(sys.argv[1]))["members"] if m.get("name")==sys.argv[2]]' ~/.claude/teams/<team>/config.json probe-mate`.
  5. Expected output: `in-process` with `-ip`, `tmux` without `-ip`, and `tmux` with `-ip` and a forwarded `--teammate-mode tmux`.
  6. Exit the leader and run `tmux -L ct-probe kill-server`.
- The Windows whitespace check applies to forwarded arguments only. The launcher adds no argument with whitespace, so the option does not change the check.

### D9. Packaging of the resource files

Each resource file is an `EmbeddedResource` in `src/ClaudeTeam/ClaudeTeam.csproj` with the logical name `skills/<skill name>/_resources/<file>`.
`TeamSkills` gets a list of resource files for each skill. `Install` writes them after the `SKILL.md` of that skill.
`ShippedFiles.All` gets one entry for each resource file, so the updater, the hash test, and the repository-copy test cover them without new code paths.
`shipped-hashes.txt` gets a line for each resource file (`skills/<skill name>/_resources/<file> <sha256>`).
The repository copies in `.claude/skills/<skill name>/_resources/` are identical to the embedded sources.
Reason: a skill that links to a file that the installer does not write is broken for each user.
Also, `ShippedFiles.All` is the single list that the other parts read.
The missing-skill warning of the launcher covers each resource file too (D11).

### D10. Two skills repeat the backend read and the pane-list command on purpose

Both `start-teammate` and `end-teammate` contain these items:

- the `backendType` read command (bash and PowerShell)
- the note about the entry of the leader (both sentences)
- the pane-list command (tmux and psmux)

The pane-list command is in both `pane.md` files.
The operator chose to keep both copies.
Reason: `AGENTS.md` ("Where instructions live") ranks reliable delivery (rule 1) above one home (rule 2). Each skill must work when it is the only one loaded. For example, the leader can load only `end-teammate` after a context clear.
Mitigation: tests in `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`The_backend_type_read_is_identical_in_both_skills`, `The_leader_entry_sentence_is_identical_in_both_skills`, `The_pane_list_command_is_identical_in_both_pane_files`) fail when the copies differ.
Alternative that the operator did not choose: one home for each command, with a reference from the other skill.

### D11. The missing-skill warning covers the resource files

`TeamSkills.MissingWarning` names a skill when its `SKILL.md` or one of its resource files is in neither location.
Each file counts as present when it is in the repository or in the user profile. A skill whose files are split between the two locations gets no warning.
The call in `LaunchOutput.Preflight` stays the same. One warning names each affected skill once.
Reason: a `SKILL.md` that links to a missing resource file is broken.
Examples of the cause are a copy of only the `SKILL.md`, and an update of `claude-team`. The operator chose that the launch warns about this.
The operator did not choose a warning that ignores the resource files, with `--update` as the only repair.

The operator decided that the one warning names two commands. The text is the same in each case, and the code gets no new condition.
The warning is one line with this text:

```text
Warning: the team skills <names> are not in .claude/skills/ or ~/.claude/skills/. Install them with: claude-team --install-leader-agent <repo|global|both>. After an update of claude-team, run: claude-team --update <repo|global|both>
```

`<names>` is the list of the affected skills, separated by `, `. The tool prints `<repo|global|both>` as it is written.

Reason for the two commands:

- `--install-leader-agent` adds each missing file and keeps each existing file unless the user adds `--force`. So it repairs a missing file and keeps each edited file.
- After an upgrade from an earlier version, that command adds the resource files but keeps the old `SKILL.md`.
  The warning then stops, but the old `start-teammate` still requires a pane. So the leader reports a correct in-process start as failed.
  To re-derive the pane requirement, run `git show de43336:src/ClaudeTeam/skills/start-teammate/SKILL.md`.
- `--update` replaces the old `SKILL.md` too. An update overwrites the edits of the user in the shipped files, and `README.md` says this.

Alternatives that the operator did not choose:

- The tool selects the command by the state of the files. This needs more code, and the text needs two parts for mixed states.
- The warning stays as it is, and names only `--install-leader-agent`.

## Windows and non-Windows paths

- Launch: the option changes one argument on every platform. The Windows rules for `psmux` (no `-c`, whitespace check for forwarded arguments) apply in both modes.
- Skills: each command has a bash form and a PowerShell form, and each `tmux` command has a psmux form.
  The runs in "Context" confirmed each PowerShell form and each psmux form in the two skills, so these forms carry no `not tested on Windows` label.
  The PowerShell wait step returned `False` after 40 seconds for a member that exists.
  To re-derive, run the wait step of `end-teammate` with the name of a member that exists.
- In-process mode on Windows: the run with `-ip` in "Context" gave the same `backendType` and inbox behavior as the Linux probe.

## Writes outside the repository

- The change adds no code that writes outside the repository.
- The installer already writes to `~/.claude/` for the target `global` or `both`. The new resource files go to `~/.claude/skills/<skill name>/_resources/`.
- Task 4.1 runs `dotnet run --file scripts/install-tool.cs -- install` and needs approval (`.claude/rules/workspace-boundary.md`).

## Risks

- A leader can skip the read of the selected resource file. The `SKILL.md` names the file in the step that selects it, and the checks in the file are the only source of the mode-specific steps. A leader that skips the read has no check to run, so it cannot pass a start by accident.
- A pane start with a wrong `backendType` read fails the check and stops the start. This is the safe direction.
- A leader without `-ip` can get an in-process teammate, as "Context" records for one psmux build.
  The skills then select the in-process steps from `backendType`, so the start passes and the skills do not report the difference (D6).
- `--update repo` does not replace an old skill in the user profile. For a name in both places, Claude Code uses the skill in the user profile.
  The warning then stops, but the leader keeps the old steps. `--update global` or `--update both` replaces the old skill.
- The `shutdown_approved` answer of an in-process teammate differs from the string `shutdown_response` of a pane teammate. The wait step is the same in both modes, so the verdict does not depend on the answer.
