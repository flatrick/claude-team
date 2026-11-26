# Proposal

## Why

The `tag` mode of `scripts/release.cs` refuses a working tree that is not clean.
If only untracked files block it, the message says "uncommitted changes", so the operator does not see the real cause.
`friction/2026-11-08-tag-refused-untracked-vscode.md` records such a case: an untracked `.vscode/` folder blocked a release tag.

## What Changes

- If only untracked files make the working tree not clean, `tag` prints a message that names untracked files as the cause.
- In each other case of a working tree that is not clean, `tag` prints the same message as before.
- The clean-tree requirement does not change. Untracked files still block the tag, and the exit code stays 1.
  The operator decided to change only the message.

Out of scope:

- A change to the files or states that block `tag`.
- The `prepare` mode. It has a message with the same text, and this change does not edit it.
- The messages of `scripts/install-tool.cs` about uncommitted changes.
- A change to `README.md`. It does not quote the message.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `tooling/release/tag` (`openspec/specs/tooling/release/tag/spec.md`): adds requirements for the message when the working tree is not clean.

## Impact

- `scripts/release.cs` (`RunTag`).
- A new test file, `tests/ClaudeTeam.Tests/ReleaseScriptTests.cs`.
