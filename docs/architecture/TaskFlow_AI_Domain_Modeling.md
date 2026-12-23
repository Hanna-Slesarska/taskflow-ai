TaskFlow AI — Domain Modeling & Architecture Decisions
Document type: Living architecture decision record
Status: Initial MVP direction
Purpose: Centralize product, domain-modeling, and architecture decisions made during the TaskFlow AI design workshop.

1. Product Vision
TaskFlow AI is an intelligent project-management application for modern teams. It helps teams plan projects, coordinate work, identify blockers, and make better decisions through AI-assisted insights.
The project is also a learning portfolio for developing backend engineering skills with C# and .NET.
Guiding principles
Learn the reasoning behind architectural decisions, not just how to implement them.
Build incrementally and validate each feature.
Keep the initial implementation free or zero-cost where possible.
Prefer simple, maintainable designs over premature abstraction.
Enforce security and business rules in the backend.
Preserve important historical information.
Add AI and advanced workflow capabilities only when the core product is reliable.
2. Technology Direction
Layer
Initial direction
Frontend
React, TypeScript, Tailwind CSS, shadcn/ui
Server-state management
TanStack Query
Backend
.NET 10, ASP.NET Core Web API
ORM
Entity Framework Core 10
Database
PostgreSQL initially; SQL Server is also relevant to learn
Authentication
ASP.NET Core Identity
Real-time communication
SignalR, introduced later
Validation
Backend/domain validation; FluentValidation if useful
Observability
OpenTelemetry, introduced incrementally

