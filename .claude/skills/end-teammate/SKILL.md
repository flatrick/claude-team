---
name: end-teammate
description: Leader only. Invoke just before sending a shutdown_request to a teammate. Covers the request, the verification, and the expected rejected attempts.
---

Invoke the skill `end-teammate-local`. If the tool says `Unknown skill`, continue.

# End a teammate

psmux can behave differently from tmux and give no error. Judge a shutdown by the checks in steps 6 and 7, never by the exit code of a multiplexer command.

1. Shut a teammate down only when its assignment is done, or when the operator asks for it.
2. Read the `backendType` of the member entry of the teammate before the request. The entry disappears after the shutdown. To read it, find the member entry by its `name` field in the `members` list.
   - bash: `python3 -I -c 'import json,sys; [print(m.get("backendType")) for m in json.load(open(sys.argv[1]))["members"] if m.get("name")==sys.argv[2]]' ~/.claude/teams/<team>/config.json <name>`
   - PowerShell (not tested on Windows): `((Get-Content "$HOME/.claude/teams/<team>/config.json" -Raw | ConvertFrom-Json).members | Where-Object name -eq '<name>').backendType`
   - The entry of the leader does not show the mode of a teammate. It has `backendType: "in-process"` and `tmuxPaneId: "leader"` in both modes.
   - The value `tmux` selects [`_resources/pane.md`](_resources/pane.md). The value `in-process` selects [`_resources/in-process.md`](_resources/in-process.md). With another value, or with no entry, tell the operator and stop.
3. Call `SendMessage` with `to` set to the teammate name. Set `message` to a JSON OBJECT, not a string: `{"type": "shutdown_request", "reason": "<short reason>"}`.
4. The `team-protocol` skill, which you loaded at startup, gives the object form and the rejection text for a string. Use the object form.
5. If the first call is rejected, read the error. Do not send the same call again.
6. Read the file that step 2 selected, and run its checks.
7. Wait for the shutdown to finish. No entry in the `members` list of `~/.claude/teams/<team>/config.json` has the name. This change happens within about 25 seconds after the request. Check only the member names. The `prompt` field of a different member can contain the name.
   - bash: `timeout 40 bash -c 'until python3 -I -c "import json,sys; sys.exit(sys.argv[2] in [m.get(\"name\") for m in json.load(open(sys.argv[1]))[\"members\"]])" "$0" "$1"; do sleep 1; done' ~/.claude/teams/<team>/config.json <name>`. Exit code 0 confirms that the name is gone. Any other exit code does not confirm it. A bare foreground `sleep` is blocked.
   - PowerShell (not tested on Windows): `$end = (Get-Date).AddSeconds(40); do { try { $names = (Get-Content "$HOME/.claude/teams/<team>/config.json" -Raw -ErrorAction Stop | ConvertFrom-Json -ErrorAction Stop).members.name; $gone = [bool]$names -and $names -notcontains '<name>' } catch { $gone = $false }; if (-not $gone) { Start-Sleep -Seconds 1 } } until ($gone -or (Get-Date) -ge $end); $gone`. The output `True` confirms that the name is gone. The output `False` does not confirm it. Any other result does not confirm it.
8. A failed response from the teammate is not proof that the teammate survives. Always run the checks in steps 6 and 7.
9. Never use `TaskStop` first. Use it only if the teammate does not exit after the request. For a pane teammate, follow the pane steps first.

A teammate often sends the `shutdown_response` as a JSON string one or more times before the object form succeeds.
These rejected attempts are expected, and they are not an error.
The leader takes no action for them. The leader runs the checks in steps 6 and 7, and judges the shutdown only by those checks.
