---
name: workflow-end
description: Close stage of a piece of work. Resolves what is left open, moves what outlives the work into the project documents, and removes or archives the item folder in one closing commit on the item's branch. Use once execution has nothing left to run. When the moment fits, suggest it and ask before running it.
argument-hint: <item name>
---

# Workflow End

Close an item: leave nothing open in its tracker, carry what is still true into the project documents, and take its folder out of active work, so the item's branch is ready for the developer's merge request.

**Input:** an item folder in `$ACTIVE_WORK_ROOT` holding the tracker. Without one, there is nothing to close: say so and stop.
**Output:** one closing commit on the item's branch holding the document updates and the folder's removal or archive. It never merges, never writes to the default branch and never writes the merge request description.

Close is the item's last gate. Each thing it moves, deletes or leaves open is proposed and acted on only with the developer's answer.

## Parameters

Resolve before anything else.

- **`$WORKFLOW_POLICY`**: read it and, of the files it links, only the tracker's format and states. Its Roles section resolves the levels, the documents, the project documents and the rules this skill invokes. The version-control rule governs the branch and the commit; the project already loads it, so follow it without re-reading.
- **`$ACTIVE_WORK_ROOT`** and **`$BACKLOG_ROOT`**: the active-work and proposed-work locations, with the defaults the policy states.
- **The item folder**: `$ACTIVE_WORK_ROOT/<item>`. If no item is given and only one folder is active, propose it; otherwise ask.
- **The branch**: the item's branch must be the current branch. If it is not, stop and ask.
- **Usage budget**: ask, as one multiple-choice question, whether what remains covers this whole stage. If it does not, stop before writing anything.

Close runs in the main conversation: every step ends in a developer decision.

## 1. Check the tracker

Open the tracker and nothing else.

- An entry in `in-progress`: execution is mid-flight. Report it, point at `/workflow-execute` and stop.
- A review-level entry in `review`: its review is the developer's gate. Report it and stop.
- Every entry `done`: go to step 3.
- Otherwise the open entries (`stub`, `refined`, `blocked`) go to step 2.

## 2. Resolve open entries

An item does not close with an open entry. Present each open entry at its highest open level (a story carries its open children with it), with its state and its `Blocked by`, and ask, one multiple-choice question per entry, what becomes of it:

- **Move to the backlog:** into a new item at `$BACKLOG_ROOT/<new-item>/item.md`, named as the policy's naming scheme says, or into an existing backlog item. Carry its level documents and the parts of the design they depend on, so the backlog item reads cold.
- **Decline:** it will not be done. Record the reason.
- **Keep open:** the item does not close. Stop here and leave everything as it is.

Record each resolution in the tracker's Notes, one line each, and leave the entry's state as it is: the Notes say why it closes open. Commit nothing yet.

## 3. Harvest what outlives the work

Read the tracker's Notes, the design document and the findings. Propose, as one list grouped by destination, what is still true after the work and belongs in the project documents:

- Decisions taken during design or execution that no project document holds yet: to the decisions document.
- Terms the work introduced or redefined: to the glossary.
- Design intent that is still true: to the design intent location or the documentation root.
- Problems solved with a verified fix: to the troubleshooting document, if the project names one.
- Design that a backlog item from step 2, or one that already exists, depends on: to that backlog item's folder, cited from its documents.
- Debt the work found and left: to the debt register, or reported as prose without one.

Refer to what is already there; never restate it. Write only what the developer approves.

## 4. Update the project's state

- **Development status:** record the item as closed with its date, what it delivered and what stays pending outside it, verified against the code and the tracker, not against the item's own claims. Correct any earlier statement in it that the work made false.
- **Roadmap:** when `item.md` names a phase, update that phase's state and its open points. Input the work gathered for a later phase goes to that phase's open points.
- **References:** search the repository for the item folder's path. Every reference outside the folder is rewritten to where its content went in step 3, or dropped when nothing went anywhere. No reference to a removed path survives.

## 5. Review the memory

List the project's memories covered by the rules or the documentation, or no longer true after the work, and propose deleting them. Delete only what the developer approves. Memory lives outside the repository and is not part of the commit.

## 6. Remove or archive the folder

Propose one, with the reason:

- **Delete** the folder: the default when step 3 carried out everything worth keeping.
- **Archive** it to `$ACTIVE_WORK_ROOT/archive/<item>/`: when something in it is worth keeping and belongs in no project document. Set `status: finished` in `item.md` and record the reason in its body.

Act only on the developer's answer.

## 7. Commit

1. Run the project's validation when the close changed anything beyond documents, and report the results.
2. Show the changes grouped by step and ask for the OK to commit. With it, check the branch as the version-control rule says and make the single closing commit (`Close the <item> plan`, with the body saying what moved where).
3. Report that the branch is ready for the developer's merge request and that its description is the developer's; `/mr-challenge` can question it once written.

Nothing in this conversation is needed afterwards: recommend `/clear`.

## Boundaries

- Close does not execute, design or break down. Open work is moved, declined or left open, never finished here.
- It never merges, never writes to the default branch, and never writes the merge request description.
- It deletes, moves or archives nothing without the developer's answer, and leaves no reference to a path it removed.
- State is read from the tracker; what the item delivered is verified against the code before the development status claims it.
