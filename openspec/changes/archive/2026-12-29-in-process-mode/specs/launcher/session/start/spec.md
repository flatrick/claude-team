## MODIFIED Requirements

### Requirement: Claude command line

The tool SHALL start `claude` with `--teammate-mode <mode> --name <session> --append-system-prompt claude-team-leader`, followed by the forwarded arguments.
`<mode>` is `tmux` by default, and `in-process` when `--in-process` or `-ip` is given.
The tool SHALL insert `--agent team-leader` directly after `claude` only when a team-leader agent is installed.

#### Scenario: Agent installed

- **WHEN** a team-leader agent is installed and the session is `demo`
- **THEN** the command is `claude --agent team-leader --teammate-mode tmux --name demo --append-system-prompt claude-team-leader`

#### Scenario: Agent missing

- **WHEN** no team-leader agent is installed
- **THEN** the command omits only `--agent team-leader`

#### Scenario: Forwarded arguments

- **WHEN** the tool runs with `-- --model opus`
- **THEN** `--model opus` follows the system-prompt marker at the end of the command

#### Scenario: In-process mode

- **WHEN** the tool runs with `--in-process`, a team-leader agent is installed, and the session is `demo`
- **THEN** the command is `claude --agent team-leader --teammate-mode in-process --name demo --append-system-prompt claude-team-leader`

Source: `src/ClaudeTeam/LaunchPlan.cs` (`Build`), `src/ClaudeTeam/PeerRule.cs` (`Marker`), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`Without_the_agent_file_drops_only_the_agent_flag`, `Forwarded_arguments_go_last`). The `in-process` value has no code yet. The planned place is `Build` in `src/ClaudeTeam/LaunchPlan.cs`, with a new field in `LaunchInputs`.

### Requirement: Missing-skill warning

If a team skill file is in neither `.claude/skills/<skill name>/` under the project root nor `~/.claude/skills/<skill name>/`, the tool SHALL write one warning to standard error.
The team skills are `team-protocol`, `start-teammate`, and `end-teammate`. Each has a `SKILL.md`. `start-teammate` and `end-teammate` also have `_resources/` files.
The warning SHALL name each such skill once, and the commands of the requirement "Advice in the missing-skill warning".
The launch SHALL then continue.

#### Scenario: One skill missing

- **WHEN** `end-teammate` is in neither location and the other team skills are installed
- **THEN** standard error shows one warning that names `end-teammate`, `--install-leader-agent`, and `--update`
- **AND** the launch continues

#### Scenario: Resource file missing

- **WHEN** `start-teammate/SKILL.md` is installed, `start-teammate/_resources/pane.md` is in neither location, and the other files are installed
- **THEN** standard error shows one warning that names `start-teammate`, `--install-leader-agent`, and `--update`
- **AND** the warning names no other skill
- **AND** the launch continues

#### Scenario: Files in different locations

- **WHEN** each `SKILL.md` is only in the repository and each resource file is only in the user profile
- **THEN** no missing-skill warning is written

#### Scenario: All skills installed

- **WHEN** each file of each team skill is in at least one location
- **THEN** no missing-skill warning is written

Source: `src/ClaudeTeam/TeamSkills.cs` (`MissingWarning`), `src/ClaudeTeam/LaunchOutput.cs` (`Preflight`), `tests/ClaudeTeam.Tests/TeamSkillsTests.cs` (`Warns_once_and_names_every_missing_skill_in_install_order`, `Names_only_the_missing_skill`, `Warns_and_names_the_skill_when_only_a_resource_file_is_missing`, `No_warning_when_a_resource_file_is_in_the_other_location_than_its_skill_file`, `No_warning_when_each_skill_is_in_at_least_one_location`, `No_warning_when_two_copies_differ`).

## ADDED Requirements

### Requirement: Advice in the missing-skill warning

The missing-skill warning SHALL name `claude-team --install-leader-agent <repo|global|both>`.
It SHALL also name `claude-team --update <repo|global|both>` for use after an update of `claude-team`.
The warning text SHALL be the same in each case, except for the names of the skills.

#### Scenario: Both commands

- **WHEN** a team skill file is in neither location
- **THEN** the warning names `--install-leader-agent` and `--update`

#### Scenario: Same advice in each case

- **WHEN** only a resource file of a skill is missing, or each file of the skill is missing
- **THEN** the tool writes the same warning text in both cases

Source: not yet implemented. The planned place is `MissingWarning` in `src/ClaudeTeam/TeamSkills.cs`. The planned tests are in `tests/ClaudeTeam.Tests/TeamSkillsTests.cs`.

### Requirement: In-process mode keeps the multiplexer session

In both teammate modes, the tool SHALL start the leader in a multiplexer session.
The only part of the launch commands that depends on the mode SHALL be the value after `--teammate-mode`.
The backend, the session creation, the existing-session check, the tmux version check, and the Windows argument whitespace check SHALL be the same in both modes.

#### Scenario: Linux outside a pane

- **WHEN** the tool runs on Linux outside a multiplexer pane in `/src/repo` with session `repo` and `--in-process`
- **THEN** it runs one command: `tmux new-session -s repo -c /src/repo -e CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1` followed by the claude command with `--teammate-mode in-process`

#### Scenario: Windows

- **WHEN** the tool runs on Windows with `-ip`
- **THEN** the command runs `psmux new-session` without `-c`
- **AND** the claude command has `--teammate-mode in-process`

#### Scenario: Dry run

- **WHEN** the tool runs with `--dry-run --in-process`
- **THEN** the printed claude command has `--teammate-mode in-process`
- **AND** the dry run starts nothing and does not check the backend

#### Scenario: Forwarded arguments with whitespace on Windows

- **WHEN** the tool runs on Windows with `--in-process -- --append-system-prompt "a b"`
- **THEN** standard error names the argument `a b`
- **AND** no command runs and the exit code is 2
- **AND** a Windows launch without whitespace in the forwarded arguments passes the check with `--in-process`

Source: not yet implemented. The planned place is `Build` in `src/ClaudeTeam/LaunchPlan.cs`. The planned tests are in `tests/ClaudeTeam.Tests/LaunchPlanTests.cs`.

### Requirement: Project root of the missing-skill warning

The missing-skill warning SHALL use the project root of the requirement "Team-leader agent detection".

#### Scenario: Project root in a subfolder

- **WHEN** the tool runs in a subfolder of a git repository and a team skill file is missing under the git top-level folder
- **THEN** the missing-skill warning names that skill
- **AND** a file under the subfolder does not count as present

Source: `src/ClaudeTeam/Program.cs` (`projectRoot`, `LaunchOutput.Preflight`), `tests/ClaudeTeam.Tests/ProgramProcessTests.cs` (`Missing_skill_warning_looks_under_the_git_top_level_folder_from_a_subfolder`).
