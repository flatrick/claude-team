# Auto mode gave no verdict for two Bash calls after a cd moved the shell

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `verify-release-tag`, preset `requirements-standard`, pane %4, worktree `.worktrees/release-tag-untracked`.
- Observation:
  - At 20:02:20 to 20:02:22 UTC, the teammate sent four Bash calls in one batch. Each call began with `cd <worktree> &&`.
    The input that the transcript records for these four calls does not show this leading `cd`. The field `wireToolInputs` shows it.
  - The first two calls ran. The second one also ran `cd openspec/changes/release-tag-untracked` after its leading `cd`.
  - The harness gave no result for the third and the fourth call. Both only read: `git diff` and `cat`, and `cat` and `ls`.
  - The error says: "The server-side auto mode classifier gave no verdict for Bash: auto mode reviewed this call without its leading cd, and the shell has moved since, so the review does not cover what would run. This is not a judgment that the action is unsafe."
    It also tells the session to send the call once more with exactly the same input.
    The reason code is `classifier:auto-mode:unavailable`.
  - After these results, the harness reported `openspec/changes/release-tag-untracked` as the primary working directory.
  - At 20:02:27 and 20:02:28, the teammate sent both calls again with the same input. Both ran.
    The harness then reported the worktree as the primary working directory.
  - The teammate reported the friction at 20:02:36.
- Evidence: the scribe re-derived these facts from the transcript of the teammate. The transcript is only on the machine of this session.
  `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/7daa8827-017e-45e7-ac41-7c9f57358598.jsonl`
  - The calls with their leading `cd`: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; W="2026-11-26T20:02:19", "2026-11-26T20:02:30"; [print(r["timestamp"], r["requestId"][-6:], b["id"][-6:], r["wireToolInputs"][b["id"]]["command"]) for r in R if r.get("type")=="assistant" and W[0]<r["timestamp"]<W[1] for b in r["message"]["content"] if b["type"]=="tool_use" and b["name"]=="Bash"]' "$F"`.
  - The results: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; W="2026-11-26T20:02:19", "2026-11-26T20:02:30"; [print(r["timestamp"], b["tool_use_id"][-6:], b.get("is_error"), (r.get("permissionDecision") or {}).get("reasonCode"), str(b["content"])[:330] if b.get("is_error") else "") for r in R if r.get("type")=="user" and W[0]<r["timestamp"]<W[1] and isinstance(r["message"]["content"], list) for b in r["message"]["content"] if b["type"]=="tool_result"]' "$F"`.
  - The directory reports and the user-silence notice: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; W="2026-11-26T20:02:19", "2026-11-26T20:02:30"; [print(r["timestamp"], r["attachment"]["type"], r["attachment"].get("text") or r["attachment"]["snapshot"]["workingDirectory"]) for r in R if (r.get("attachment") or {}).get("type") in ("environment","silent_turn_reminder") and "2026-11-26T20:02:10"<r["timestamp"]<W[1]]' "$F"`.
- Cause: inferred, not verified. The error text names a leading `cd` and a shell that moved.
  We infer that the `cd` in the second call moved the shell before the review of the third and fourth calls was used. No probe tested this.
- Effect: two calls did not run at first. The teammate needed one retry for each.
- Related: [the entry about cd into a worktree](2026-11-14-leader-cd-into-worktree-left-shell-there.md). That entry is about the directory move. This entry is about the missing verdict.
- Status: open
