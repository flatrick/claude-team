## MODIFIED Requirements

### Requirement: psmux and PowerShell forms

The shipped `start-teammate` and `end-teammate` skills SHALL give a psmux form next to each `tmux` command, and a PowerShell form next to each command that needs bash or `printenv`.
A form that no run on Windows confirmed SHALL carry the words `not tested on Windows`. A confirmed form SHALL NOT carry them.
The scenarios name the confirmed forms.
The `tmux` commands are in the pane resource files. The commands that both modes use stay in the `SKILL.md`.

#### Scenario: Variable check

- **WHEN** the embedded `start-teammate` skill gives `printenv CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS`
- **THEN** the same step gives the PowerShell form without the words `not tested on Windows`

#### Scenario: Pane check

- **WHEN** an embedded pane resource gives `tmux list-panes -a -F '#{pane_id} #{pane_title}'`
- **THEN** the same step gives the psmux form without the words `not tested on Windows`

#### Scenario: Pane capture

- **WHEN** the embedded pane resource of `start-teammate` gives `tmux capture-pane -p -t <pane id>`
- **THEN** the same step gives the psmux form without the words `not tested on Windows`

#### Scenario: Wait loop

- **WHEN** the embedded `end-teammate` skill gives the bash wait loop
- **THEN** the same step gives a PowerShell form without the words `not tested on Windows`

#### Scenario: Backend type read

- **WHEN** a shipped skill gives a bash command that reads the `backendType` of a member entry
- **THEN** the same step gives a PowerShell form without the words `not tested on Windows`

#### Scenario: Form with no run on Windows

- **WHEN** a shipped skill gives a psmux form or a PowerShell form that no run on Windows confirmed
- **THEN** that form carries the words `not tested on Windows`

Source: `src/ClaudeTeam/skills/start-teammate/SKILL.md`, `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Start_skill_gives_psmux_and_powershell_forms`, `End_skill_gives_psmux_and_powershell_forms`). The pane resource files and the `backendType` read have no code yet. The planned places are `src/ClaudeTeam/skills/<skill name>/_resources/pane.md` and the two `SKILL.md` files, with updated tests in `ShippedContentTests.cs`. The removal of the words from the confirmed forms is not yet implemented.

### Requirement: No repository conventions in shipped text

The shipped team files SHALL NOT contain `session-coordination`, `.scratch`, `.worktrees`, `dotnet`, `decisions.md`, `NOT RE-DERIVED`, `friction-scribe`, `preset`, `test-runner`, `implementer-`, `requirements-`, or `troubleshooter-`.
This rule also applies to the resource files of the team skills.

#### Scenario: Shipped skill text

- **WHEN** the embedded `start-teammate` skill is read
- **THEN** it contains none of the listed strings

#### Scenario: Shipped resource text

- **WHEN** an embedded resource file of `start-teammate` is read
- **THEN** it contains none of the listed strings

Source: `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Shipped_text_has_no_repository_conventions`, one case for the agent and for each skill). The case for each resource file has no code yet. The planned place is the same test class.

### Requirement: Shutdown check reads member names only

The wait step of the shipped `end-teammate` skill SHALL read the `members` list of the team config. It SHALL compare the teammate name only with the `name` field of each entry in that list.
It SHALL NOT search the whole config text, and SHALL NOT use `jq`.
The bash form SHALL run `python3 -I -c` with the standard `json` module inside a `timeout 40` wait loop. The PowerShell form SHALL use `ConvertFrom-Json`.

#### Scenario: Name in the prompt of a different member

- **WHEN** the teammate has no member entry, and the `prompt` field of a different member contains its name
- **THEN** the shipped bash check reports that the name is gone

#### Scenario: Name of a member entry

- **WHEN** a member entry has the teammate name until the time limit ends
- **THEN** the shipped bash check ends with the exit code of the `timeout` command, which is 124

#### Scenario: Shipped wait step

- **WHEN** the embedded `end-teammate` skill is read
- **THEN** its wait step has a `python3 -I -c` form and a `ConvertFrom-Json` form without the words `not tested on Windows`
- **AND** the skill contains no `grep` command and no `jq` command

