# User stories

**Roles:** an *Author* writes templates and sends messages. An *Approver* reviews templates.

## Access

### US-01 Sign in with Microsoft
As a staff member, I want to sign in with my Microsoft account so that only staff can use Relaydesk.

- Unsigned users are sent to the Microsoft sign-in page and returned to the app afterwards
- Every page and endpoint except health requires a valid token
- A user's role (Author or Approver) comes from their Microsoft Entra app role
- Actions outside the user's role are rejected by the server

## Templates and approval

### US-02 Create and edit a template
As an Author, I want to write a reusable template so that messages are consistent.

- A template has a name, channel, subject (email only) and body
- The body can use placeholders such as `{{FirstName}}`; unknown placeholders are rejected
- A new template is a Draft
- Only its author can edit a template
- Editing an approved template returns it to Draft

### US-03 Submit and review a template
As an Approver, I want to review templates so that nothing unchecked reaches customers.

- An Author can submit a Draft for approval
- An Approver can approve it, or reject it with a reason
- Nobody can approve their own template
- Every approval and rejection is kept as history, with who decided, when, and the text reviewed
- Approval fails if the template changed while it was being reviewed

### US-11 Deactivate a template
As an Approver, I want to retire a template so that it is no longer used.

- Only an Approver can deactivate or reactivate a template
- Templates are never deleted
- A deactivated template keeps its history and name

## Sending

### US-04 Send a message
As an Author, I want to send an approved template to a customer segment.

- Only approved, active templates can be selected
- The message keeps a copy of the subject and body, so later template edits do not change it
- The worker finds the segment's customers on-premises and fills in the placeholders
- A queue message delivered twice does not send twice

### US-05 Respect opt-outs
As a customer, I want no messages on a channel I opted out of.

- Opted-out customers are skipped on that channel
- A skipped delivery is recorded as Skipped
- Opt-outs are kept on-premises
- Opting back in keeps the history of the earlier opt-out

### US-12 Remove a customer
As a customer, I want my personal data erased when I ask to be removed.

- Name, email and phone are erased and the customer is marked inactive
- Inactive customers receive no messages
- Send and opt-out history stay, linked by ID only
- Removal is done on-premises with a SQL script

### US-06 Track delivery
As an Author, I want to see what happened to a message.

- Each delivery shows Sent, Failed or Skipped, with the time
- A message shows totals for each status
- No customer names or contact details appear in the cloud app

## AI assistance

### US-07 Draft with AI
As an Author, I want a suggested draft from a short description.

- The suggestion is editable and nothing is saved until the Author saves it
- If the AI service is unavailable, the template can still be written by hand

### US-08 Check wording with AI
As an Author, I want tone and risky wording flagged before I submit.

- Findings are advice only and never block or approve
- No customer personal data is sent to the AI service

## Later (cut first)

- **US-09** Send by SMS
- **US-10** Dashboard and reports
