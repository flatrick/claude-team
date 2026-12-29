# Tasks

Order: tests before behavior (`.claude/rules/development.md`). A task marked **approval** needs the approval of the operator.

## 1. Facts to confirm first

- [x] 1.1 Repeat the probe on Linux, as `design.md` describes it: start `claude --teammate-mode in-process` in a separate tmux server (`tmux -L <name>`) with `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1`, start one teammate, then read `~/.claude/teams/<team>/config.json` and `inboxes/`. Also run `ListAgents` and copy its output. Record the commands and the output in the report. If the result differs from `design.md`, report it to the team lead and stop.

## 2. Launcher option

- [x] 2.1 Red tests in `tests/ClaudeTeam.Tests/OptionsTests.cs`: one test for each scenario of the requirements "In-process option" and "In-process option needs a session start". Run them and confirm that they fail because the option is missing, not because of a build error.
- [x] 2.2 Red tests in `LaunchPlanTests.cs`: the command line with `in-process` (scenario "In-process mode"), and the scenarios of "In-process mode keeps the multiplexer session" for Linux, Windows, the dry run, and a forwarded argument with whitespace.
- [x] 2.3 Red test in `HelpTests.cs` for the requirement "Help names the in-process option".
- [x] 2.4 In `src/ClaudeTeam/Options.cs`, parse `--in-process` and `-ip` and apply the combination rule of design D8. Add the flag to `LaunchInputs`, and pass it from `src/ClaudeTeam/Program.cs`.
- [x] 2.5 In `src/ClaudeTeam/LaunchPlan.cs`, write `in-process` or `tmux` after `--teammate-mode`. Update `src/ClaudeTeam/Help.cs` and the sentence about `--teammate-mode tmux` in `README.md`.
- [x] 2.6 Confirm that the tests of 2.1 to 2.3 pass.

## 3. Skills and packaging

- [x] 3.1 Red tests in `tests/ClaudeTeam.Tests/ShippedContentTests.cs` for the requirements "Skills select steps by backend type", "Resource files of the team skills", "Pane steps in resource files", "In-process steps in resource files", and "Pane-only guidance stays in the pane steps", and for the changed requirements "psmux and PowerShell forms" and "No repository conventions in shipped text". Confirm that they fail for the right reason.
- [x] 3.2 Red tests for the install spec: resource files written in order and with LF only (`InstallerTests.cs`), kept without `--force`, added and replaced by `--update`, an orphan file left unchanged (`UpdaterTests.cs`), the hash of each current resource text (`ShippedHashesTests.cs`), and the repository-copy case for each resource file (`ShippedCopyTests.cs`).
- [x] 3.3 Add the resource list for each skill to `src/ClaudeTeam/TeamSkills.cs`. Add the `EmbeddedResource` entries to `src/ClaudeTeam/ClaudeTeam.csproj`. Add the entries to `ShippedFiles.All` in `src/ClaudeTeam/ShippedFiles.cs`.
- [x] 3.4 Write the shipped text as the table in design D4 says: edit the two `SKILL.md` files, and write `_resources/pane.md` and `_resources/in-process.md` for each skill in `src/ClaudeTeam/skills/`. Move the pane checks into the pane files without changing them. Follow `.claude/rules/writing-style.md`. Give each bash command a PowerShell form.
- [x] 3.5 Add the hash of each new or changed shipped text to `src/ClaudeTeam/shipped-hashes.txt`.
- [x] 3.6 Copy the shipped files to `.claude/skills/<skill name>/` and `_resources/` in the repository. Confirm that the copy test passes.
- [x] 3.7 Guard check (`.claude/rules/testing-discipline.md`): change one line of a resource copy and confirm that the copy test fails. Restore the line and record both results in the report.

## 4. Install

- [x] 4.1 **Approval.** Run `dotnet run --file scripts/install-tool.cs -- install` from the worktree. Ask the other leaders first, as `.claude/rules/claude-team-peer-leaders.md` says.
  The operator approved and ran the install of version 0.2.1-alpha.0.96+378d794. Then `claude-team --update global` ran.
- [x] 4.2 Run `claude-team --install-leader-agent repo --dry-run` in a scratch repository. Confirm that the output lists the four resource files. Record the output.

## 5. Checks that need a person or a real run

- [x] 5.1 **Operator step, Windows.** On a Windows host with psmux, run `claude-team -ip`, start one teammate, and run the in-process steps of `start-teammate` and `end-teammate`. Record `backendType`, the `ListAgents` output, the inbox state, and the PowerShell forms that you used.
  Done on Windows. `design.md`, "Context" and "Windows and non-Windows paths", records the results and the steps to re-derive them.
- [x] 5.2 Control run on Linux: start `claude-team` in a repository whose `.claude/settings.json` has `"teammateMode": "tmux"`, once with `-ip` and once without. Start one teammate in each. Record `backendType` for both runs. This confirms that the flag overrides the setting.
- [x] 5.3 On Linux, start a real session with `-- --teammate-mode tmux` after `-ip`, start one teammate, and record `backendType`. This shows which of the two values Claude Code uses.
- [x] 5.4 If the operator answered design D6, D7, or D8 with another option than the one in the artifacts, report this to the team lead. The requirements writer then changes the artifacts before task 2 starts.

