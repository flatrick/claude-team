# Design

## Context

`RunTag` in `scripts/release.cs` runs `git status --porcelain`.
It prints one message when that command fails or when its output is not empty.
In the porcelain output, each line of an untracked file or folder starts with `??`.
See proposal.md, "Why", for the problem.

## Goals / Non-Goals

**Goals:**

- Name untracked files as the cause when only they block the tag.
- Prove the behavior with an automated test.

**Non-Goals:**

- A change to the checks of `tag`, to their order, or to their exit codes.
- A shared check for `tag` and `prepare`.

## Decisions

### D1: Choose the message from the porcelain output

The script prints the new message only when all of these are true:

- `git status --porcelain` succeeds.
- Its output is not empty.
- Each line of the output starts with `??`.

In each other case where the script refuses at this check, it prints the message about uncommitted changes.
This includes a failed `git status` command.

Caution: a failed command gives empty output, and an "each line" test is true for an empty set.
Thus the code must check the exit code and the empty output before it tests the lines.

Alternative: run a second command, for example `git diff --quiet HEAD`.
Rejected, because the output that the script already reads gives the answer.

### D2: The message names the cause and lists no paths

The operator decided that, if only untracked files block the tag, `tag` prints a separate message with no paths.
The new message is `The working tree has untracked files. Commit, delete, or ignore them first.`
The reason is that the operator then sees the real cause.
The message lists no paths, because `git status` shows them.
The text says "delete", because "discard" applies to a change, not to a new file.
It says "ignore", because an ignore rule also makes the tree clean.

Alternative: list the untracked paths in the message.
This adds code and spec text, and the list can be long.

Alternative: print one message that names both causes for each tree that is not clean.
That message does not tell the operator which cause is real.

A tree with tracked changes and untracked files keeps the message about uncommitted changes.
That message is true for such a tree, and this change covers only the case where untracked files alone block the tag.

### D3: Test the script as a process in a temporary repository

No test in `tests/ClaudeTeam.Tests` runs `scripts/release.cs` yet.
The script finds its checkout from its own file path.
Thus each test copies `scripts/release.cs` into the `scripts/` folder of a new Git repository.
The test creates that repository with `Directory.CreateTempSubdirectory`, as `.claude/rules/test-temp-paths.md` requires.

Each test does these steps:

1. Run `git init` with the branch `main`.
2. Commit the copy of the script, so that the tree is clean.
3. Make the change that the scenario names.
4. Run `dotnet run --file <copy> -- tag`.
5. Check standard error, the exit code, and that `git tag` lists no tag.

The tests need no `origin`, because the script refuses before `git fetch`.
For the Git commands and for the script, each test sets these environment variables:

- `GIT_CONFIG_GLOBAL` to an empty file, and `GIT_CONFIG_NOSYSTEM=1`. Then Git reads no global or system configuration file.
- `XDG_CONFIG_HOME` to the temporary folder of the test, which holds no `git/ignore` file.

The first two variables do not stop the default global ignore file, `$XDG_CONFIG_HOME/git/ignore`.
If `XDG_CONFIG_HOME` is not set, Git reads `$HOME/.config/git/ignore`.
With these three variables, the global and system Git settings of the person, for example a global ignore file, do not change the result.
The test also gives the commit identity in environment variables.

Alternative: a manual run in a throwaway repository under `.scratch/`.
Rejected, because it leaves no test that fails after a regression.

### Platforms

The change uses no shell and no path syntax of one platform.
The same code and tests apply to Windows and to other systems.
The tests start `git` and `dotnet` with `ProcessStartInfo` and `ArgumentList`.

### Writes outside the repository

The script itself writes nothing new.
The tests write to a temporary directory and remove it.
`dotnet run --file` puts its build output in a user folder or a temporary folder of the .NET SDK, outside the repository.

## Risks / Trade-offs

- [The nested `dotnet run` inherits environment variables of the test host, and its build fails] → The red run shows this. The test must fail only on the message, so the implementer reads the failure text.
- [Each test builds a copy of the script, so the test run takes longer] → Keep one test for each scenario of the delta spec.
- [The setting `status.showUntrackedFiles=no` hides untracked files from `git status`] → The current check has the same behavior, and this change keeps it.
