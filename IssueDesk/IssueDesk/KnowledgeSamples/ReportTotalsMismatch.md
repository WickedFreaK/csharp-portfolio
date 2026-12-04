# Incorrect Totals in Downloaded Reports

Product: Northstar Workspace  
Area: Reporting and accounting

## Symptoms

A report downloads successfully, but its totals do not match the figures shown elsewhere in the application.

Examples include December invoices missing from a monthly report, a difference between dashboard revenue and exported revenue, or transactions appearing in the adjacent month.

## Explanation

Northstar Workspace uses the workspace's configured time zone when interpreting reporting date ranges.

For accounting reports, only completed transactions contribute to recognized revenue. Pending payments and cancelled invoices are excluded.

A report filtered by payment date may also produce different totals from a report filtered by invoice creation date.

## Troubleshooting

1. Confirm the workspace's time zone.
2. Check the selected start and end dates.
3. Verify whether the report uses invoice date or payment date.
4. Check whether the missing transactions are completed, pending, or cancelled.
5. Compare the same filters in the dashboard and downloaded report.

If the totals still disagree under identical filters, contact support with the report type, date range, expected amount, and actual amount.

## Important distinction

If no document is generated at all, see `PdfExportFailure.md`. A functioning download with incorrect financial information is not an export-worker failure.