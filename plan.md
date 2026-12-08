# origin requirement
- Viết chương trình gửi email có tiếng việt và có tệp đính kèm (có giao diện, gửi được bằng tài khoản gmail). 

# tech stack
- dotnet 10, WinForm
- use MailKit framework
    - require google app password to send email

## winform ui
- login form that can check the format and verify if that account has google app password
    - google account
    - google app password (mask when typing)
    - validate the Google account email format
    - verify credentials by connecting to Gmail and show a clear error if authentication fails
    - keep the app password in memory for the session and clear it on logout or app exit

- compose box
    - use google compose box as ref
    - sender (default to the logged-in Google account), receiver, subject
    - content with Vietnamese supported
    - choose one or more files to attach, display selected filenames, and allow removing files before sending
    - validate required fields and the recipient address before sending
    - send through MailKit, disable the send button while sending, and show success or a useful error message

## acceptance check
- Sign in with a Google account and app password, then send a message with Vietnamese subject/body text and an attachment
- Confirm the received email preserves the Vietnamese text and contains the selected attachment
