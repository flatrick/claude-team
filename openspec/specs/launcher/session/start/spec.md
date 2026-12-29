# launcher/session/start Specification

## Purpose

This spec defines how `claude-team` starts a Claude team leader in a terminal multiplexer session.
It covers these topics: the backend for each platform, the `claude` command line, the agent-teams variable, the startup warnings, the dry run, and an existing session or a missing backend.

## Requirements

### Requirement: Multiplexer backend per platform

The tool SHALL use `psmux` as the multiplexer backend on Windows and `tmux` on every other platform.
Source: `src/ClaudeTeam/LaunchPlan.cs` (`BackendFor`), `src/ClaudeTeam/Program.cs` (lines 11-12), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs`.

#### Scenario: Windows

- **WHEN** the tool runs on Windows
- **THEN** every launch command runs `psmux`

#### Scenario: Linux

- **WHEN** the tool runs on Linux
- **THEN** every launch command runs `tmux`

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

Source: `src/ClaudeTeam/LaunchPlan.cs` (`Build`), `src/ClaudeTeam/PeerRule.cs` (`Marker`), `src/ClaudeTeam/Program.cs` (`options.InProcess`), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`Without_the_agent_file_drops_only_the_agent_flag`, `Forwarded_arguments_go_last`, `In_process_writes_the_in_process_mode_after_teammate_mode`), `tests/ClaudeTeam.Tests/ProgramProcessTests.cs` (`Dry_run_passes_the_teammate_mode_of_the_option`).

### Requirement: Team-leader agent detection

The tool SHALL treat the team-leader agent as installed when `team-leader.md` exists in `.claude/agents/` under the project root or in `~/.claude/agents/`.
The project root SHALL be the git top-level folder, or the current folder outside git.
Source: `src/ClaudeTeam/Program.cs` (`projectRoot` and `LaunchOutput.Preflight`), `src/ClaudeTeam/LeaderAgent.cs` (`IsInstalled`), `tests/ClaudeTeam.Tests/LeaderAgentTests.cs`.

#### Scenario: Agent only in the user profile

- **WHEN** `~/.claude/agents/team-leader.md` exists and the repository has no agent file
- **THEN** the agent counts as installed

### Requirement: Missing-agent warning

When the team-leader agent is not installed, the tool SHALL write a warning to standard error that names `claude-team --install-leader-agent <repo|global|both>`, and SHALL continue the launch.
Source: `src/ClaudeTeam/LaunchOutput.cs` (`Preflight`).

#### Scenario: Agent nowhere

- **WHEN** neither agent file exists
- **THEN** standard error shows a warning that names `--install-leader-agent`
- **AND** the launch continues without `--agent team-leader`

### Requirement: Peer-rule warning

If `claude-team-peer-leaders.md` exists neither in `.claude/rules/` under the git top-level folder nor in `~/.claude/rules/`, the tool SHALL write a warning to standard error that names `claude-team --install-peer-rule <repo|global|both>`.
The tool SHALL then continue the launch.
Outside git, only `~/.claude/rules/` SHALL count.
Source: `src/ClaudeTeam/LaunchOutput.cs` (`Preflight`), `src/ClaudeTeam/PeerRule.cs` (`IsInstalled`), `tests/ClaudeTeam.Tests/PeerRuleTests.cs`.

#### Scenario: Rule missing

- **WHEN** neither rule file exists
- **THEN** standard error shows a warning that names `--install-peer-rule`
- **AND** the launch continues

### Requirement: Session creation command

The tool SHALL create the session with `<backend> new-session [-d] -s <session> [-c <current folder>] -e CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1 <claude command>`.
The tool SHALL add `-d` only inside a pane and `-c` only on a platform other than Windows, as the next requirements state.
Source: `src/ClaudeTeam/LaunchPlan.cs` (`Build`), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`Outside_a_pane_on_linux_starts_an_attached_tmux_session_with_the_variable`).

#### Scenario: Linux outside a pane

- **WHEN** the tool runs on Linux outside a multiplexer pane in `/src/repo` with session `repo`
- **THEN** it runs one command: `tmux new-session -s repo -c /src/repo -e CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1` followed by the claude command

### Requirement: Session working directory

On a platform other than Windows, the tool SHALL add `-c <current folder>` after `-s <session>`.
On Windows, the tool SHALL omit `-c`, so the session inherits the working directory of the client.
Source: `src/ClaudeTeam/LaunchPlan.cs` (`Build`), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`On_windows_uses_psmux_and_omits_the_working_directory`).

#### Scenario: Windows

- **WHEN** the tool runs on Windows
- **THEN** the `psmux new-session` arguments contain no `-c`

### Requirement: Launch from inside a pane

The tool SHALL treat the launch as inside a pane when the `TMUX` environment variable is set and not blank.
Inside a pane, the tool SHALL add `-d` to `new-session` and SHALL then run `<backend> switch-client -t =<session>`.
Source: `src/ClaudeTeam/Program.cs` (`insidePane`), `src/ClaudeTeam/LaunchPlan.cs` (`Build`), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`Inside_a_pane_creates_a_detached_session_and_switches_to_it`).

#### Scenario: Inside tmux

- **WHEN** `TMUX` is set and the session is `repo`
- **THEN** the tool runs `tmux new-session -d -s repo ...`
- **AND** then runs `tmux switch-client -t =repo`

### Requirement: Agent-teams variable

The tool SHALL set `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1` in the environment of each launch command, `new-session` and `switch-client`, in addition to the `-e` argument of `new-session`.
The `has-session` check SHALL run without that variable in its environment.
Source: `src/ClaudeTeam/Program.cs` (`environment`), `src/ClaudeTeam/Processes.cs` (`Run`, `Capture`), `src/ClaudeTeam/Multiplexer.cs` (`Check`).

#### Scenario: Launch commands get the variable

- **WHEN** the tool starts a session inside a tmux pane
- **THEN** `tmux new-session` and `tmux switch-client` run with `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1` in their environment
- **AND** `tmux has-session` runs without it

#### Scenario: Running tmux server

- **WHEN** a tmux server already runs
- **THEN** the new session still receives the variable through `-e`

### Requirement: Dry run of a launch

When `--dry-run` is given without an install option, the tool SHALL print `session: <session>`, then `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1`, then each launch command on its own line, SHALL start nothing, and SHALL exit with code 0.
Each argument that contains a space SHALL be printed in single quotes.
The dry run SHALL NOT check the backend or an existing session.
Source: `src/ClaudeTeam/Program.cs` (`LaunchOutput.Write` and the dry-run return).

#### Scenario: Dry run without tmux installed

- **WHEN** the tool runs with `--dry-run` on a machine without tmux
- **THEN** it prints the session line, the variable line, and the commands
- **AND** the exit code is 0

### Requirement: Warnings before a dry run

The tool SHALL write the missing-agent warning, the missing-peer-rule warning, and the missing-skill warning to standard error before the dry-run output.
The reason is that the tool checks for these files before it handles `--dry-run`.
Source: `src/ClaudeTeam/LaunchOutput.cs` (`Preflight`), `tests/ClaudeTeam.Tests/LaunchOutputTests.cs`.

#### Scenario: Warnings before a dry run

- **WHEN** the tool runs with `--dry-run` and neither the team-leader agent nor the peer-leader rule is installed
- **THEN** both warnings are written to standard error before the dry-run output

#### Scenario: Skill warning before a dry run

- **WHEN** the tool runs with `--dry-run` and a team skill is missing
- **THEN** the missing-skill warning is written to standard error before the dry-run output

### Requirement: Existing session

The tool SHALL check for the session with `<backend> has-session -t =<session>` before it starts anything.
If that command exits with code 0, the tool SHALL write a message to standard error.
The message says that the session exists and that nothing started. It gives commands to start under `<session>-2`, to attach, and to kill the session.
The tool SHALL then exit with code 1.
Source: `src/ClaudeTeam/Multiplexer.cs` (`Check`, `ExistsMessage`), `src/ClaudeTeam/Program.cs` (the `Exists` case).

#### Scenario: Session already running

- **WHEN** a session with the resolved name exists
- **THEN** no command is run
- **AND** standard error shows `claude-team --session <session>-2`, `<backend> attach -t =<session>`, and `<backend> kill-session -t =<session>`
- **AND** the exit code is 1

### Requirement: Missing backend

The tool SHALL write `Cannot run '<backend>'. Install it and put it on PATH.` to standard error and exit with code 127 when the backend cannot be started.
Source: `src/ClaudeTeam/Multiplexer.cs` (`Check`), `src/ClaudeTeam/Processes.cs` (`NotFound`, `Capture`), `src/ClaudeTeam/Program.cs` (the `SessionState.BackendMissing` case).

#### Scenario: tmux not on PATH

- **WHEN** the tool runs on Linux and `tmux` cannot be started
- **THEN** the exit code is 127

### Requirement: Run launch commands in order

The tool SHALL run the launch commands in order and SHALL stop at the first command that exits with a nonzero code, returning that code.
When a command cannot be started, the tool SHALL write `Cannot start '<file>'. Install it and put it on PATH.` with the system message to standard error and return 127.
The tool SHALL exit with code 0 when every command succeeds.
Source: `src/ClaudeTeam/Program.cs` (the `plan.Commands` loop), `src/ClaudeTeam/Processes.cs` (`Run`).

#### Scenario: new-session fails

- **WHEN** `new-session` exits with code 1 inside a pane
- **THEN** `switch-client` is not run
- **AND** the exit code is 1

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

### Requirement: Windows argument whitespace check

On Windows, the tool SHALL write a message that names the first forwarded argument with whitespace to standard error, and exit with code 2, before it runs a launch command.
The check SHALL run before the dry-run output. The tool SHALL NOT apply it on another platform.

#### Scenario: Windows forwarded argument with a space

- **WHEN** the tool runs on Windows with `-- --append-system-prompt "a b"`
- **THEN** standard error names the argument `a b`
- **AND** no command runs
- **AND** the exit code is 2

#### Scenario: Linux forwarded argument with a space

- **WHEN** the tool runs on Linux with `-- --append-system-prompt "a b"`
- **THEN** the check passes and the launch continues

#### Scenario: Basis of the Windows rule

- **WHEN** a reader asks why the tool rejects the argument
- **THEN** the reason is that `psmux` joins arguments without quotes
- **AND** this fact is NOT RE-DERIVED (second-hand, a code comment in `src/ClaudeTeam/LaunchPlan.cs`; no Windows host with `psmux` was available)

Source: `src/ClaudeTeam/LaunchPlan.cs` (`Validate`), `src/ClaudeTeam/Program.cs` (the `LaunchPlan.Validate` call before the launch output), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`Validate_on_windows_rejects_a_forwarded_argument_with_a_space_and_names_it`, `Validate_on_linux_accepts_a_forwarded_argument_with_a_space`, `Validate_on_windows_accepts_forwarded_arguments_without_whitespace`, `Validate_on_windows_names_the_first_argument_with_a_tab`).

### Requirement: Minimum tmux version

On a platform other than Windows, the tool SHALL run `tmux -V` after the backend and session checks and before the first launch command.
If the version is older than 3.2, the tool SHALL write a message that names the found version and the minimum to standard error, start nothing, and exit with code 1.
The dry run SHALL NOT run `tmux -V`.

#### Scenario: Old tmux

- **WHEN** the tool runs on Linux and `tmux -V` prints `tmux 3.1c`
- **THEN** standard error names version 3.1c and the minimum 3.2
- **AND** no `new-session` command runs
- **AND** the exit code is 1

#### Scenario: Supported tmux

- **WHEN** `tmux -V` prints `tmux 3.2a`, `tmux 3.8`, or `tmux 4.0`
- **THEN** the launch continues

#### Scenario: Dry run

- **WHEN** the tool runs with `--dry-run`
- **THEN** the tool does not run `tmux -V`

#### Scenario: Basis of the minimum

- **WHEN** a reader asks why the minimum is 3.2
- **THEN** the reason is that tmux added `new-session -e` in 3.2
- **AND** the source is the tmux `CHANGES` file, section "CHANGES FROM 3.1c TO 3.2": "Add -e flag for new-session to set environment variables, like the same flag for new-window."

Source: `src/ClaudeTeam/TmuxVersion.cs` (`MinimumMajor`, `MinimumMinor`, `IsSupported`, `TooOldMessage`), `src/ClaudeTeam/Multiplexer.cs` (`CheckVersion`), `src/ClaudeTeam/Program.cs` (the `Multiplexer.CheckVersion` call before the launch commands), `tests/ClaudeTeam.Tests/TmuxVersionTests.cs` (`Supported_versions_pass`, `Old_versions_fail`, `Message_names_the_found_version_and_the_minimum`), `tests/ClaudeTeam.Tests/ProgramProcessTests.cs` (`Old_tmux_stops_the_launch_with_exit_1_and_names_the_version`).

### Requirement: Unknown tmux version text

If the output of `tmux -V` is not `tmux <major>.<minor>` with an optional suffix, or if `tmux -V` fails, the tool SHALL continue the launch without a version error.
Examples of such output are `tmux next-3.4` and `tmux master`.
The tool SHALL NOT check the version on Windows.

#### Scenario: Development build

- **WHEN** `tmux -V` prints `tmux next-3.4` or `tmux master`
- **THEN** the launch continues

#### Scenario: Version command fails

- **WHEN** `tmux -V` exits with a nonzero code
- **THEN** the launch continues

Source: `src/ClaudeTeam/TmuxVersion.cs` (`TryParse`, `IsSupported`), `src/ClaudeTeam/Multiplexer.cs` (`CheckVersion`), `tests/ClaudeTeam.Tests/TmuxVersionTests.cs` (`Unknown_text_continues`, `TryParse_returns_major_and_minor`), `tests/ClaudeTeam.Tests/ProgramProcessTests.cs` (`Unknown_version_text_continues_to_new_session`, `Failed_version_command_continues_to_new_session`).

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

Source: `src/ClaudeTeam/TeamSkills.cs` (`MissingWarning`), `tests/ClaudeTeam.Tests/TeamSkillsTests.cs` (`Warns_once_and_names_every_missing_skill_in_install_order`, `Warns_and_names_the_skill_when_only_a_resource_file_is_missing`).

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

Source: `src/ClaudeTeam/LaunchPlan.cs` (`Build`, `Validate`), `tests/ClaudeTeam.Tests/LaunchPlanTests.cs` (`In_process_on_linux_outside_a_pane_runs_one_tmux_command_with_only_the_mode_changed`, `In_process_inside_a_pane_still_creates_a_detached_session_and_switches`, `In_process_on_windows_uses_psmux_without_a_working_directory`, `In_process_on_windows_still_rejects_a_forwarded_argument_with_whitespace`, `In_process_keeps_the_forwarded_arguments_last_and_unchanged`), `tests/ClaudeTeam.Tests/ProgramProcessTests.cs` (`Dry_run_passes_the_teammate_mode_of_the_option`).

### Requirement: Project root of the missing-skill warning

The missing-skill warning SHALL use the project root of the requirement "Team-leader agent detection".

#### Scenario: Project root in a subfolder

- **WHEN** the tool runs in a subfolder of a git repository and a team skill file is missing under the git top-level folder
- **THEN** the missing-skill warning names that skill
- **AND** a file under the subfolder does not count as present

Source: `src/ClaudeTeam/Program.cs` (`projectRoot`, `LaunchOutput.Preflight`), `tests/ClaudeTeam.Tests/ProgramProcessTests.cs` (`Missing_skill_warning_looks_under_the_git_top_level_folder_from_a_subfolder`).