Start locally. Avoid paid hosting or services unless a later portfolio requirement makes them necessary.
3. Architecture
Decision: modular monolith
Start with one deployable backend application and one relational database. Organize the code into clear logical modules rather than introducing microservices.
Potential modules:
Workspaces and memberships
Projects and tasks
Comments and task history
Notifications
AI insights
This provides separation of responsibilities without the deployment, communication, and operational complexity of microservices.
Core architecture principle
The backend is the authority for authorization, business rules, and valid state transitions.
Frontend validation improves usability but does not provide security. Important rules should be reusable across API endpoints, real-time handlers, and background jobs rather than existing only inside controllers.
4. Core Domain Model
This is a conceptual model, not a final database schema.
User
Represents an account.
A user can belong to multiple workspaces.
A user account is separate from workspace membership.
Removing a membership does not delete the account.
Historical comments and audit events retain attribution to the original user.
Workspace
Represents a team's shared area and the main authorization boundary.
Responsibilities:
Contains projects.
Has members through WorkspaceMembership.
Stores a time-zone identifier.
May eventually store workflow and retention settings.
WorkspaceMembership
An explicit relationship between a user and a workspace.
Conceptual fields:
UserId
WorkspaceId
Role
JoinedAt
Rules:
A user may have different roles in different workspaces.
A user/workspace pair must not have duplicate active memberships.
Current membership and permissions are checked by the backend.
Removing membership revokes access immediately.
Historical attribution remains intact.
This is an entity with business meaning, not merely an invisible many-to-many join table.
Project
Groups related tasks within a workspace.
Each project has one accountable owner.
Workspace roles govern permissions in the MVP.
Project ownership is accountability, not a separate authorization system.
Ownership transfer must eventually be addressed when an owner leaves.
Task
Represents a unit of work belonging to a project.
Conceptual properties and relationships:
Title and description
Status
Priority
Optional due date or deadline
Optional primary assignee
Collaborators
Blocked flag and optional reason
Creator attribution
Soft-deletion state and deletion metadata
Important distinctions:
Status and blocked state are separate.
Priority and urgency are separate.
The primary assignee is accountable; collaborators contribute.
All assignees and collaborators must be eligible members of the task's workspace.
Current task state and historical events are separate concepts.
Relationships
User ↔ Workspace: many-to-many through WorkspaceMembership
Workspace → Project: one-to-many
Project → Task: one-to-many
Task → primary assignee: optional user reference
Task ↔ collaborators: many-to-many
Task → comments, revisions, audit events, and related notifications
Task → dependency links to other tasks
5. Authentication, Authorization, and Data Access
Core rule
Every operation that reads or modifies workspace-owned data must enforce the authenticated user's current access to the relevant workspace. Client-side filtering is for user experience, not security.
Authentication answers: Who is this user?
Authorization answers: Is this user allowed to perform this action on this resource?
Query scoping
Prefer querying tasks within workspaces the authenticated user can access rather than loading arbitrary task IDs and relying only on a later check.
This reduces accidental data exposure, but query scoping alone does not replace operation-specific authorization.
Additional rules:
Derive the user identity from the authenticated context, not a client-supplied userId.
Check current workspace membership.
Check permission for the requested action.
Enforce valid workflow transitions separately.
Apply the same rules across all entry points.
Validation layers
Use each layer for its intended responsibility:
Frontend: Filter choices and provide immediate feedback.
Backend: Enforce permissions and business rules.
Database: Enforce relational integrity, uniqueness, and other suitable constraints.
Example: Alice creates a task in Workspace A but assigns Bob, who belongs only to Workspace B. The backend must reject the assignment. A frontend filter is not enough because requests can be modified and memberships can change after a form loads.
6. Task Statuses and Workflow
Separate status concepts
Keep these distinct:
Status identity: Stable internal identifier.
Display name: Label shown to users.
Semantic category: Stable meaning, such as active or completed.
Allowed transitions: Rules governing movement between statuses.
Blocked state: Separate flag and optional reason.
Renaming a status should not accidentally change its underlying meaning.
Initial workflow
Start with a simple workflow:
To Do → In Progress → Done
Optional review workflow
The product direction is to let workspaces configure whether review is required before completion.
When review is enabled:
To Do → In Progress → In Review → Done
When review is disabled, a task can move directly from an active status to Done.
Implementation decision: Defer configurable review until the core task lifecycle is stable. Do not build a generic workflow engine for the MVP.
Review permissions
When review is implemented:
Any workspace member with permission to edit the task may approve it.
An authorized editor may reject it and return it to an active status.
Record submission, approval, rejection, and associated reasons where required.
This approach does not enforce separation between the person who performed the work and the person approving it. Stricter policies can be added if actual requirements justify them.
Reopening completed tasks
Decision: reopening requires a reason.
An authorized task editor may reopen a completed task.
Record:
Actor
Timestamp
Previous status
New status
Required reopening reason
Do not erase earlier completion events.
If a task is completed, reopened, and completed again:
Currently completed tasks: 1
Completion events: 2
Reopening events: 1
Track current state separately from historical events.
Transition enforcement
A task transition requires distinct checks:
Is the user authorized to edit this task?
Is the transition valid under the current workflow?
Are required inputs, such as a reopening reason, present?
Can the state change and audit event be persisted consistently?
These rules belong in the backend, not just in frontend button logic.
7. Priorities, Blockers, Deadlines, and Assignments
Priorities
Start with standard internal priority levels and ordering.
Allow workspace label customization later.
Defer arbitrary scales and scoring formulas.
Keep priority distinct from overdue state, deadlines, and blockers.
AI may recommend priority changes but should not silently overwrite human decisions.
Blockers
Initial model:
IsBlocked
Optional blocking reason
A blocked task does not necessarily need a special status. Formal dependency links can eventually help explain why a task is blocked.
Task dependencies
Decision: finish-to-start dependencies only.
Example: Task B cannot start until Task A is completed.
When dependency enforcement is introduced:
Represent dependency links explicitly.
Validate dependency rules on the backend.
Consider preventing dependency cycles.
Defer other dependency types and advanced scheduling.
Keep manual blocked reasons distinct from formal dependency links.
Deadlines and time zones
Use the workspace's time zone to interpret deadlines.
Store an IANA time-zone identifier, such as America/Chicago.
Distinguish date-only deadlines from specific timed deadlines.
A date-only deadline remains
