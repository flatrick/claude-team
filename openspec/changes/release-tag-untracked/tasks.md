# Tasks

## 1. Message of `tag` for untracked files

- [x] 1.1 Load the `dotnet-workflow` skill. Red test: create `tests/ClaudeTeam.Tests/ReleaseScriptTests.cs` as design D3 says. Add a test for the scenario "Only untracked files" of the delta spec. Run the test and confirm that it fails. Confirm that the failure shows the message about uncommitted changes, not a build error or a setup error. Record the red result in the report.
- [x] 1.2 Guard tests: add a test for the scenario "Only changes to tracked files" and a test for the scenario "Tracked changes and untracked files". In the second of these, create the changes so that both are present at the same time. Confirm that both tests pass before the code change.
- [x] 1.3 Change `RunTag` in `scripts/release.cs` as design D1 and D2 say. Do not change `RunPrepare`. Confirm that the tests of 1.1 and 1.2 pass.
- [x] 1.4 Verify the guards, as `.claude/rules/testing-discipline.md` says. In `RunTag`, change the "each line" test to an "any line" test. Confirm that the test "Tracked changes and untracked files" fails. Remove the mutation. Confirm that the tests pass again. Record both results in the report.
- [x] 1.5 Inspect the diff of `scripts/release.cs`. Confirm that a failed `git status` command still gives the message about uncommitted changes, as design D1 says.

## 2. Verify

- [x] 2.1 Run `openspec validate release-tag-untracked --strict`, `openspec validate --all --strict`, and `openspec validate --archived`. Confirm that each passes with no warnings. Put the output in the report.
- [x] 2.2 Run the gate of the `dotnet-workflow` skill: a clean build, then the full test run (`dotnet test`) of `ClaudeTeam.slnx`. Read both logs. Confirm that each test passes.

## Workflow follow-up

- In the report, say that a person must still run the new tests on Windows.
- Archive the change in the worktree before the branch merges. At archive time, replace each "Source:" line that this change adds to the synced spec. Give the source file and the test names.
