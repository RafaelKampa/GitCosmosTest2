# GitCosmos Milestone 5 validation fixture

This repository contains a small code sample for manual testing. It is not an application and has no package dependencies. Do not use this working copy for important work.

## Prepare a common baseline

1. Add this repository to GitCosmos and refresh its state.
2. Stage and commit the fixture file through GitCosmos.
3. Create a branch named m5/merge-left from the baseline. Change the exact M5_BASELINE value in the fixture to M5_LEFT, then stage and commit.
4. Return to the baseline branch. Create m5/merge-right from that same baseline. Change that same value to M5_RIGHT, then stage and commit.

## Merge conflict

1. Check out m5/merge-left in GitCosmos.
2. Merge m5/merge-right into it. The fixture line should conflict.
3. Resolve the conflict in the conflict resolver, mark the file resolved, and choose Continue.
4. Repeat from the two branches and choose Abort instead. Verify the operation is no longer pending.

## Rebase conflict

1. Recreate two branches from a fresh common baseline (or use another fixture file).
2. Change the same anchor on the base branch and the feature branch, committing each change.
3. Rebase the feature branch onto the base branch. Resolve and Continue.
4. Repeat with a fresh pair and Abort.

## Stash and Snapshot

1. Edit the fixture and save a named stash. Confirm the working tree is restored and the entry appears in the sidebar/history.
2. Apply it without dropping; confirm the edit returns and the stash remains.
3. Save a Snapshot; confirm the edit remains in the working tree and the staged/unstaged state is unchanged.
4. To force the untracked restore error, create a new file after the baseline commit, save it in a stash with untracked files selected, recreate the same path with different content, then apply the stash. The Git error should be shown, the apply dialog should close, and the stash should remain.

## Other operations

Use disposable branches to try cherry-pick, revert, reset modes, reword, squash/fixup and drop. Reset Hard, Drop and branch deletion can remove data or history; use only disposable branches. For a Push failure scenario, use a separate local bare remote and a second clone that advances the remote branch; verify Commit and Push preserves the local commit and does not create a duplicate or retry automatically.

Record Pass/Fail for each scenario in your own checklist. GitCosmos does not commit, push or create branches while preparing this fixture.