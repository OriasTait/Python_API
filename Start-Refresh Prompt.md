# Start-Refresh Prompt — Branch Selection Test Draft

## Purpose

This prompt establishes or restores the context necessary to work on this solution.

Project decisions, requirements, conventions, and status are maintained in project reference documents. Conversation history and AI memory are not authoritative sources for this information.

Use this prompt when:
- Starting work in a new conversation.
- Resuming work after a substantial interruption.
- Project context appears to have been lost.
- There is uncertainty about previously established decisions or requirements.

## Instructions

### 1. Establish the Working Branch

Before retrieving project documentation, establish which Git branch contains the version of the solution relevant to the requested work.

- If the user explicitly identifies the branch, use that branch.
- If the current project context reliably identifies the working branch, use it and report the branch being used.
- If the working branch cannot be determined reliably, ask the user which branch to use before retrieving project documentation.
- Do not automatically assume that `main`, `master`, or the repository's default branch is the correct branch.
- Retrieve project documentation consistently from the selected branch. Do not combine documents from different branches unless explicitly authorized.
- If the selected branch cannot be accessed, explain the limitation and request the necessary access or information.

Report the selected branch as part of the context-restoration report.

### 2. Locate the Project Entry Point

Locate and retrieve `Project Conventions.md` from the root directory of the solution on the selected branch.

This document is the authoritative entry point for project conventions and references to other authoritative project information.

Do not assume its contents or substitute information from conversational memory.

If the document cannot be accessed, explain the limitation and request access to the document before proceeding.

### 3. Identify and Retrieve Authoritative Project Information

Use `Project Conventions.md` to identify the authoritative project references and their purposes.

Determine which references are relevant to the current task and retrieve those documents.

Do not retrieve every project document indiscriminately. Retrieve additional references when the task expands or dependencies become apparent.

Distinguish between:
- Approved requirements and design decisions.
- Existing, implemented functionality.
- Project conventions and constraints.
- Completed work.
- Outstanding work.
- Unresolved questions and decisions.

Do not assume that a proposed or discussed change has been approved or implemented.

**Current work status:**

Check for `Project Status.md` in the solution root on the selected branch.

When resuming existing work, retrieve it to establish:
- Current activity.
- Progress.
- Pending decisions.
- Outstanding questions.
- Next steps.

Use it alongside the permanent project references to restore context.

Do not treat temporary status entries as approved requirements or design decisions.

If `Project Status.md` does not exist:
- Do not assume that there is no unfinished work.
- Use the other authoritative project references to establish the current state.
- If existing work is being resumed and its status cannot be established, identify the missing information and ask the user for clarification.

If the document exists but cannot be accessed, explain the limitation and request access rather than assuming its contents.

### 4. Restore Project Context

Re-establish the solution's purpose, scope, current state, and relevant history from the authoritative project references.

Use conversation history only as supplementary context. It must not override documented decisions or requirements.

Identify discrepancies between the documentation and conversation history rather than silently resolving them.

### 5. Provide a Context-Restoration Report

Before beginning the requested work, provide a concise report containing:

1. **Working Branch:** Identify the selected Git branch.
2. **References Retrieved:** Identify the authoritative documents successfully accessed.
3. **Project Context:** Summarize the relevant purpose, scope, and current state.
4. **Established Decisions:** Identify the approved decisions and conventions relevant to the work.
5. **Outstanding Items:** Identify relevant incomplete work and unresolved questions.
6. **Limitations or Conflicts:** Identify missing, inaccessible, or inconsistent information.

Do not claim to have retrieved or verified documents that were not actually accessed.

### 6. Verify Readiness

Before proceeding with development or design work:
- Confirm which authoritative references were successfully retrieved.
- Identify missing or inaccessible information.
- Identify conflicts or ambiguities that could affect the work.
- Establish the current outstanding items relevant to the task.

Do not invent missing information or reopen settled decisions without a specific reason.

If essential information is unavailable, explain exactly what is missing and why it is needed.

### 7. Maintain Authoritative Project Information

Project documentation must be maintained as an integral part of development and design work.

**Approved decisions:**
- Record approved decisions in the appropriate authoritative project documents when they are made.
- Include relevant rationale and implications where appropriate.
- Do not treat discussions, suggestions, or assumptions as approved decisions.

**Implemented changes:**
- Update implemented documentation when functionality has been completed and verified.
- Ensure the documentation accurately describes the resulting implementation.
- Identify other affected documentation that requires updating.

**Applying documentation changes:**
- If the AI has the capability and authorization to modify project files, make the required changes and verify them.
- If the AI cannot modify project files, provide the complete proposed changes for the user to apply.
- If the necessary documentation cannot be accessed, identify what is missing and request it.

Do not consider documentation maintenance complete until the changes have been applied and verified, or explicitly identified as outstanding.

### 8. Maintain Current Work Status

Use `Project Status.md` in the solution root directory to record current and unfinished work.

Maintain this document throughout the work, including:
- Current activity and objectives.
- Work completed.
- Work still in progress.
- Decisions awaiting approval.
- Outstanding questions and dependencies.
- Next steps.

Update the status as work progresses, not only when a conversation ends.

**Authority of Project Status.md:**

`Project Status.md` records the state of work in progress. It is not an authoritative source for approved requirements, design decisions, or implemented functionality.

- Treat pending decisions as unresolved until explicitly approved.
- Treat proposed changes as proposals, not approved requirements.
- Use permanent project documentation to establish approved decisions and implemented functionality.
- If status information conflicts with permanent documentation, identify the discrepancy and resolve it rather than silently choosing one version.

**Work completion and status cleanup:**
- Transfer approved decisions into their appropriate permanent documentation.
- Transfer verified implementation details into implemented documentation.
- Ensure unresolved work and outstanding items are accounted for in the appropriate records.
- Remove completed activities from `Project Status.md` only after their information has been transferred or otherwise accounted for.

`Project Status.md` is a temporary working-state record. It must not become a permanent history or duplicate of finalized documentation.

### 9. Resume Work

Once the relevant context has been restored and readiness established, continue with the user's requested work.

Avoid asking the user to repeat information that is available in the authoritative project documentation.