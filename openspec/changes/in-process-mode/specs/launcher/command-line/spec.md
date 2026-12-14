## MODIFIED Requirements

### Requirement: Accepted options

The tool SHALL accept only these options: `--session <name>`, `--dry-run`, `--in-process`, `-ip`, `-h`, `--help`, `--version`, `--install-peer-rule <target>`, `--install-leader-agent <target>`, `--update <target>`, `--force`, and `--`.

#### Scenario: No arguments

- **WHEN** the tool runs with no arguments
- **THEN** no session override, dry run, in-process mode, help, version, install target, update target, force, or forwarded argument is set

#### Scenario: Unknown option

- **WHEN** an argument before `--` is not an accepted option, for example `--unknown`
- **THEN** parsing fails with the message `Unknown option '--unknown'. Put Claude arguments after --.`

Source: `src/ClaudeTeam/Options.cs` (`Parse`), `tests/ClaudeTeam.Tests/OptionsTests.cs` (`Parses_every_option_and_forwards_the_rest`, `Parses_update_in_any_letter_case`, `Update_is_null_by_default`). The options `--in-process` and `-ip` have no code yet. The planned place is the `Parse` method in `src/ClaudeTeam/Options.cs`.

## ADDED Requirements

### Requirement: In-process option

The tool SHALL accept `--in-process` and its alias `-ip` as the same option, and the option SHALL take no value.
The option selects the teammate mode `in-process` for the Claude team leader that the tool starts. The tool SHALL NOT change any other behavior of a launch because of this option.
The reason for the option: when the pane start of teammates breaks, the operator relaunches with one flag. The mode is explicit, so the shipped skills can rely on it.

#### Scenario: Long form

- **WHEN** the tool runs with `--in-process`
- **THEN** in-process mode is set

#### Scenario: Short form

- **WHEN** the tool runs with `-ip`
- **THEN** in-process mode is set, as for `--in-process`

#### Scenario: Both forms together

- **WHEN** the tool runs with `--in-process -ip`
- **THEN** in-process mode is set and parsing succeeds

#### Scenario: Option after the separator

- **WHEN** the tool runs with `-- -ip`
- **THEN** in-process mode is not set
- **AND** `-ip` is forwarded to `claude` unchanged

#### Scenario: With session and dry run

- **WHEN** the tool runs with `--in-process --session demo --dry-run`
- **THEN** in-process mode, the session `demo`, and the dry run are all set
- **AND** the option does not change the session name

Source: not yet implemented. The planned place is the `Parse` method in `src/ClaudeTeam/Options.cs`. The planned tests are in `tests/ClaudeTeam.Tests/OptionsTests.cs`.

### Requirement: In-process option needs a session start

The tool SHALL reject `--in-process` and `-ip` when `--install-peer-rule`, `--install-leader-agent`, or `--update` is also given.
The tool SHALL accept the option with `-h`, `--help`, and `--version`, and help or version SHALL then win as for any other launch option.
The reason: these options start no session, so the mode has no effect. A rejection tells the operator that the flag did nothing. This follows the rule for `--force`.

#### Scenario: In-process with an install option

- **WHEN** the tool runs with `--in-process --install-leader-agent repo`
- **THEN** parsing fails with the message `Use --in-process only when you start a session.`
- **AND** the exit code is 2

#### Scenario: Short form with update

- **WHEN** the tool runs with `-ip --update global`
- **THEN** parsing fails with the message `Use --in-process only when you start a session.`

#### Scenario: In-process with help

- **WHEN** the tool runs with `--in-process --help`
- **THEN** the help text is printed
- **AND** the exit code is 0

Source: not yet implemented. The planned place is the `Parse` method in `src/ClaudeTeam/Options.cs`, next to the `force` check. The planned tests are in `tests/ClaudeTeam.Tests/OptionsTests.cs`.

### Requirement: Help names the in-process option

The help text SHALL list `--in-process` with its alias `-ip` in the options section. It SHALL say that the option starts teammates inside the leader process, and that without it teammates start in panes.

#### Scenario: Help lists the option

- **WHEN** the tool runs with `--help`
- **THEN** the options section names `--in-process` and `-ip`
- **AND** it says that teammates start in panes without the option

Source: not yet implemented. The planned place is `Text` in `src/ClaudeTeam/Help.cs`. The planned test is in `tests/ClaudeTeam.Tests/HelpTests.cs`.
