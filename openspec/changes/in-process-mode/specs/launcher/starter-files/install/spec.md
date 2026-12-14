## MODIFIED Requirements

### Requirement: Team skill files and locations

With the team-leader agent, the tool SHALL install the team skills `team-protocol`, `start-teammate`, and `end-teammate`, each as `SKILL.md` in `.claude/skills/<skill name>/`, to the same target as the agent.
The tool SHALL also install the resource files of a skill, as the requirement "Skill resource files" says.

#### Scenario: Agent and skills together

- **WHEN** the tool runs with `--install-leader-agent repo` in a git repository
- **THEN** it writes `<repo>/.claude/agents/team-leader.md`
- **AND** it writes `<repo>/.claude/skills/team-protocol/SKILL.md`, `<repo>/.claude/skills/start-teammate/SKILL.md`, and `<repo>/.claude/skills/end-teammate/SKILL.md`

#### Scenario: No local skill is installed

- **WHEN** the tool runs with any install option and any target
- **THEN** it writes no skill whose name ends with `-local`
- **AND** it writes no agent definition other than `team-leader.md`

Source: `src/ClaudeTeam/TeamSkills.cs` (`Names`, `Install`), `tests/ClaudeTeam.Tests/InstallerTests.cs`.

### Requirement: Install order

For the target `both`, the tool SHALL write the repository file before the user profile file.
If both install options are given, the tool SHALL install the peer-leader rule before the team-leader agent.
The tool SHALL install the team-leader agent before the team skills, and the team skills in the order `team-protocol`, `start-teammate`, `end-teammate`.
For each team skill, the tool SHALL install the `SKILL.md` before the resource files of that skill.

#### Scenario: Both targets

- **WHEN** the tool runs with `--install-leader-agent both` in a git repository
- **THEN** it writes `<repo>/.claude/agents/team-leader.md` and `~/.claude/agents/team-leader.md`
- **AND** it writes the repository file and then the user profile file of each team skill
- **AND** it prints `Wrote <path>` for each file

#### Scenario: Resource files after their skill

- **WHEN** the tool runs with `--install-leader-agent repo` in a git repository
- **THEN** the `start-teammate` resource files are written after `start-teammate/SKILL.md` and before `end-teammate/SKILL.md`

Source: `src/ClaudeTeam/Installer.cs` (`Run`), `src/ClaudeTeam/TeamSkills.cs` (`Names`), `tests/ClaudeTeam.Tests/InstallerTests.cs`. The order of the resource files has no code yet. The planned place is `TeamSkills.Install` in `src/ClaudeTeam/TeamSkills.cs`.

### Requirement: Repository copies of the shipped files

Each shipped file in the repository SHALL be identical to its embedded source, and the test suite SHALL fail when a copy differs.
The shipped files are `.claude/rules/claude-team-peer-leaders.md`, `.claude/agents/team-leader.md`, each team skill `SKILL.md`, and each resource file in `.claude/skills/<skill name>/_resources/`.
The embedded sources are the single source of these files.

#### Scenario: Edited rule copy

- **WHEN** only `.claude/rules/claude-team-peer-leaders.md` is edited and its embedded source is not
- **THEN** the copy test fails

#### Scenario: Edited skill copy

- **WHEN** only `.claude/skills/start-teammate/SKILL.md` is edited and its embedded source is not
- **THEN** the copy test fails

#### Scenario: Edited resource copy

- **WHEN** only `.claude/skills/start-teammate/_resources/pane.md` is edited and its embedded source is not
- **THEN** the copy test fails

#### Scenario: Edited agent source

- **WHEN** only the embedded team-leader agent source is edited
- **THEN** the copy test fails

Source: `tests/ClaudeTeam.Tests/ShippedCopyTests.cs` (`Repository_copy_matches_the_embedded_source`, one case for each file of `ShippedFiles.All`). The cases for resource files have no code yet. They need the resource files in `ShippedFiles.All` (`src/ClaudeTeam/ShippedFiles.cs`).

### Requirement: Update mode

