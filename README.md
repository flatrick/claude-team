# claude-team

`claude-team` is a launcher. It starts a native Claude agent-team leader in a tmux session. On Windows, it uses [psmux](https://github.com/psmux/psmux) with PowerShell 7. It uses the `tmux` compatibility executable of psmux on `PATH`.

## Install

Install from a checkout with `scripts/install-tool.cs`. The script packs the code of its own checkout. It installs the code as a user-global .NET tool.

```bash
dotnet run --file scripts/install-tool.cs -- install
dotnet run --file scripts/install-tool.cs -- reinstall
dotnet run --file scripts/install-tool.cs -- uninstall
dotnet run --file scripts/install-tool.cs
```

The last command has no argument and runs `status`. It prints the installed version and the branch of the checkout. It also prints whether `~/.dotnet/tools` is on `PATH`.
A running leader keeps its old build until you restart it. The `status` output also names the commit of the installed build. The commands are in [`openspec/specs/tooling/install-tool/`](openspec/specs/tooling/install-tool/).

Run `claude-team --version` to print the version and the short commit of a build, for example `claude-team 0.1.1-alpha.0.3+bf37b92`. MinVer takes the version from the git tags with the prefix `v`. The behavior is in [`openspec/specs/tooling/release/build-version/`](openspec/specs/tooling/release/build-version/).

## Release

A release is a git tag `vX.Y.Z` on a commit of `origin/main`, and a `CHANGELOG.md` entry. The release commands run locally. Install `git-cliff` first. `scripts/release.cs` never pushes.

1. Work on a branch in a worktree. Use Conventional Commits. Clean up the commits before the pull request.
2. When the branch is ready, run `dotnet run --file scripts/release.cs -- prepare` on the branch. The script asks `git-cliff` for the next version and commits `CHANGELOG.md` as `chore(release): vX.Y.Z`. While the major version is 0, every release is a minor bump. To choose a version, add `--set-version X.Y.Z`.
3. Open the pull request and use "Rebase and merge".
4. In the main checkout, run `git pull --ff-only`. Then run `dotnet run --file scripts/release.cs -- tag`. Push the tag with the command that the script prints.

The release flow needs the rule `chore(release)` in `cliff.toml`. `gir init --force` overwrites `cliff.toml` and removes the rule. After you run it, add the rule again.

The behavior is in [`openspec/specs/tooling/release/`](openspec/specs/tooling/release/).

## Run and attach

Run the command in the folder where you want to work: the main checkout or a linked worktree.

```text
claude-team
```

The launcher runs `claude --teammate-mode tmux --name <name>` (`--teammate-mode in-process` with `--in-process` or `-ip`) in a multiplexer session with the same name. It adds `--agent team-leader` when a `team-leader` agent exists in `.claude/agents/` or `~/.claude/agents/`. The launcher passes everything after `--` to `claude`.

The default name comes from the origin repository name. In a linked worktree, the default name is `<repo>+<worktree>`. Without an origin, the default name is the folder name of the main checkout. Outside a git repository, the default name is the current folder name. Use `--session <name>` to choose another name. `claude-team --help` shows the rules and the options.

If a session with that name exists, the launcher starts nothing. It prints how to start under another name, how to attach, and how to close the session. To attach, run `tmux attach -t <name>`. On Windows, use `psmux attach -t <name>`.
Inside a multiplexer pane, the launcher creates the session detached. Then it switches to the session.

The launcher needs tmux 3.2 or newer, because it uses `new-session -e`. Before a launch on a platform other than Windows, it runs `tmux -V`. If the version is older, it prints a message and exits with code 1. If the version text is not `tmux <major>.<minor>`, for example `tmux next-3.4`, the launcher continues. The version check does not run with `--dry-run` or on Windows.

The shipped `end-teammate` skill needs `python3` for its shutdown check on Linux and macOS.

A default session name replaces whitespace, periods, and colons with `_`. The launcher rejects a `--session` value that contains whitespace, a control character, a period, or a colon. On Windows, psmux joins arguments without quotes, so the launcher also rejects a forwarded argument that contains whitespace. It exits with code 2 and names the argument.

Use `claude-team --dry-run` to print the session name, the variable, and the commands without starting anything.

The launcher sets `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1` for Claude. Without it, Claude starts no teammate. NOT RE-DERIVED (second-hand — Claude Code agent-teams docs, relayed by a docs agent, not us)
For a new session, the launcher also passes the variable with `new-session -e`. A running tmux server does not take the variable from the client (`src/ClaudeTeam/Program.cs`, comment before `Processes.Run`). The psmux `new-session -e` flag is NOT RE-DERIVED (psmux docs only; not run on Windows; needs a human).
An existing session keeps its old environment. To apply the variable, run `tmux kill-session -t <name>` (on Windows, `psmux kill-session -t <name>`). Then run the launcher again.

Project `.claude/settings.json` sets `teammateMode` to `tmux`. The [settings reference](https://code.claude.com/docs/en/settings-reference#teammatemode) of Claude permits this key in any settings file.

The launcher behavior is in [`openspec/specs/launcher/`](openspec/specs/launcher/).

## Starter files

The launcher installs these starter files into the repository (`.claude/`), the user profile (`~/.claude/`), or both:

- the peer-leader rule `claude-team-peer-leaders.md`
- the `team-leader` agent
- the team skills `team-protocol`, `start-teammate`, and `end-teammate`

```text
claude-team --install-peer-rule <repo|global|both>
claude-team --install-leader-agent <repo|global|both>
claude-team --update <repo|global|both> --dry-run
claude-team --update <repo|global|both>
```

`--install-leader-agent` writes the agent and the three skills to the same target. It keeps an existing file unless you add `--force`.
With the target `both`, the last line of the output starts with `Note:`. For a name in both places, Claude Code uses the skill in the user profile and the agent in the repository. Keep both copies the same.

`--update` adds each missing shipped file and replaces each file that differs from the text in the tool. This includes the rule. An update overwrites your edits in these files. Run it with `--dry-run` first. The dry run writes nothing. It prints each change as a diff, and it labels a replaced file `older shipped version` or `edited`.

At launch, the launcher warns when the agent, the rule, or a team skill file (the `SKILL.md` or a file in `_resources/`) is missing from both locations. It does not warn about a copy that differs from the shipped text. Run `claude-team --help` for the options. The behavior is in [`openspec/specs/launcher/starter-files/install/spec.md`](openspec/specs/launcher/starter-files/install/spec.md).

### Leader memory

The shipped agent sets `memory: local`. Claude Code keeps the memory of the leader in `.claude/agent-memory-local/` of each repository. Add `.claude/agent-memory-local/` to the `.gitignore` of each repository where you run the leader, so that you do not commit the memory. The install prints a `Reminder:` line about this. The tool edits no `.gitignore` file.

### Local extensions

Each shipped file starts with a call to a `-local` skill: `team-leader-local`, `team-protocol-local`, `start-teammate-local`, or `end-teammate-local`. If the skill does not exist, the call gives `Unknown skill` and the agent continues. A `-local` skill holds the conventions of one repository. Create it in the `.claude/skills/` folder of that repository. Do not put it in `~/.claude/skills/`: a user profile skill hides a repository skill of the same name. The tool never installs or updates a `-local` skill. A teammate that loaded `team-protocol-local` writes `team-protocol loaded +local` in its first message.

The `.claude/agents/team-leader.md` and `.claude/skills/<skill name>/SKILL.md` files of this repository are copies of the shipped sources in `src/ClaudeTeam/`. A test fails when a copy differs. This repository keeps its own conventions in `.claude/skills/*-local/`.

## Several leaders and teammates

The peer-leader rule is [`.claude/rules/claude-team-peer-leaders.md`](.claude/rules/claude-team-peer-leaders.md). The leader and the predefined teammate roles are agent definitions in [`.claude/agents/`](.claude/agents/). Ask the leader for a teammate by agent type. The [`start-teammate`](.claude/skills/start-teammate/SKILL.md) and [`team-protocol`](.claude/skills/team-protocol/SKILL.md) skills define the procedure.

## Where things live

- [`AGENTS.md`](AGENTS.md): repository rules for agents.
- [`openspec/specs/`](openspec/specs/): current behavior of the tool.
- [`friction/README.md`](friction/README.md): friction log, one file for each entry.
- [`GIT-IT-RIGHT.md`](GIT-IT-RIGHT.md): commit message checking with gir.
