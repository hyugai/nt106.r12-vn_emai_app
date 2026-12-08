# vn-email-app

A .NET 10 WinForms desktop application for sending Vietnamese-language emails with file attachments through Gmail using [MailKit](https://github.com/jstedfast/MailKit) and a Google App Password.

## Features

- **Gmail Sign-In (`LoginForm`)**
  - Validates the Google account email format and 16-letter Google App Password format (automatically stripping spaces from grouped `xxxx xxxx xxxx xxxx` input).
  - Masks the App Password by default with a **Show password** toggle.
  - Verifies credentials against `smtp.gmail.com:465` (SSL) before opening the compose window.
  - Keeps the App Password in memory only for the active session and clears it on log out or exit.
- **Email Compose (`ComposeForm`)**
  - Defaults **From** to the signed-in Google account.
  - Supports single or multiple comma/semicolon-separated recipients with validation before sending.
  - Full UTF-8 Vietnamese support for subjects, message bodies, and attachment filenames.
  - Multi-file attachment selection, duplicate-filename disambiguation, and attachment removal before sending.
  - Disables compose inputs while sending and reports delivery status or SMTP errors.

## Project Structure

```text
.
├── plan.md                                 # Original requirements and design notes
├── vn-email-app.slnx                       # Solution file linking app and test projects
├── src/
│   └── vn-email-app/                       # WinForms desktop application (net10.0-windows)
│       ├── vn-email-app.csproj             # App project configuration and MailKit reference
│       ├── Program.cs                      # Entry point and login/compose session loop
│       ├── forms/                          # WinForms UI and designer files
│       │   ├── login-form.cs               # Sign-in logic, password toggle, credential check
│       │   ├── login-form.designer.cs      # Sign-in form layout
│       │   ├── compose-form.cs             # Compose logic, attachment handling, send flow
│       │   └── compose-form.designer.cs    # Compose form layout
│       ├── models/
│       │   └── email-message.cs            # Email payload model (sender, recipients, body, attachments)
│       └── services/
│           ├── gmail-email-sender.cs       # MIME message builder and MailKit SMTP sender
│           └── input-validator.cs          # Email, recipient list, and App Password validators
└── tests/
    └── vn-email-app.tests/                 # xUnit test project (net10.0)
        ├── vn-email-app.tests.csproj       # Test project configuration
        ├── GmailEmailSenderTests.cs        # Vietnamese UTF-8 MIME & attachment tests
        └── InputValidatorTests.cs          # Email, recipient, and App Password validation tests
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Windows** to run the WinForms GUI (`net10.0-windows`)
- A Google account with **2-Step Verification** enabled and a generated **16-letter App Password** (regular Google account passwords are not accepted by Gmail SMTP)

## Build, Run & Test

```bash
# Build solution
dotnet build vn-email-app.slnx

# Run WinForms app (Windows)
dotnet run --project src/vn-email-app/vn-email-app.csproj

# Run unit tests (cross-platform)
dotnet test vn-email-app.slnx
```
