# Attachment Upload Fails

Product: Northstar Workspace  
Area: Issue attachments

## Symptoms

A user cannot attach a file to an issue. The upload may show an error immediately or fail after the progress indicator starts.

## File restrictions

Northstar Workspace currently accepts:

- PDF (`.pdf`)
- PNG (`.png`)
- JPEG (`.jpg`, `.jpeg`)

The maximum permitted file size is 15 MB per attachment.

Excel spreadsheets (`.xlsx`), ZIP archives, and executable files are not supported as direct issue attachments.

## Common failures

**HTTP 413: Payload Too Large**

The submitted attachment exceeds the permitted upload size.

**HTTP 415: Unsupported Media Type**

The file format is not accepted.

**Upload interrupted**

A network interruption may prevent a valid attachment from finishing.

## Troubleshooting

Check the file's size and actual format before retrying.

For an oversized PDF, reduce the file size if doing so preserves the necessary evidence.

For unsupported files, ask the user to provide an accepted format where practical.

Do not suggest merely renaming the file extension. Renaming an Excel file to `.pdf` does not convert it into a PDF.

If a supported file smaller than 15 MB repeatedly fails, collect the error message and escalate.