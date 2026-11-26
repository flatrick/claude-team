# The leader started teammates without a new start-teammate call

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Leader `team-lead`, preset `team-leader`, pane %0.
- Observation:
  - The definition of `team-leader` says: "Invoke the `start-teammate` skill just before each Agent call that starts a teammate."
  - Before the start of `impl-release-tag`, the leader called the skill at 19:42:51 UTC.
    The harness added: "Skill /start-teammate is already loaded above; instructions unchanged."
  - Before the start of `verify-release-tag` (pane %4) at 20:02:10, the leader did not call the skill again. It went to the Agent call.
  - The scribe also found this: before the start of `friction-scribe` at 19:39:00, the leader did not call the skill again.
    The last call before it was at 19:36:12, before the start of `req-release-tag`. The "already loaded" text came later, at 19:42:51.
  - After the start of `verify-release-tag`, the leader checked the pane list, the member entry, and the inbox file.
    The output shows pane %4, one member entry with %4, and an inbox file that holds `[]`.
  - The team lead says that all three checks of the skill passed.
- Evidence: the scribe re-derived the calls and the check output from the leader transcript. The transcript is only on the machine of this session.
  `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/6fcd6303-d622-45e9-8cab-7e1fa9435a61.jsonl`
  - The calls of the skill and the Agent calls: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b["name"], b["input"].get("skill") or b["input"].get("name")) for r in R if r.get("type")=="assistant" and r["timestamp"]<"2026-11-26T20:02:15" for b in r["message"]["content"] if b["type"]=="tool_use" and (b["name"]=="Agent" or (b["name"]=="Skill" and b["input"]["skill"].startswith("start-teammate")))]' "$F"`.
  - The "already loaded" text: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], r["message"]["content"]) for r in R if r.get("type")=="user" and isinstance(r["message"]["content"], str) and r["message"]["content"].startswith("Skill /start-teammate is already loaded")]' "$F"`.
  - The check output: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b["content"]) for r in R if r.get("type")=="user" and "2026-11-26T20:02:14"<r["timestamp"]<"2026-11-26T20:02:15" and isinstance(r["message"]["content"], list) for b in r["message"]["content"] if b["type"]=="tool_result"]' "$F"`.
  - The rule: `rg -n 'start-teammate' .claude/agents/team-leader.md`.
  - The result of the third check: NOT RE-DERIVED (second-hand — the team lead; the check also needs a first message or a `ListAgents` row, which these commands do not show).
- Cause: inferred, not verified. The team lead infers that the harness answer made a second call look useless.
  This does not explain the start of `friction-scribe`: the leader skipped the call before it saw that answer in this session.
  No other cause is verified.
- Effect: none this time. The leader still checked the new teammate.
- Open questions: Does the leader need the new call, if the harness does not add the text of the skill again?
- Status: open
