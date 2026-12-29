# launcher/starter-files/content Specification

## Purpose
This spec defines the content of the team files that `claude-team` ships: the team-leader agent and the team skills `team-protocol`, `start-teammate`, and `end-teammate`.
It covers the local extension point, the load confirmations, the neutral text, and the multiplexer commands in the skills.
It also covers the message state guidance in `team-protocol` and the member name check at shutdown in `end-teammate`.
It also covers the resource files of `start-teammate` and `end-teammate`, with the steps of each teammate mode.

## Requirements

### Requirement: Local extension line

The first line in the body of each shipped team file, after the front matter, SHALL be: "Invoke the skill `<own name>-local`. If the tool says `Unknown skill`, continue."
`<own name>` is `team-leader`, `team-protocol`, `start-teammate`, or `end-teammate`.
A skill call works before the skill listing of a teammate arrives, and a missing skill gives `Unknown skill`. So the line needs no test for existence.

#### Scenario: Shipped skill body

- **WHEN** the embedded `start-teammate` skill is read
- **THEN** the first line after its front matter is "Invoke the skill `start-teammate-local`. If the tool says `Unknown skill`, continue."

#### Scenario: Shipped agent body

- **WHEN** the embedded team-leader agent is read
- **THEN** the first line after its front matter names `team-leader-local`

