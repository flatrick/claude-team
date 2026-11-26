# A check command left the shell in a worktree

- Date: 2026-11-14
- Claude Code version: 2.1.325 (Claude Code)
- Setup: team `session-405f32d2`, teammate `team-lead`, preset `team-leader`. The session started in the main checkout `/home/flatrick/src/github/flatrick/claude-team`.
- Observation: The leader checked the diff of a teammate. It ran one Bash command that started with `cd /home/flatrick/src/github/flatrick/claude-team/.worktrees/review-fixes && git diff --stat && ...`.
  The shell working directory stayed in the worktree after the command.
  The harness then reported "Primary working directory: .../.worktrees/review-fixes".
  The leader ran `cd` back to the main checkout in the next call.
  No write went to the wrong checkout.
  This is the trap that [worktree-workflow.md](../.claude/rules/worktree-workflow.md) names in "Do not `cd` to the repo root for read-only surveys". Here the direction is from main to a worktree.
  The rule says to use `git -C <worktree>`, an absolute path, or a subshell. The leader did not apply it.
- Evidence: NOT RE-DERIVED (conditions gone — the shell state of that call is only in the session transcript of the leader).
  To re-create it, run `cd <worktree> && git diff --stat` in the Bash tool of the leader. Then check the working directory that the harness reports for the next call.
  The rule text: `rg -n 'Do not .cd. to the repo root' .claude/rules/worktree-workflow.md`.
  The team lead reported this observation. The scribe did not observe the call.
- Cause: verified (by the team lead, not re-derived by the scribe) — the leader used `cd` in place of `git -C` or a subshell.
- Effect: None this time. A build or an edit in the next call, without a `cd` back, could have targeted the wrong checkout. The same call could also have reported a clean result for the wrong tree.
- Open questions: The rule names the main checkout as the wrong place. It does not name the opposite direction. Decide if the rule text needs to cover both directions.
- Case 2 (2026-11-14): the scribe, preset `friction-scribe`, worktree `.worktrees/friction-log`.
  To read a spec in the worktree `.worktrees/multiplexer-launch-checks`, the scribe ran one Bash command that started with `cd .../.worktrees/multiplexer-launch-checks && sed ... && git log ...`.
  The next call started in that worktree. The harness reported "Primary working directory: .../.worktrees/multiplexer-launch-checks".
  The scribe ran `cd` back to `.worktrees/friction-log` in the next call. No write went to the other worktree.
  The scribe had loaded the rule `worktree-workflow.md`. The rule was in context and the scribe did not apply it.
  The file name keeps the word "leader", because the file name is the ID of the entry. The entry now covers a teammate too.
  Re-derive the rule text: `rg -n 'Do not .cd. to the repo root' .claude/rules/worktree-workflow.md`.
  The scribe observed this case itself. The harness text is in the transcript of the scribe only: NOT RE-DERIVED (conditions gone — the shell state of that call). Re-create it with `cd <other-worktree> && pwd`.
- Case 3 (2026-11-26, Claude Code 2.1.332 in the scribe session): team `session-781049cc`. The leader `claude-team` (preset `team-leader`) started in the main checkout. The case has two calls.
  - Call A: to read the friction notes, the leader ran a Bash command that started with `cd /home/flatrick/src/github/flatrick/claude-team/friction && ...`.
    The harness then reported "Primary working directory: .../claude-team/friction".
    The next call ran `cd` back to the repository root.
  - Call B: to read the artifacts of the change `teammate-state-text`, the leader ran a command that started with `cd .../.worktrees/teammate-state-text/openspec/changes/teammate-state-text && find ... && cat ...`.
    The harness reported the worktree as the primary working directory.
    It added the note "This is a git worktree ... Do NOT cd to the original repository root".
    The leader ran `cd` back to the main checkout in the next call. No write and no build ran between the two calls.
  - The rule `worktree-workflow.md` was in the context of the leader for both calls. It has no `paths:` filter.
  - The harness note in call B tells the session not to go back to the original repository root. The scope of this leader is the main checkout. Thus the note disagrees with the scope of the leader.
  - Evidence: NOT RE-DERIVED (second-hand — the team lead observed both calls, not the scribe; the shell state of those calls is gone, and the proof is only in the transcript of the leader).
    The missing filter: `rg -n '^paths:' .claude/rules/worktree-workflow.md` finds nothing.
  - A related observation of the scribe, from the same day: its first Bash command started with `cd` into its assigned worktree `.worktrees/friction-log`.
    Later, the harness reported that worktree as the primary working directory, with a note that says "Do NOT `cd` to the original repository root".
    The scribe was assigned to that worktree, so this had no risk.
    NOT RE-DERIVED (conditions gone — the harness text is only in the transcript of the scribe).
  - Cause: not verified for the harness note. For the move of the shell, the leader used `cd` and not `git -C`, an absolute path, or a subshell (second-hand).
  - Effect: none this time. The risk is the same as in the earlier cases.
