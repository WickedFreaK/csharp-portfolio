# Duplicate Payments and Pending Charges

Product: Northstar Workspace  
Area: Billing and payments

## Symptoms

A customer reports being charged twice, seeing two payment entries, or receiving a payment confirmation while an additional transaction remains pending.

## Payment states

Northstar Workspace distinguishes between:

- Pending authorization: A temporary reservation of funds that has not been captured.
- Completed payment: A payment confirmed and captured by the payment processor.
- Failed payment: A transaction that did not complete.
- Refunded payment: A completed payment for which a refund was processed.

A pending authorization and a completed charge can appear simultaneously on a customer's banking app without representing two completed payments.

## Troubleshooting

1. Check both transactions in the Northstar billing history.
2. Compare their transaction references and payment states.
3. Determine whether both transactions are completed or whether one is only pending.
4. If two completed payments exist for the same purchase, escalate to billing support for review.

Do not automatically create another charge or refund based only on a customer's description.

Do not promise that a pending authorization will disappear within a specific time. The releasing bank controls that timing.

Support should never request complete card details or security codes.

## Important distinction

A payment missing from a financial report may be related to transaction status or report filters. See `ReportTotalsMismatch.md`.