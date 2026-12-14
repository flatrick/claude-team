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

## ADDED Requirements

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