The tool SHALL run in update mode when `--update <target>` is given and help and version are not requested.
In update mode, the tool SHALL start no session, SHALL handle each updated file at each root of the target, and SHALL then exit.
The updated files are the peer-leader rule, the team-leader agent, the team skills, and the resource files of the team skills, in install order. For the target `both`, the repository file comes before the user profile file.

#### Scenario: Update instead of launch

- **WHEN** the tool runs with `--update global`
- **THEN** it updates the files under the user profile folder, prints the results, and exits without starting a session

#### Scenario: Resource files are updated files

- **WHEN** the tool runs with `--update repo` and `.claude/skills/end-teammate/_resources/pane.md` is missing
- **THEN** it writes the file and prints `Added <path>`

Source: `src/ClaudeTeam/Updater.cs` (`Run`), `src/ClaudeTeam/ShippedFiles.cs` (`ShippedFiles.All`), `src/ClaudeTeam/Program.cs` (the update branch), `tests/ClaudeTeam.Tests/UpdaterTests.cs` (`Both_handles_the_repository_file_before_the_user_profile_file_and_ends_with_the_note`, `Mixed_states_add_replace_and_keep`), `tests/ClaudeTeam.Tests/ShippedHashesTests.cs` (`Shipped_files_are_the_rule_the_agent_and_the_skills_in_install_order`). The resource files have no code yet. They need entries in `ShippedFiles.All`.

## ADDED Requirements

### Requirement: Skill resource files

The tool SHALL embed each resource file of a team skill with the logical name `skills/<skill name>/_resources/<file>` and SHALL list it in `src/ClaudeTeam/ClaudeTeam.csproj`.
The tool SHALL install and update a resource file like the `SKILL.md` of its skill, with LF line endings and the same target. It SHALL create the `_resources/` folder when needed.
The published path of a resource file in `shipped-hashes.txt` SHALL be `skills/<skill name>/_resources/<file>`.

#### Scenario: Install writes the resource files

- **WHEN** the tool runs with `--install-leader-agent repo` in a git repository
- **THEN** it writes `<repo>/.claude/skills/start-teammate/_resources/pane.md` and `<repo>/.claude/skills/start-teammate/_resources/in-process.md`
- **AND** it writes the same two files for `end-teammate`
- **AND** each written file contains no carriage return

#### Scenario: Existing resource file without force

- **WHEN** `<repo>/.claude/skills/start-teammate/_resources/pane.md` exists and the tool runs with `--install-leader-agent repo`
- **THEN** the file content is unchanged
- **AND** the tool prints `Kept the existing <path>. Use --force to replace it.`

#### Scenario: Changed resource file in an update dry run

- **WHEN** the tool runs with `--update global --dry-run` and an installed resource file differs from the embedded text
- **THEN** no file is written
- **AND** the output has the line `Would replace <path> (<label>)` followed by the line diff

#### Scenario: Hash of the current resource text

- **WHEN** the text of an embedded resource file changes and the hash list does not
- **THEN** the hash test fails

Source: not yet implemented. The planned places are `src/ClaudeTeam/ClaudeTeam.csproj` (`EmbeddedResource`), `src/ClaudeTeam/TeamSkills.cs` (`Install`, `ResourceName`), `src/ClaudeTeam/ShippedFiles.cs` (`All`), `src/ClaudeTeam/shipped-hashes.txt`. The planned tests are in `tests/ClaudeTeam.Tests/InstallerTests.cs`, `UpdaterTests.cs`, and `ShippedHashesTests.cs`.

### Requirement: Update never deletes a resource file

The tool SHALL NOT delete a file during an update. A file that a later version of the tool no longer ships stays at the target, and the tool prints no line for it.
The reason: a `SKILL.md` of a later version no longer links to a removed resource file, so the file is not used. A delete could remove a file that a user edited, and a delete is hard to undo.

#### Scenario: Orphan file

- **WHEN** `.claude/skills/start-teammate/_resources/old.md` exists at the target, the tool does not ship it, and the tool runs with `--update repo`
- **THEN** the file is unchanged
- **AND** no output line names the file

Source: not yet implemented as a new rule. The existing code never deletes a file: `src/ClaudeTeam/Updater.cs` (`Run`, `Write`). The planned test is in `tests/ClaudeTeam.Tests/UpdaterTests.cs`.
