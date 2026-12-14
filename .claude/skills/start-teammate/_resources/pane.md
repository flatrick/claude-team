# Pane steps for a started teammate

Use these steps when `backendType` of the member entry is `tmux`.
After the Agent call returns, every check must pass:

1. List the panes. The pane id in the `tmuxPaneId` of the member entry of the agent must exist in the output.
   - tmux: `tmux list-panes -a -F '#{pane_id} #{pane_title}'`
   - psmux: `psmux list-panes -a -F '#{pane_id} #{pane_title}'` (not tested on Windows)
2. The member entry of the agent must have a `tmuxPaneId` equal to that pane id. No other member entry can have the same `tmuxPaneId`.
3. The agent must be active. Either it sent a first message or progress report, or `ListAgents` lists it and its file under `inboxes/` is `[]`.

If the multiplexer is not available in the shell, say so and use checks 2 and 3 only.
If a check fails, stop. Do not start another agent. Do not use `TaskStop` yet.
First, capture evidence: capture the pane and copy the config entry.

- tmux: `tmux capture-pane -p -t <pane id>`
- psmux: `psmux capture-pane -p -t <pane id>` (not tested on Windows)

Tell the operator. Wait for the decision of the operator.
Before `TaskStop` on an agent, capture its pane in the same way.
Check that no other agent has the same pane id. A stop can close the pane of another agent.
