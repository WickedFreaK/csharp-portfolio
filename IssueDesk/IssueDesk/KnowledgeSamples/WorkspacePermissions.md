# Workspace Access Denied

Product: Northstar Workspace  
Area: Workspace permissions

## Symptoms

A user can sign in successfully but cannot open a particular workspace, edit records, or access administration functions.

They may see "Access denied", "Insufficient permissions", or HTTP 403.

## Workspace roles

Northstar Workspace uses three workspace roles:

- Viewer: Can view issues and reports but cannot modify them.
- Editor: Can view and modify issues and add comments.
- Owner: Can manage workspace membership and settings.

Roles apply separately to each workspace. Access to one workspace does not automatically grant access to another.

## Troubleshooting

1. Verify that the user selected the intended workspace.
2. Check whether the user has accepted their workspace invitation.
3. Ask a workspace Owner to verify the user's membership and assigned role.
4. If permissions were recently changed, refresh the workspace.

If a valid Owner cannot access their own workspace, escalate to support for investigation.

## Important distinction

Resetting a password does not grant additional workspace permissions.

HTTP 401 generally indicates an unauthenticated request, while HTTP 403 indicates that access is forbidden despite the supplied identity or credentials.