- Case 4 (2026-11-26, Claude Code 2.1.332): team `session-6fcd6303`, teammate `friction-scribe`, preset `friction-scribe`, pane %2. The session started in the main checkout. Its assigned worktree was `.worktrees/friction-log`.
  - 19:39:21 UTC: a Bash command of the scribe ran `cd $R/.worktrees/friction-log`. The `cd` was not at the start of the command.
    The harness then reported the worktree as the primary working directory, with a note that says "Do NOT `cd` to the original repository root".
  - 19:39:25: the next command ran `cd` into a folder under `~/.claude/projects/`, to read session transcripts.
    The tool result said "Shell cwd was reset to /home/flatrick/src/github/flatrick/claude-team".
    The harness then reported the main checkout as the primary working directory again.
    Thus the shell did not return to the assigned worktree.
  - 19:39:33 and 19:39:40: two more commands with the same `cd` got the same reset text.
  - 19:39:56: a later command ran `cd` into the worktree, and the harness reported the worktree again.
  - The scribe did not apply [worktree-workflow.md](../.claude/rules/worktree-workflow.md), which was in its context. The rule says to use `git -C`, an absolute path, or a subshell.
  - Evidence: the scribe observed this case itself and re-derived it from its session transcript. The transcript is only on the machine of this session.
    `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/74736566-ffb8-4a96-b1b1-6b1162516f61.jsonl`
    Each command reads only records before 19:40:00, because later calls quote the same texts.
    - The directory reports: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], ";".join(re.findall(r"Primary working directory: [^\\\"]+", json.dumps(r, ensure_ascii=False)))) for r in R if (r.get("attachment") or {}).get("type")=="environment" and r["timestamp"]<"2026-11-26T19:40:00"]' "$F"`.
    - The `cd` in each command: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], " ".join(re.findall(r"(?:^|\n|; )cd [^ \n;&]+", b["input"]["command"]))) for r in R if r.get("type")=="assistant" and r["timestamp"]<"2026-11-26T19:40:00" for b in r["message"]["content"] if b.get("type")=="tool_use" and b.get("name")=="Bash"]' "$F"`.
    - The reset text: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], m) for r in R if r.get("type")=="user" and r["timestamp"]<"2026-11-26T19:40:00" and isinstance(r["message"]["content"], list) for b in r["message"]["content"] if b.get("type")=="tool_result" for m in re.findall(r"Shell cwd was reset to [^\\\"]+", b["content"] if isinstance(b["content"], str) else json.dumps(b["content"], ensure_ascii=False))]' "$F"`.
  - Cause: the scribe used `cd` (verified by the commands above). Not verified: why the harness reset the shell. We infer that the target folder is outside the directories that the session can work in. The Bash tool description says that the shell then returns to the start folder.
  - Effect: none this time. The scribe made no write while the shell was in the main checkout.
- Case 5 (2026-11-26, Claude Code 2.1.332): team `session-6fcd6303`. The leader `team-lead`, preset `team-leader`, pane %0, started in the main checkout.
  - 19:46:05 UTC: for a read-only survey, the leader ran a Bash command that started with `cd .../.worktrees/release-tag-untracked && git status --short && git diff --stat && sed ...`.
    The harness then reported the worktree as the primary working directory.
  - 19:46:08: the leader ran `cd` back to the main checkout. At 19:46:09, the harness reported the main checkout again.
  - The harness texts "This is a git worktree", "Do NOT `cd` to the original repository root", and "The primary working directory is no longer a git worktree": NOT RE-DERIVED (second-hand — the team lead; the command below shows the directories, not these texts).
  - The scope of this leader is the whole repository. Thus it must go back to the main checkout, and the text "Do NOT `cd` to the original repository root" conflicts with that scope.
  - [worktree-workflow.md](../.claude/rules/worktree-workflow.md) says to use `git -C <worktree>` for read-only surveys. The leader did not do this (the team lead says this too).
  - Evidence: the scribe re-derived the two calls and the two directory changes from the leader transcript. The transcripts are only on the machine of this session. They are in `~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/`.
    `F=~/.claude/projects/-home-flatrick-src-github-flatrick-claude-team/6fcd6303-d622-45e9-8cab-7e1fa9435a61.jsonl`
    - The calls: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], b["input"]["command"].split(" && git")[0]) for r in R if r.get("type")=="assistant" and "2026-11-26T19:46:00"<r["timestamp"]<"2026-11-26T19:46:10" for b in r["message"]["content"] if b["type"]=="tool_use" and b["name"]=="Bash"]' "$F"`.
    - The directories: `python3 -I -c 'import json,re,sys; R=[json.loads(l) for l in open(sys.argv[1], encoding="utf-8")]; [print(r["timestamp"], r["attachment"]["snapshot"]["workingDirectory"]) for r in R if (r.get("attachment") or {}).get("type")=="environment" and "2026-11-26T19:46:00"<r["timestamp"]<"2026-11-26T19:46:10"]' "$F"`.
    - No write occurred while the shell was in the worktree: NOT RE-DERIVED (second-hand — the team lead).
  - Cause: verified for the move: the command used `cd`. Not verified for the harness texts.
  - Effect: none this time.
- Status: open
