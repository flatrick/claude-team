# A Read in a worktree delivered rule files from two checkouts

- Old ID: F-006
- Date: 2026-11-08
- Observation: A session started in the main checkout. It then read two files in a worktree.
  The two Reads delivered the unscoped rules a second time, from the worktree copies.
  They also delivered rule copies from the worktree and from the main checkout.
  The main copies included a rule that the branch deleted (`dotnet/build-parallelism.md`).
- Evidence: a reviewer saw the deliveries in its own context. It had read `tests/ClaudeTeam.Tests/ClaudeTeam.Tests.csproj` and `src/ClaudeTeam/PeerRule.cs` in the worktree `.worktrees/dotnet-workflow-delivery`. It also recorded that the main `named-arguments.md` did not arrive.
  NOT RE-DERIVED (second-hand — the reviewer saw this, not the scribe).
  A later result for the cause: https://github.com/flatrick/claude-team/issues/16#issuecomment-7174314489
- Effect: A teammate sees the old main rule text next to the new worktree text.
  Rule edits of a branch do not govern sessions that started in main until the branch merges and the session restarts.
  The always-loaded rules cost double in a worktree.
- Not isolated: the reviewer did not find out which Read caused which delivery. A probe must read one file at a time.
- Cause: not verified.
- Status: open.

## Case 2026-11-25: the cause of the double load

- Date: 2026-11-25
- Cause: verified (Claude Code 2.1.332, Read trigger).
- Summary:
  A session loads its start instructions from its start folder, and a Read in `.worktrees/<slug>/` adds the rules of that worktree.
  A `paths:` entry that ends in `/**` matches at any depth, so such main rules also load for worktree files.
- Details and limits: https://github.com/flatrick/claude-team/issues/16#issuecomment-7174314489
- Write trigger, not covered by this cause: a Write by `friction-scribe` in its worktree also delivered worktree rules. NOT RE-DERIVED (conditions gone — the delivery was only in the context of the scribe).

## Case 2026-11-26: a double load with no Read call

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `req-release-tag`, preset `requirements-standard`, pane %1. It started in the main checkout. Its assigned worktree was `.worktrees/release-tag-untracked`.
- Observation:
  - The first Bash call of the teammate started with `cd` into the worktree.
    Right after that call, the harness reported the worktree as the primary working directory. It added "Do NOT `cd` to the original repository root".
  - The teammate then sent two more Bash calls. The first one ran `cat scripts/release.cs`, among other commands.
  - After these two calls, the harness attached rule files. These were the rules without a `paths:` filter, from the worktree.
    They also included `cross-platform-tooling.md` two times: one copy from the worktree, and one from the main checkout.
    That rule has the filter `paths: "scripts/**"`.
  - The teammate had made no Read call before these attachments.
- The report of the teammate: the harness changed the directory and loaded the worktree rules again, so the same rules were in its context two times.
  The transcript confirms both. It does not show that the change of directory caused the load.
  No rule file arrived between the first call and the next two calls.
- Evidence: the scribe re-derived the order of these events from the session transcript of the teammate. The transcript is only on the machine of this session.
  `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/304f2b94-72da-4b95-a098-0c26c436ecf0.jsonl`
  - The directory change: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], ";".join(re.findall(r"Primary working directory: [^\\\"]+", json.dumps(r, ensure_ascii=False)))) for r in R if (r.get("attachment") or {}).get("type")=="environment"]' "$F"`.
  - The rule files: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], r["attachment"]["path"]) for r in R if (r.get("attachment") or {}).get("type")=="nested_memory"]' "$F"`.
  - The calls: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b["name"], b["input"].get("command") or b["input"].get("file_path") or "") for r in R if r.get("type")=="assistant" for b in r["message"]["content"] if b.get("type")=="tool_use"]' "$F"`.
  - The filter: `rg -n -A2 '^paths:' .claude/rules/cross-platform-tooling.md`.
- Cause: inferred, not verified. The pattern agrees with the cause in the case of 2026-11-25, but here the trigger is not a Read.
  We infer that the Bash `cat` of a file in the worktree triggered the load. No probe ran one command at a time.
- Effect: The teammate had the same rules two times in its context.
- Related: the move of the primary working directory after `cd` is in [the entry about cd into a worktree](2026-11-14-leader-cd-into-worktree-left-shell-there.md).
  The teammate used `cd` into its own assigned worktree.

## Case 2026-11-26 (second): a Read in the worktree of an implementer

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `impl-release-tag`, preset `implementer-standard`, pane %3, worktree `.worktrees/release-tag-untracked`.
- The report of the teammate: its context held the main-checkout rules at spawn.
  Its first Read of a worktree file, `tests/ClaudeTeam.Tests/ProgramProcessTests.cs`, added the worktree copies of the rules.
  `development.md` and `testing-discipline.md` arrived two times, once from the worktree and once from the main checkout.
