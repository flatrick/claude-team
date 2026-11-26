# A preference of the operator about jq was only in the local memory of the leader

- Date: 2026-11-26
- Claude Code version: 2.1.332 (Claude Code)
- Setup: team `session-6fcd6303`. Leader `team-lead`, preset `team-leader`, pane %0. Teammate `friction-scribe`, preset `friction-scribe`, pane %2.
- Observation: The operator does not want `jq` in committed commands that other machines can run. Several tools named `jq` have different syntax.
  The scribe found this preference only in the local memory of the leader, in `.claude/agent-memory-local/team-leader/`. Git does not track that folder.
  The rules, skills, and presets of the repository, and `AGENTS.md`, do not name `jq`.
  The first assignment of the scribe did not name it either.
  The scribe did not know the preference and wrote `jq` re-derivation commands in two commits of this session.
  The leader accepted the first of these commits. It asked for a change when it reviewed the second one.
- Evidence: the scribe re-derived these facts on 2026-11-26.
  - No instruction in the repository: `rg -n --hidden --glob '!.git/**' -i '\bjq\b' .claude/rules .claude/skills .claude/agents AGENTS.md` prints nothing and exits with code 1.
  - The memory text, in the main checkout: `rg -n -i --hidden --no-ignore '\bjq\b' .claude/agent-memory-local`. It prints lines from `team-leader/feedback_no_jq_in_shipped.md` and `team-leader/MEMORY.md`. The files are only on this machine.
  - The folder is not tracked: `git check-ignore -v .claude/agent-memory-local/team-leader/x` names `.claude/.gitignore`. `git ls-files .claude/agent-memory-local` prints nothing.
  - The two commits: they were on the branch `docs/friction-log` before the autosquash, with the subjects "docs(friction): add team trial entries of 2026-11-26" and "docs(friction): add scribe cd case of 2026-11-26".
    NOT RE-DERIVED (conditions gone — the autosquash folds the later changes into these commits).
  - The assignment and the request for the change: NOT RE-DERIVED (conditions gone — these messages are only in the context and the session transcripts of this machine).
- Cause: verified for the missing delivery: no rule, skill, or preset in the repository gives the preference.
- Effect: The scribe made two fixup commits to replace the `jq` commands.
  An older entry, [the name check of end-teammate](2026-11-15-end-teammate-name-check-false-positive.md), names `jq` as a record of what happened then. The leader decided to keep it.
- Status: open