## 6. Verify

- [x] 6.1 Run `openspec validate in-process-mode --strict`, `openspec validate --all --strict`, and `openspec validate --archived`. Confirm that each passes with no warnings.
- [x] 6.2 Run the gate of the `dotnet-workflow` skill: a clean build, then the full test run of `ClaudeTeam.slnx`. Read both logs.
- [x] 6.3 Run the `openspec-verify-change` skill and write its findings to the ledger.
  Section 9 holds the test gaps from this verification.
- [x] 6.4 In the report, say that tasks 5.1 to 5.3 are done or open.
- [ ] 6.5 At archive time, find each source line in the synced specs that says "not yet implemented" or "no code yet". Replace each such statement with the source file and the test names.
  Also update the Purpose of two main specs, because a delta spec does not change a Purpose.
  The Purpose of `launcher/starter-files/content` must name the resource files of the team skills.
  The Purpose of `launcher/starter-files/install` must not say "two starter files".

## 7. Warning for resource files

- [x] 7.1 Red tests in `tests/ClaudeTeam.Tests/TeamSkillsTests.cs` for the requirement "Missing-skill warning": a missing resource file names its skill, and files in different locations give no warning. Confirm that they fail because the warning ignores resource files.
- [x] 7.2 In `src/ClaudeTeam/TeamSkills.cs`, make `MissingWarning` check each resource file in both locations (design D11).
- [x] 7.3 Update the sentence about the launch warning in `README.md`.
- [x] 7.4 Run `openspec validate in-process-mode --strict`, `openspec validate --all --strict`, and `openspec validate --archived`, and the gate of the `dotnet-workflow` skill.

## 8. Windows label of the confirmed forms

- [x] 8.1 Red tests in `tests/ClaudeTeam.Tests/ShippedContentTests.cs` for the requirements "psmux and PowerShell forms" and "Shutdown check reads member names only". Assert each confirmed form, and assert that the two skills and their pane files do not contain `not tested on Windows`. Change each assertion that requires these words. Run the tests and confirm that they fail because the words are present.
- [x] 8.2 In `src/ClaudeTeam/skills/`, remove each `(not tested on Windows)` text from the `SKILL.md` and `_resources/pane.md` of `start-teammate` and `end-teammate`. Change no command.
- [x] 8.3 Add the hash of each changed file to `src/ClaudeTeam/shipped-hashes.txt`. Keep the earlier lines, so that `--update` recognizes an earlier shipped text.
- [x] 8.4 Copy the changed files to `.claude/skills/<skill name>/` and `_resources/` in the repository. Confirm that the copy test passes.
- [x] 8.5 Run `openspec validate in-process-mode --strict`, `openspec validate --all --strict`, and `openspec validate --archived`, and the gate of the `dotnet-workflow` skill.

## 9. Findings of the verification

The behavior for 9.1 to 9.3 exists, so each of these tests passes on its first run. Task 9.4 shows that each test guards its place.
Tasks 9.5 and 9.6 change the text of the missing-skill warning.
`README.md` needs no change for this text: it does not quote the warning, and it says that an update overwrites edits.

- [ ] 9.1 In `tests/ClaudeTeam.Tests/ProgramProcessTests.cs`, add a process test that runs `--in-process --dry-run --session demo`. Assert `--teammate-mode in-process`. Run the same command without `--in-process`, and assert `--teammate-mode tmux`.
- [ ] 9.2 In `tests/ClaudeTeam.Tests/OptionsTests.cs`, extend `In_process_with_help_or_version_parses`. Add `--in-process --help --install-leader-agent repo` and `--in-process --version --update repo`.
- [ ] 9.3 In `tests/ClaudeTeam.Tests/ShippedContentTests.cs`, assert these texts of the two skills:
  - the full mode mapping: steps 4 and 5 of `start-teammate`, and the mapping sentence in step 2 of `end-teammate`
  - the handling of an unknown value: step 6 of `start-teammate`, and the last sentence of step 2 of `end-teammate`
  - each reference to a step number in `end-teammate`
- [ ] 9.4 For each new test of 9.1 to 9.3, break the place that it guards, and confirm that the test fails. Restore the place. Record both results in the report.
- [ ] 9.5 Red test in `tests/ClaudeTeam.Tests/TeamSkillsTests.cs` for the requirement "Advice in the missing-skill warning". Assert the exact text of design D11 in `Warns_once_and_names_every_missing_skill_in_install_order`. Assert `--update` in `Warns_and_names_the_skill_when_only_a_resource_file_is_missing`. Confirm that the tests fail because the text does not name `--update`.
- [ ] 9.6 In `src/ClaudeTeam/TeamSkills.cs`, change the text that `MissingWarning` returns to the text of design D11. Add no condition.
- [ ] 9.7 Run the gate of the `dotnet-workflow` skill, `openspec validate in-process-mode --strict`, `openspec validate --all --strict`, and `openspec validate --archived`.
