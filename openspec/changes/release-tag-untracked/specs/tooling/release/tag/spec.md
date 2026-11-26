# Spec Delta

## ADDED Requirements

### Requirement: Tag names untracked files when only they block

If only untracked files make the working tree not clean, the `tag` mode SHALL print `The working tree has untracked files. Commit, delete, or ignore them first.` to standard error.
It SHALL then create no tag and exit with code 1.

Source: no code yet. This change adds the behavior to `scripts/release.cs` (`RunTag`) and the tests to `tests/ClaudeTeam.Tests/ReleaseScriptTests.cs`.

#### Scenario: Only untracked files

- **WHEN** the script runs `-- tag` on `main`, and the only change in the working tree is an untracked file
- **THEN** standard error shows `The working tree has untracked files. Commit, delete, or ignore them first.`
- **AND** standard error does not contain `uncommitted changes`
- **AND** no tag is created
- **AND** the exit code is 1

### Requirement: Tag names uncommitted changes for tracked files

If a tracked file has a change, staged or not staged, the `tag` mode SHALL print `The working tree has uncommitted changes. Commit or discard them first.` to standard error.
It SHALL then create no tag and exit with code 1.

Source: `scripts/release.cs` (`RunTag`). This change adds the tests to `tests/ClaudeTeam.Tests/ReleaseScriptTests.cs`.

#### Scenario: Only changes to tracked files

- **WHEN** the script runs `-- tag` on `main`, a tracked file has a change, and no untracked file exists
- **THEN** standard error shows `The working tree has uncommitted changes. Commit or discard them first.`
- **AND** standard error does not contain `untracked files`
- **AND** no tag is created
- **AND** the exit code is 1

#### Scenario: Tracked changes and untracked files

- **WHEN** the script runs `-- tag` on `main`, a tracked file has a change, and an untracked file exists
- **THEN** standard error shows `The working tree has uncommitted changes. Commit or discard them first.`
- **AND** standard error does not contain `untracked files`
- **AND** no tag is created
- **AND** the exit code is 1