- Observation: the transcript confirms the report.
  - At the start, the context held rules of the main checkout.
  - 19:43:12 UTC: the first Bash call started with `cd` into the worktree. At 19:43:13, the harness reported the worktree as the primary working directory.
  - 19:43:14 to 19:43:16: three more Bash calls ran. The last one ran `cat scripts/release.cs` and `cat` on files under `tests/` and `.claude/rules/`.
  - No rule file arrived after these four Bash calls and before the Read.
  - 19:43:18: the Read call. At 19:43:19, the rule files arrived.
  - These were the rules without a `paths:` filter, and `development.md`, `testing-discipline.md`, and `test-temp-paths.md`, from the worktree.
    `development.md` and `testing-discipline.md` also arrived from the main checkout.
  - `test-temp-paths.md` did not arrive from the main checkout. Its filter is `tests/**/*.cs`, which does not end in `/**`.
- Correction: the team lead understood that no `cd` came before this Read. A `cd` did come before it. The rules did not arrive until the Read.
- Effect on the earlier case of 2026-11-26: that case infers that a Bash `cat` triggered the load.
  Here, a Bash command with `cat scripts/release.cs` did not trigger a load. This is evidence against that inference.
  The trigger of the earlier case is still not known.
- Evidence: the scribe re-derived these events from the session transcript of the teammate. The transcript is only on the machine of this session.
  `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/86b94571-e52f-4f2a-a382-43d2785cc12e.jsonl`
  - The rules at the start: `grep -m1 '"type":"instructions"' "$F" | grep -oE '/home/[^ "\\]*\.claude/rules/[^ "\\:]*\.md' | sort -u`.
  - The directory change and the rule files: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], r["attachment"]["type"], r["attachment"].get("path") or r["attachment"]["snapshot"]["workingDirectory"]) for r in R if (r.get("attachment") or {}).get("type") in ("environment","nested_memory") and r["timestamp"]<"2026-11-26T19:43:20"]' "$F"`.
  - The calls and the report of the teammate: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b["name"], b["input"].get("command") or b["input"].get("file_path") or b["input"].get("message") or "") for r in R if r.get("type")=="assistant" and r["timestamp"]<"2026-11-26T19:43:24" for b in r["message"]["content"] if b.get("type")=="tool_use"]' "$F"`.
  - The filters: `rg -n -A3 '^paths:' .claude/rules/development.md .claude/rules/testing-discipline.md .claude/rules/test-temp-paths.md`.
- Cause: this case agrees with the verified cause in the case of 2026-11-25 (a Read in a worktree, and `/**` filters that match at any depth). No new probe ran.
- Effect: The teammate named two effects: the cost in context, and a risk of conflict if the copies differ on a branch.
  The scribe did not measure the cost. The scribe did not compare the copies.
- Positive note for the trial: the teammate sent this report at 19:43:22, about 4 seconds after the load, and not only in its final report.

## Case 2026-11-26 (third): a Read in the worktree of a verifier

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Teammate `verify-release-tag`, preset `requirements-standard`, pane %4, worktree `.worktrees/release-tag-untracked`.
- Observation:
  - At the start, the context held the rules of the main checkout.
  - The teammate used `cd` into the worktree in Bash calls. It read files there with `cat`. These included `scripts/release.cs` and files under `.claude/rules/`.
    No rule file arrived after these calls.
  - At 20:03:26 UTC, it made one Read call for 8 lines of `design.md` of the change, from line 72. This was its first Read.
    Directly after it, the rules without a `paths:` filter arrived from the worktree.
  - No second copy of a rule with a `paths:` filter arrived.
- This is the third teammate of this team with a report of the double load, after `req-release-tag` and `impl-release-tag`.
  For `impl-release-tag` and this teammate, the load came directly after a Read.
  `req-release-tag` made no Read before its load.
- Effect on the first case of 2026-11-26: this is more evidence against the inferred Bash `cat` trigger. The trigger of that case is still not known.
- Evidence: the scribe re-derived these events from the transcript of the teammate. The transcript is only on the machine of this session.
  `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/7daa8827-017e-45e7-ac41-7c9f57358598.jsonl`
  - The rule files and the user-silence notices: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], a.get("type"), a.get("path") or "") for r in R for a in [r.get("attachment") or {}] if a.get("type") in ("nested_memory","silent_turn_reminder") and r["timestamp"]<"2026-11-26T20:03:30"]' "$F"`.
  - The calls and the plain text: `python3 -I -c 'import json,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b.get("name") or b.get("text"), json.dumps(b.get("input") or "")) for r in R if r.get("type")=="assistant" and r["timestamp"]<"2026-11-26T20:03:30" for b in r["message"]["content"] if b["type"] in ("tool_use","text")]' "$F"`.
  - The rules at the start: `grep -m1 '"type":"instructions"' "$F" | grep -c '/claude-team/\.claude/rules/'` prints `1`: the start record names rules of the main checkout.
- Cause: this case agrees with the verified cause in the case of 2026-11-25. No new probe ran.
- Effect: the teammate had the rules without a `paths:` filter two times in its context.
