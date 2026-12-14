# Pane steps for a shutdown

Use these steps when `backendType` of the member entry was `tmux`.
The pane must be absent from the pane list. This change happens within about 25 seconds after the request.

- tmux: `tmux list-panes -a -F '#{pane_id} #{pane_title}'`
- psmux: `psmux list-panes -a -F '#{pane_id} #{pane_title}'` (not tested on Windows)

Before `TaskStop`, capture the pane of the teammate, as the pane steps of `start-teammate` say.
