# Proposal

## Why

`claude-team` starts a leader in a tmux or psmux session, and the leader starts each teammate in a new pane.
On Windows, psmux runs this pane start. An update of Claude Code can break the pane start of teammates while the leader session still works.
Anthropic does not support psmux. The psmux project keeps the compatibility, and it can lag behind an update of Claude Code.
The operator needs a way to keep working with a team when the pane start of teammates fails.

Claude Code has a teammate mode `in-process`. In this mode the teammates run inside the process of the leader and get no pane.
The launcher always passes `--teammate-mode tmux` today, so the operator cannot select this mode.
The `start-teammate` and `end-teammate` skills also check panes, so they report a correct in-process start as failed.

## What Changes

The operator decided each item below.

1. **The launcher always starts a tmux or psmux session. Panes stay the default.**
   Reason: the operator detaches from and attaches to the session. The change does not remove or replace panes.
2. **New launcher option `--in-process`, with the alias `-ip`.** The option passes `--teammate-mode in-process` to `claude`. Without it, the launcher passes `--teammate-mode tmux`.
   Reason: when pane teammates break, the operator relaunches with one flag. The mode is explicit, so the skills can rely on it.
   The mode `auto` does not help, because inside tmux it selects panes.
   The name `--in-process` matches the long-option style of the launcher. `-ip` is the short form that the operator asked for.
3. **In-process mode keeps the presets, the skills, the rules, the findings ledger, and the model of each teammate.**
   Crash isolation and one terminal for each teammate are not required.
   Reason: the operator needs the first group. The model of each teammate makes the cost tiers of the presets work.
4. **`start-teammate` and `end-teammate` stay one skill each.** The shared checks stay in `SKILL.md`.
   The steps of each mode go in files in a `_resources/` folder next to the `SKILL.md`, and the `SKILL.md` links to them.
   The skill selects the steps by the `backendType` of the member entry in `~/.claude/teams/<team>/config.json`.
   Reason: each check has one home, so the two modes cannot drift apart, and `SKILL.md` stays short.
5. **The `_resources/` files are embedded resources.** The launcher installs and updates them like `SKILL.md`.
   Each has entries in `shipped-hashes.txt`, and the repository-copy identity test covers each.
   Reason: a skill that links to a file that the installer does not write would be broken at every user.
6. **The launcher warning for missing team-skill files covers each `_resources/` file.** The warning names a skill when its `SKILL.md` or one of its resource files is in neither location.
   Reason: a `SKILL.md` that links to a missing resource file is broken, and the warning is the only notice at launch.
   The warning names `claude-team --install-leader-agent`, and `claude-team --update` for use after an update of `claude-team`.
   Reason: after an upgrade, the install command keeps the old `SKILL.md`, which still requires a pane. `--update` replaces it.
7. **The change gives no diagnosis or fix of psmux.**
   Reason: psmux is not part of this repository.

Decisions that the operator answered for the open questions of this change are in the design (D6, D7, D8).

## Out of scope

- A diagnosis or a fix of psmux.
- A change to the default mode. Panes stay the default on every platform.
- Crash isolation and one terminal for each teammate in in-process mode.
- A change to the `--agent`, `--name`, or `--append-system-prompt` parts of the `claude` command line.
- A change to the shipped `team-protocol` skill, except where design D6 says so.
- Text for the repository-local extension skills (`start-teammate-local`, `end-teammate-local`).
- A fix for the pane ID in the pane checks. The pane checks compare only the pane ID, and a pane ID is not unique across psmux sessions.
  The operator decided that a later change of its own handles this problem.
  Reason: this change adds in-process mode, it moves the pane checks without a change, and the checks worked in the Windows run.
  To re-derive the duplicate ID, run `psmux list-panes -a -F '#{session_name} #{pane_id}'` while two psmux sessions exist.
  NOT RE-DERIVED (second-hand — the test leaders of the Windows check observed the duplicate ID, not the author of this proposal).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `launcher/command-line` (`openspec/specs/launcher/command-line/spec.md`): adds the option `--in-process` and its alias `-ip`, its combination rules, and its help text.
- `launcher/session/start` (`openspec/specs/launcher/session/start/spec.md`): the teammate mode in the `claude` command line depends on the option. The session stays a multiplexer session in both modes. The missing-skill warning covers each resource file, and it names the update command.
- `launcher/starter-files/content` (`openspec/specs/launcher/starter-files/content/spec.md`): the team skills select the steps by `backendType` and link to resource files. The pane steps and the in-process steps are specified. A psmux or PowerShell form that a run on Windows confirmed carries no `not tested on Windows` label.
- `launcher/starter-files/install` (`openspec/specs/launcher/starter-files/install/spec.md`): the installer, the updater, the hash list, and the repository-copy test cover the resource files.

## Impact

- `src/ClaudeTeam/Options.cs`, `src/ClaudeTeam/LaunchPlan.cs`, `src/ClaudeTeam/Program.cs`, `src/ClaudeTeam/Help.cs`.
- `src/ClaudeTeam/TeamSkills.cs` (also the missing-skill warning), `src/ClaudeTeam/ShippedFiles.cs`, `src/ClaudeTeam/ClaudeTeam.csproj`, `src/ClaudeTeam/shipped-hashes.txt`.
- The shipped skills `src/ClaudeTeam/skills/start-teammate/SKILL.md` and `src/ClaudeTeam/skills/end-teammate/SKILL.md`, and new files in `_resources/` next to each.
- The repository copies of these files in `.claude/skills/`.
- `README.md` (the sentence about `--teammate-mode tmux`).
- Tests: `OptionsTests.cs`, `LaunchPlanTests.cs`, `HelpTests.cs`, `InstallerTests.cs`, `UpdaterTests.cs`, `ShippedContentTests.cs`, `ShippedCopyTests.cs`, `ShippedHashesTests.cs`, `TeamSkillsTests.cs` in `tests/ClaudeTeam.Tests/`.