Source: `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`End_skill_wait_step_reads_member_names_only`). The removal of the words from the PowerShell form is not yet implemented.

## ADDED Requirements

### Requirement: Skills select steps by backend type

The shipped `start-teammate` and `end-teammate` skills SHALL tell the leader to select the mode-specific steps by `backendType`.
This field is in the member entry of the teammate in `~/.claude/teams/<team>/config.json`.
The value `tmux` selects the pane steps. The value `in-process` selects the in-process steps.
The skills SHALL give a bash command and a PowerShell command that read this field.

#### Scenario: Pane teammate

- **WHEN** the member entry of a started teammate has `backendType: "tmux"`
- **THEN** the shipped `start-teammate` skill tells the leader to run the checks of the pane resource file

#### Scenario: In-process teammate

- **WHEN** the member entry of a started teammate has `backendType: "in-process"`
- **THEN** the shipped `start-teammate` skill tells the leader to run the checks of the in-process resource file
- **AND** the leader does not report the start as failed because the member has no pane

#### Scenario: Entry of the leader

- **WHEN** the leader reads the config
- **THEN** the shipped skill tells the leader that its own entry does not show the mode of a teammate

#### Scenario: No entry

- **WHEN** the config has no member entry with the name of the new teammate
- **THEN** the shipped `start-teammate` skill tells the leader that the launch failed, and to tell the operator

#### Scenario: Entry found by name

- **WHEN** the shipped skill tells the leader to read the entry
- **THEN** it says to find the entry by its `name` field in the `members` list
- **AND** it says that the entry of the leader does not show the mode of a teammate
- **AND** it says that the entry of the leader has `backendType: "in-process"` and `tmuxPaneId: "leader"` in both modes

#### Scenario: Unknown value

- **WHEN** the entry has a `backendType` other than `tmux` and `in-process`
- **THEN** the shipped skill tells the leader that the check failed, and to follow the failure handling of the skill

Source: not yet implemented. The planned places are `src/ClaudeTeam/skills/start-teammate/SKILL.md` and `src/ClaudeTeam/skills/end-teammate/SKILL.md`. The planned tests are in `tests/ClaudeTeam.Tests/ShippedContentTests.cs`.

### Requirement: Resource files of the team skills

The shipped `start-teammate` and `end-teammate` skills SHALL each have the resource files `_resources/pane.md` and `_resources/in-process.md` next to the `SKILL.md`.
The `SKILL.md` SHALL link to each file by its relative path and SHALL tell the leader to read the file that the `backendType` selects.
The `SKILL.md` SHALL hold each check that both modes use. A resource file SHALL hold only the steps of one mode.

#### Scenario: Links in the skill

- **WHEN** the embedded `end-teammate` skill is read
- **THEN** it links to `_resources/pane.md` and to `_resources/in-process.md`

#### Scenario: Shared checks

- **WHEN** the embedded `start-teammate` skill is read
- **THEN** it holds the variable check, the Agent call shape, the rule to start one agent at a time, and the confirmation of the protocol load
- **AND** neither resource file of `start-teammate` repeats one of them

#### Scenario: Shared wait step

- **WHEN** the embedded `end-teammate` skill is read
- **THEN** it holds the shutdown request and the wait step for the member name
- **AND** neither resource file of `end-teammate` repeats them

#### Scenario: No local extension line

- **WHEN** an embedded resource file is read
- **THEN** it does not start with a local extension line, because it is not a skill

Source: not yet implemented. The planned places are `src/ClaudeTeam/skills/start-teammate/_resources/` and `src/ClaudeTeam/skills/end-teammate/_resources/`. The planned tests are in `tests/ClaudeTeam.Tests/ShippedContentTests.cs`.

### Requirement: Pane steps in resource files

The pane resource file of `start-teammate` SHALL hold the checks of a pane teammate.
These checks are the pane list, the `tmuxPaneId` of the member entry, and the active check with an empty inbox file.
It SHALL also hold the pane capture as evidence and the rules for `TaskStop`.
The pane resource file of `end-teammate` SHALL hold the check that the pane is absent from the pane list.
The pane steps SHALL NOT depend on the in-process steps.

#### Scenario: Pane start checks

- **WHEN** the embedded pane resource file of `start-teammate` is read
- **THEN** it gives the `tmux list-panes` command, the `tmuxPaneId` checks, and the active check with the empty inbox file

#### Scenario: Pane shutdown check

- **WHEN** the embedded pane resource file of `end-teammate` is read
- **THEN** it gives the check that the pane is absent from the pane list

Source: not yet implemented. The planned places are `src/ClaudeTeam/skills/start-teammate/_resources/pane.md` and `src/ClaudeTeam/skills/end-teammate/_resources/pane.md`. The planned tests are in `tests/ClaudeTeam.Tests/ShippedContentTests.cs`.

### Requirement: In-process steps in resource files

The in-process resource file of `start-teammate` SHALL require two checks: the `backendType` is `in-process`, and the teammate is active.
Active means that it sent a first message or progress report, or that `ListAgents` lists it.
The file SHALL NOT require an inbox file, a pane list, a `tmuxPaneId` check, or a pane capture.
The in-process resource file of `end-teammate` SHALL give no pane check.

#### Scenario: No inbox file yet

- **WHEN** an in-process teammate is active and has no inbox file
- **THEN** the shipped in-process steps pass the active check

#### Scenario: In-process start text

- **WHEN** the embedded in-process resource file of `start-teammate` is read
- **THEN** it contains no `list-panes` command and no `capture-pane` command

#### Scenario: In-process shutdown

- **WHEN** the embedded in-process resource file of `end-teammate` is read
- **THEN** it tells the leader to judge the shutdown only by the wait step for the member name

#### Scenario: Failed in-process check

- **WHEN** a check of the in-process start fails
- **THEN** the shipped text tells the leader to stop and to start no other agent
- **AND** it tells the leader to copy the config entry as evidence, to tell the operator, and to wait for the decision of the operator

#### Scenario: Shutdown answer

- **WHEN** the embedded in-process resource file of `end-teammate` is read
- **THEN** it says that the teammate can answer with a response of type `shutdown_approved`
- **AND** it says that this answer does not replace the wait step

Source: not yet implemented. The planned places are `src/ClaudeTeam/skills/start-teammate/_resources/in-process.md` and `src/ClaudeTeam/skills/end-teammate/_resources/in-process.md`. The planned tests are in `tests/ClaudeTeam.Tests/ShippedContentTests.cs`.

### Requirement: Pane-only guidance stays in the pane steps

The shipped `start-teammate` skill SHALL give the rule that a stop can close the pane of another agent only in the pane resource file. It SHALL NOT give it in the `SKILL.md` or in the in-process resource file.

#### Scenario: Stop rule only for panes

- **WHEN** the embedded `start-teammate` skill and its two resource files are read
- **THEN** the text about a stop that closes another pane is in the pane resource file only

Source: not yet implemented. The planned place is `src/ClaudeTeam/skills/start-teammate/_resources/pane.md`. The planned test is in `tests/ClaudeTeam.Tests/ShippedContentTests.cs`.
