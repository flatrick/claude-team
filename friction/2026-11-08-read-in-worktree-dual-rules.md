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
