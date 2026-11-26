# A teammate held its friction reports until the final message

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`, team trial of recent friction fixes. Teammate `req-release-tag`, preset `requirements-standard`, pane %1, OpenSpec change `release-tag-untracked`.
- Observation: The assignment said "Report every friction point to the team lead at once, with evidence".
  The teammate sent three friction points only in its final message.
  Its own words: "I report these late: I did not send each one when I saw it".
  It sent an earlier message, a question for the operator, that held none of the three points.
- Timeline (UTC, 2026-11-26):
  - 19:36:34: the first Bash call of the teammate ran `openspec --version`, among other commands.
  - 19:36:35: the harness changed the primary working directory of the teammate (see [the double load of rules](2026-11-08-read-in-worktree-dual-rules.md)).
  - 19:36:58: the teammate sent the question for the operator.
  - 19:38:36: the teammate sent the final message with the three points.
- Evidence: the scribe re-derived the assignment text, the messages, and the times from the session transcript of the teammate.
  The transcript is only on the machine of this session.
  `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/304f2b94-72da-4b95-a098-0c26c436ecf0.jsonl`
  - The assignment text: `rg -o 'Report every friction point to the team lead at once, with evidence' $F`.
  - The messages: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b["input"]["message"]) for r in R if r.get("type")=="assistant" for b in r["message"]["content"] if b.get("type")=="tool_use" and b.get("name")=="SendMessage"]' "$F"`.
- Cause: not verified. The teammate gave no reason.
- Effect: The leader could not act on the three points during the work (second-hand — the team lead).
  NOT RE-DERIVED (second-hand — the team lead gave this effect; no command shows what the leader could have done).
- Status: open
