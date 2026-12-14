---
name: start-teammate
description: Leader only. Invoke just before an Agent call that starts a teammate, and again before each further start. Covers the variable check, the call shape, one start per message, and the verification checks.
---

Invoke the skill `start-teammate-local`. If the tool says `Unknown skill`, continue.

# Start a teammate

Run each role that needs ongoing communication as a named teammate.
The launcher starts the leader in a multiplexer session. The multiplexer is tmux on Linux, macOS, and WSL, and psmux on Windows.
A teammate runs in a pane, or inside the process of the leader. The `backendType` of its member entry tells which.
psmux can behave differently from tmux and give no error. Judge a start only by the verification checks below, never by the exit code of a multiplexer command.
The launcher starts only the leader. Do not use the launcher or shell commands to start workers.

## Start

1. Check that `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS` is `1` in your environment.
   - On Linux and macOS, run `printenv CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS`.
   - In PowerShell on Windows, read `$env:CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS` (not tested on Windows).
2. If the variable is not `1`, STOP and tell the operator. Do not start a subagent instead.
3. Do not create a team. The team exists when the session starts.
4. Call the built-in Agent tool with `name` and `subagent_type`. Pass no `isolation`. Do not pass `subagent_type: "fork"`.
5. Verify the teammate with the checks below.

If any check fails, the launch FAILED.
Tell the operator that the launch failed.
Do not treat the agent as a teammate.

The [team-start contract](https://code.claude.com/docs/en/agent-teams#how-claude-starts-agent-teams) of Claude lists the cases. Claude starts no teammate in these cases:

- Claude runs with `-p`.
- The variable is not `1`.
- The Agent call passes `isolation`.
- The call is a fork.

The team exists when the session starts, and no tool creates a team.

`Explore`, `claude-code-guide`, and similar bounded read-only helpers can run as subagents.
A subagent is not a teammate.
It has no member entry, and the checks do not apply to it.

When a teammate needs an isolated checkout, assign a git worktree explicitly.
Do not write native team configuration, task files, or mailboxes yourself.
Let Claude manage membership, shared tasks, messages, and shutdown.
When agent teams stop being experimental, remove the variable check and the launcher variable.

## Definition fields

Claude applies the configuration of an agent definition according to its native rules.
A pane teammate and an in-process teammate use the model of the definition, unless the spawn request or another native override takes precedence.
Split-pane teammates inherit the effort of the leader by default. The documented frontmatter effort override applies to in-process teammates.
The configured effort of an agent definition is not proof of its effective runtime effort.
Before you make a stronger claim, check the [native definition rules](https://code.claude.com/docs/en/agent-teams#use-subagent-definitions-for-teammates).
The role boundaries in the agent definitions still apply when Claude does not enforce a frontmatter field in split-pane mode.

## Start one agent at a time

This rule applies to every Agent call that starts a teammate or creates a pane.
Start exactly one new agent in each message.
Never put two such Agent calls in one message.
Never start a second agent before you verify the first agent.
After the Agent call returns, verify the agent in these steps:

1. Read the `backendType` of the member entry of the agent in `~/.claude/teams/<team>/config.json`. To read it, find the member entry by its `name` field in the `members` list.
   - bash: `python3 -I -c 'import json,sys; [print(m.get("backendType")) for m in json.load(open(sys.argv[1]))["members"] if m.get("name")==sys.argv[2]]' ~/.claude/teams/<team>/config.json <name>`
   - PowerShell (not tested on Windows): `((Get-Content "$HOME/.claude/teams/<team>/config.json" -Raw | ConvertFrom-Json).members | Where-Object name -eq '<name>').backendType`
2. The entry of the leader does not show the mode of a teammate. It has `backendType: "in-process"` and `tmuxPaneId: "leader"` in both modes.
3. If no member entry has the name of the new teammate, the launch FAILED. Tell the operator.
4. If `backendType` is `tmux`, read [`_resources/pane.md`](_resources/pane.md) and run its checks.
5. If `backendType` is `in-process`, read [`_resources/in-process.md`](_resources/in-process.md) and run its checks.
6. If `backendType` has another value, the check failed. Stop and start no other agent. Copy the config entry, tell the operator, and wait for the decision of the operator.

Every check of the selected file must pass.
Messages and tasks are not agent starts, and this rule does not limit them. Running agents work in parallel. Only the starts are serial.
Urgency and batches are not exceptions. If the operator names several agents, start them one after another.

## Confirm the protocol load

The first message of the teammate passes when it contains `team-protocol loaded`, in any letter case and at any position.
If you loaded `team-protocol-local` yourself, the line must be `team-protocol loaded +local`.
If the line is missing, or lacks `+local` when you need it, send the teammate one message: "Invoke the `team-protocol` skill now and confirm with that line."
If the next message of the teammate still lacks the line, tell the operator. Wait for the decision of the operator.
A missing line is not a launch failure. The "If a check fails, stop" handling does not apply to it.
