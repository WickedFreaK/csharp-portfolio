# Missing Activity Notifications

Product: Northstar Workspace  
Area: Email and activity notifications

## Symptoms

A user does not receive email notifications when someone comments on an issue, assigns an issue, or changes its status.

Other application functions continue to work normally.

## Notification behavior

Northstar Workspace allows users to disable optional activity emails in Notification Settings.

Activity notifications can also be suppressed when multiple changes occur within a short period. Related events may be combined into one email.

Security emails, including password-reset messages, are not controlled by activity-notification preferences.

## Troubleshooting

1. Check whether the relevant activity notification is enabled.
2. Confirm the email address associated with the user's account.
3. Check the spam or junk folder.
4. Verify that the reported activity actually occurred.
5. Check whether a combined notification was received instead of separate emails.

If notifications are enabled but consistently absent, support should investigate the email delivery logs.

## Important distinction

Missing password-reset emails should be investigated using `LoginAndPasswordReset.md`.

A user not receiving activity notifications does not mean their account has lost workspace permissions.