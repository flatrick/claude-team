# The final report of a teammate reached the leader two times

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `impl-release-tag`, preset `implementer-standard`, pane %3.
- Observation:
  - The skill `team-protocol` says: "The final message of the worker is the report to the leader." It also says: "The worker does not send the same report in a separate message."
  - The team context says that plain text from a teammate is not visible to others.
  - At 19:45:48 UTC, `impl-release-tag` sent a summary of its report with `SendMessage`. At 19:45:51, it ended with a plain-text summary of the same work.
  - The leader got an `idle_notification` with the timestamp `2026-11-26T19:45:51.639Z`. Its `result` field held the final plain text.
    Thus this plain text reached the leader.
  - The team lead says that it got both reports.
  - The scribe did the same: it sent reports with `SendMessage` and then ended with plain text.
    The leader transcript holds idle notices from `friction-scribe` with a `result` field.
  - `impl-release-tag` read the team context as "plain text from a teammate is not visible", and thus used `SendMessage` (second-hand — `impl-release-tag`).
- Evidence: The transcripts are only on the machine of this session. They are in `~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/`.
  - The skill text: `rg -n 'final message of the worker|separate message' .claude/skills/team-protocol/SKILL.md`.
  - For `impl-release-tag`, set `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/86b94571-e52f-4f2a-a382-43d2785cc12e.jsonl`.
    - The two reports: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b.get("name") or "text", b.get("text") or b["input"].get("message")) for r in R if r.get("type")=="assistant" and "2026-11-26T19:45:46"<r["timestamp"]<"2026-11-26T19:45:53" for b in r["message"]["content"] if b["type"] in ("text","tool_use")]' "$F"`.
    - The team context: `grep -m1 -o 'Just writing a response in text is not visible to others on your team' "$F"`.
  - For the leader, set `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/6fcd6303-d622-45e9-8cab-7e1fa9435a61.jsonl`.
    - The idle notice of `impl-release-tag`: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], m[:200]) for r in R if r.get("type")=="user" and isinstance(r["message"]["content"], str) for m in re.findall(r"\{\"type\":\"idle_notification\",\"from\":\"impl-release-tag\",\"timestamp\":\"2026-11-26T19:45:51\.639Z\".*", r["message"]["content"])]' "$F"`.
    - The idle notices of the scribe: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], m[:200]) for r in R if r.get("type")=="user" and isinstance(r["message"]["content"], str) and r["timestamp"]<"2026-11-26T19:48:00" for m in re.findall(r"\{\"type\":\"idle_notification\",\"from\":\"friction-scribe\".*", r["message"]["content"]) if "\"result\"" in m]' "$F"`.
  - That the leader read both reports: NOT RE-DERIVED (second-hand — the team lead).
- Cause: inferred, not verified. The skill uses "final message" and "separate message", and does not name the channel.
  The team context points to `SendMessage`. We infer that a teammate cannot tell which channel the skill means. No probe tested this.
- Not isolated: The scribe saw idle notices with a `result` field only in this session. It did not test if each idle notice holds the final plain text.
- Effect: The leader got duplicate reports. A teammate cannot tell which channel the protocol means.
- Status: open
