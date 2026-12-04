# Login and Password Reset Problems

Product: Northstar Workspace  
Area: Account authentication

## Symptoms

Users may receive an "Invalid credentials" message, repeatedly return to the login screen, or be unable to complete a password reset.

Password-reset emails may also be delayed or missing.

## Password-reset behavior

Password-reset links are valid for 20 minutes and can only be used once.

Requesting another reset email invalidates the previous reset link. A user opening an earlier email may therefore receive an expired or invalid-link message.

For privacy reasons, the reset request screen does not reveal whether an email address has a registered account.

## Troubleshooting

1. Verify that the user is signing in with the intended account email.
2. Request a new password-reset email if the existing link has expired.
3. Use only the newest reset email.
4. Check spam or junk folders if the email does not arrive.
5. If no reset email arrives, contact support to investigate account identity and mail delivery.

Never ask a user to share their password, reset token, or verification code with support.

## Important distinction

A user who successfully signs in but receives "Access denied" when opening a workspace has a permissions problem, not necessarily a login problem.

See `WorkspacePermissions.md`.