Source: `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`First_body_line_invokes_the_local_skill`, one case for the agent and for each skill), `src/ClaudeTeam/team-leader.md`, `src/ClaudeTeam/skills/*/SKILL.md`.

### Requirement: Local skills stay in the repository

The shipped files SHALL describe a `<name>-local` skill as a file that a repository creates in its own `.claude/skills/`, only for the shipped files that it extends.
The shipped files SHALL NOT tell the user to put a `-local` skill in the user profile.
A skill in the user profile hides a repository skill of the same name, so a user profile `-local` skill would replace the extension of each repository.

#### Scenario: Where a local skill lives

- **WHEN** the embedded `team-protocol` skill is read
- **THEN** it says that a `-local` skill belongs in the `.claude/skills/` folder of the repository

Source: `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Protocol_gives_both_load_lines_and_the_local_skill_location`, `Protocol_forbids_a_local_skill_in_the_user_profile_and_says_why`, `Shipped_text_never_tells_the_user_to_put_a_local_skill_in_the_user_profile`), `src/ClaudeTeam/skills/team-protocol/SKILL.md`.

### Requirement: Teammate load confirmation

The shipped `team-protocol` skill SHALL tell a teammate to start its first message to the team lead with the line `team-protocol loaded`.
If the teammate loaded `team-protocol-local`, the line SHALL be `team-protocol loaded +local`.
Source: `src/ClaudeTeam/skills/team-protocol/SKILL.md` (section "Confirm that you loaded this skill"), `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Protocol_gives_both_load_lines_and_the_local_skill_location`).

#### Scenario: Teammate with a local skill

- **WHEN** a repository has `team-protocol-local` and a teammate loads both skills
- **THEN** the shipped text tells the teammate to start its first message with `team-protocol loaded +local`

### Requirement: Leader check of the local load

The shipped `start-teammate` skill SHALL tell the leader to require `team-protocol loaded +local` in the first message of a teammate when the leader itself loaded `team-protocol-local`.
If the line is missing, the leader SHALL send one reminder, and then tell the operator. A missing line SHALL NOT count as a failed start.

#### Scenario: Missing local confirmation

- **WHEN** the leader loaded `team-protocol-local` and the first message of a teammate contains `team-protocol loaded` without `+local`
- **THEN** the shipped text tells the leader to send one reminder and, if the next message also lacks `+local`, to tell the operator

Source: `src/ClaudeTeam/skills/start-teammate/SKILL.md` (section "Confirm the protocol load"), `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Start_skill_checks_the_local_load_of_a_teammate`). The reminder and the report to the operator are in `Start_skill_sends_one_reminder_and_then_tells_the_operator_when_the_local_line_is_missing`.

### Requirement: Leader load confirmation

The shipped team-leader agent SHALL tell the leader to start its first message to the operator with `team-leader loaded`, or with `team-leader loaded +local` when it loaded `team-leader-local`.
The operator checks this line, because no other party reads the load of the leader.
Source: `src/ClaudeTeam/team-leader.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Agent_confirms_its_own_load_to_the_operator`).

#### Scenario: Leader with a local skill

- **WHEN** a repository has `team-leader-local` and the leader loads it
- **THEN** the shipped text tells the leader to start its first message to the operator with `team-leader loaded +local`

### Requirement: Leader uses the team skills

The shipped team-leader agent SHALL tell the leader to invoke `team-protocol` at startup, `start-teammate` just before each Agent call that starts a teammate, and `end-teammate` just before each shutdown request.
The agent SHALL NOT repeat the procedures of the skills.
Source: `src/ClaudeTeam/team-leader.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Agent_uses_the_start_and_end_skills_and_repeats_no_procedure`, `Agent_body_invokes_team_protocol_after_the_local_line`).

#### Scenario: Start procedure

- **WHEN** the embedded team-leader agent is read
- **THEN** it names `start-teammate` and `end-teammate`
- **AND** it contains no `tmux list-panes` command

### Requirement: Team-leader agent front matter

The embedded team-leader agent SHALL start with front matter whose first field is `name: team-leader`.
The front matter SHALL set `description`, `effort: low`, `memory: local`, and an `initialPrompt` that names `team-protocol`, and SHALL NOT set `model:`.
Source: `src/ClaudeTeam/team-leader.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Agent_front_matter_has_the_required_fields`).

#### Scenario: Agent front matter

- **WHEN** the embedded agent text is read
- **THEN** it starts with `---` followed by `name: team-leader`
- **AND** its front matter contains `effort: low` and an `initialPrompt` line that names `team-protocol`
- **AND** its front matter contains the line `memory: local`
- **AND** it contains no `model:` line

### Requirement: No repository conventions in shipped text

The shipped team files SHALL NOT contain `session-coordination`, `.scratch`, `.worktrees`, `dotnet`, `decisions.md`, `NOT RE-DERIVED`, `friction-scribe`, `preset`, `test-runner`, `implementer-`, `requirements-`, or `troubleshooter-`.
This rule also applies to the resource files of the team skills.

#### Scenario: Shipped skill text

- **WHEN** the embedded `start-teammate` skill is read
- **THEN** it contains none of the listed strings

#### Scenario: Shipped resource text

- **WHEN** an embedded resource file of `start-teammate` is read
- **THEN** it contains none of the listed strings

Source: `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Shipped_text_has_no_repository_conventions`, one case for the agent and for each skill; `Resource_text_has_no_repository_conventions_and_no_local_extension_line`, one case for each resource file).

### Requirement: Assignment is the source for reports and subagents

The shipped `team-protocol` skill SHALL tell a worker to take the report path, the subagent model, and the maximum subagent count from its assignment.
If the assignment names no count, the worker SHALL create no subagent. If it names no model, a subagent SHALL use the default model of the session. The assignment list SHALL keep the base commit.

#### Scenario: No subagent count

- **WHEN** the embedded `team-protocol` skill is read
- **THEN** it says that a worker whose assignment names no subagent count creates no subagent
- **AND** it names no model as a default

Source: `src/ClaudeTeam/skills/team-protocol/SKILL.md` (sections "The assignment", "Subagents", "Report"), `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Protocol_takes_report_path_model_and_count_from_the_assignment`).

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

Source: `src/ClaudeTeam/skills/start-teammate/SKILL.md`, `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `src/ClaudeTeam/skills/start-teammate/_resources/pane.md`, `src/ClaudeTeam/skills/end-teammate/_resources/pane.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Start_skill_gives_psmux_and_powershell_forms`, `End_skill_gives_psmux_and_powershell_forms`, `Skill_gives_a_bash_and_a_powershell_read_of_the_backend_type`, `The_pane_list_command_is_identical_in_both_pane_files`).

### Requirement: Checks decide a start or a shutdown

The shipped `start-teammate` and `end-teammate` skills SHALL say that psmux can behave differently from tmux and give no error.
They SHALL tell the leader to judge a start or a shutdown only by the verification checks, never by the exit code of a multiplexer command.

#### Scenario: Silent psmux difference

- **WHEN** the embedded `end-teammate` skill is read
- **THEN** it says that psmux can differ from tmux without an error
- **AND** it tells the leader to judge the shutdown by the checks

Source: `src/ClaudeTeam/skills/start-teammate/SKILL.md`, `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`AssertChecksDecide`, called by `Start_skill_gives_psmux_and_powershell_forms` and `End_skill_gives_psmux_and_powershell_forms`).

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

Source: `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`End_skill_wait_step_reads_member_names_only`).

### Requirement: Shutdown check does not confirm on a read error

Each form of the wait step SHALL report that the name is gone only after it reads a `members` list without the name. This rule applies to the bash form and the PowerShell form of the shipped `end-teammate` skill.
If a form cannot read or parse the config, it SHALL continue to wait until the time limit.
The skill SHALL tell the leader which result confirms that the name is gone, and that any other result does not confirm it.

#### Scenario: Config cannot be read

- **WHEN** the config file is missing, empty, or not complete JSON until the time limit ends
- **THEN** the shipped bash check does not end with exit code 0

#### Scenario: Result of the wait step

- **WHEN** the embedded `end-teammate` skill is read
- **THEN** it says that exit code 0 of the bash form, or the output `True` of the PowerShell form, confirms that the name is gone

Source: `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`End_skill_wait_step_does_not_confirm_on_a_read_error`).

### Requirement: A successful send is not a read

The shipped `team-protocol` skill SHALL say that a successful `SendMessage` result means that the message reached the inbox of the recipient. It SHALL say that this result does not mean that the recipient read the message.
It SHALL give the path of the inbox file of a member. It SHALL say that a message that is still in that file is not yet read.

#### Scenario: Message in the inbox file

- **WHEN** the embedded `team-protocol` skill is read
- **THEN** it says that a successful send does not show that the recipient read the message
- **AND** it says that a message that is still in the inbox file is not yet read

Source: `src/ClaudeTeam/skills/team-protocol/SKILL.md` (section "Message state"), `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Protocol_says_that_a_successful_send_is_not_a_read`).

### Requirement: Late idle notice checked against the inbox

The shipped `team-protocol` skill SHALL tell the reader what to do with a late idle notice. A late idle notice arrives after the reader sent a newer message to that teammate.
The reader SHALL read the inbox file of the teammate.
If the file is empty or holds only `[]`, the skill SHALL say that the teammate has the message. It SHALL tell the reader to wait for the reply, and not to treat the notice as a refusal.

#### Scenario: Late idle notice

- **WHEN** the embedded `team-protocol` skill is read
- **THEN** it tells the reader to read the inbox file of the teammate when an idle notice arrives after a newer message
- **AND** it says that, with a file that is empty or holds only `[]`, the teammate has the message
- **AND** it says that the reader then waits for the reply and does not treat the notice as a refusal

Source: `src/ClaudeTeam/skills/team-protocol/SKILL.md` (section "Message state"), `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Protocol_checks_a_late_idle_notice_against_the_inbox`).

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

Source: `src/ClaudeTeam/skills/start-teammate/SKILL.md`, `src/ClaudeTeam/skills/end-teammate/SKILL.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Skill_selects_the_steps_by_backend_type_and_links_both_resource_files`, `Skill_gives_a_bash_and_a_powershell_read_of_the_backend_type`, `The_backend_type_read_is_identical_in_both_skills`, `The_leader_entry_sentence_is_identical_in_both_skills`, `Start_skill_fails_the_launch_when_no_entry_or_an_unknown_value_is_found`, `Start_skill_maps_each_backend_type_to_its_steps`, `End_skill_maps_each_backend_type_to_its_steps`, `End_skill_step_references_name_the_right_steps`).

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

Source: `src/ClaudeTeam/skills/start-teammate/_resources/pane.md`, `src/ClaudeTeam/skills/end-teammate/_resources/pane.md`, `src/ClaudeTeam/skills/start-teammate/_resources/in-process.md`, `src/ClaudeTeam/skills/end-teammate/_resources/in-process.md`, `src/ClaudeTeam/TeamSkills.cs` (`ResourceFiles`), `tests/ClaudeTeam.Tests/TeamSkillsTests.cs` (`Each_team_skill_lists_its_resource_files_in_install_order`), `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Skill_selects_the_steps_by_backend_type_and_links_both_resource_files`, `Start_skill_holds_the_shared_checks_and_the_resources_do_not_repeat_them`, `End_skill_holds_the_request_and_the_wait_step_and_the_resources_do_not_repeat_them`, `Resource_text_has_no_repository_conventions_and_no_local_extension_line`).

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

Source: `src/ClaudeTeam/skills/start-teammate/_resources/pane.md`, `src/ClaudeTeam/skills/end-teammate/_resources/pane.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Start_pane_steps_hold_the_pane_checks_the_capture_and_the_stop_rule`, `End_pane_steps_check_that_the_pane_is_absent`).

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

Source: `src/ClaudeTeam/skills/start-teammate/_resources/in-process.md`, `src/ClaudeTeam/skills/end-teammate/_resources/in-process.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`Start_in_process_steps_need_two_checks_and_no_pane_or_inbox_file`, `Start_in_process_steps_stop_and_report_on_a_failed_check`, `End_in_process_steps_judge_the_shutdown_by_the_wait_step_only`).

### Requirement: Pane-only guidance stays in the pane steps

The shipped `start-teammate` skill SHALL give the rule that a stop can close the pane of another agent only in the pane resource file. It SHALL NOT give it in the `SKILL.md` or in the in-process resource file.

#### Scenario: Stop rule only for panes

- **WHEN** the embedded `start-teammate` skill and its two resource files are read
- **THEN** the text about a stop that closes another pane is in the pane resource file only

Source: `src/ClaudeTeam/skills/start-teammate/_resources/pane.md`, `tests/ClaudeTeam.Tests/ShippedContentTests.cs` (`The_stop_rule_about_another_pane_is_in_the_start_pane_steps_only`).
