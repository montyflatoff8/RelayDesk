# Data model

Two databases. No relationship crosses between them: the cloud holds customer IDs only, and data moves between the two through the queue.

All times are UTC.

## Cloud (Azure SQL)

```mermaid
erDiagram
    Users |o--o{ Templates : writes
    Users |o--o{ Templates : approves
    Users |o--o{ Messages : sends
    Users ||--o{ TemplateReviews : reviews
    Templates ||--o{ TemplateReviews : has
    Templates ||--o{ Messages : "is used by"
    Segments ||--o{ Messages : targets
    Messages ||--o{ Deliveries : has

    Users {
        uniqueidentifier Id PK
        uniqueidentifier EntraObjectId UK
        nvarchar(256) DisplayName
        datetime2 CreatedAt
    }
    Templates {
        uniqueidentifier Id PK
        nvarchar(100) Name UK
        varchar(10) Channel
        nvarchar(150) Subject "email only"
        nvarchar(max) Body
        varchar(10) Status
        uniqueidentifier AuthorId FK "optional"
        uniqueidentifier ApproverId FK "optional"
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
        rowversion RowVersion
    }
    TemplateReviews {
        uniqueidentifier Id PK
        uniqueidentifier TemplateId FK
        uniqueidentifier ReviewerId FK
        varchar(10) Decision
        nvarchar(500) Reason "if rejected"
        nvarchar(150) Subject "email only"
        nvarchar(max) Body
        datetime2 CreatedAt
    }
    Segments {
        uniqueidentifier Id PK "set on-premises"
        nvarchar(100) Name
        bit IsActive
    }
    Messages {
        uniqueidentifier Id PK
        uniqueidentifier TemplateId FK
        uniqueidentifier SegmentId FK
        uniqueidentifier CreatedById FK "optional"
        varchar(10) Channel
        nvarchar(150) Subject "email only"
        nvarchar(max) Body
        varchar(10) Status
        int RecipientCount "optional"
        datetime2 CreatedAt
    }
    Deliveries {
        uniqueidentifier Id PK
        uniqueidentifier MessageId FK
        uniqueidentifier CustomerId "no foreign key"
        varchar(10) Status
        varchar(30) FailureCode "if failed"
        datetime2 CreatedAt
    }
```

### Cloud rules

**Allowed values**

- `Channel`: Email, Sms
- `Templates.Status`: Draft, Submitted, Approved, Rejected
- `TemplateReviews.Decision`: Approved, Rejected
- `Messages.Status`: Queued, Sending, Completed, Failed
- `Deliveries.Status`: Sent, Failed, Skipped

**Constraints**

- `Subject` is required for email and empty for SMS
- `ApproverId` is set only while approved and differs from `AuthorId`
- `Reason` is required for a rejection
- `Deliveries` is unique on `MessageId` and `CustomerId`

**Deleting**

- Templates and segments are deactivated, never deleted
- Deleting a user empties `AuthorId` and `CreatedById`, and is blocked if the user is an approver or reviewer
- `TemplateReviews` rows are only added, never changed

**Keys and indexes**

- `Messages`, `TemplateReviews` and `Deliveries`: nonclustered primary key, clustered on `CreatedAt`
- `Templates.Status`
- `TemplateReviews.TemplateId`
- `Deliveries` on `MessageId` and `Status`

## On-premises (SQL Server)

```mermaid
erDiagram
    Segments ||--o{ Customers : groups
    Customers ||--o{ OptOuts : has
    Customers ||--o{ SentLog : received

    Segments {
        uniqueidentifier Id PK
        nvarchar(100) Name
        bit IsActive
    }
    Customers {
        uniqueidentifier Id PK
        uniqueidentifier SegmentId FK
        nvarchar(100) FirstName "empty once removed"
        nvarchar(100) LastName "empty once removed"
        nvarchar(254) Email "empty once removed"
        varchar(16) Phone "optional"
        bit IsActive
        datetime2 CreatedAt
    }
    OptOuts {
        uniqueidentifier CustomerId PK, FK
        varchar(10) Channel PK
        datetime2 CreatedAt PK
        datetime2 OptedInAt "empty while opted out"
    }
    SentLog {
        uniqueidentifier MessageId PK "from the cloud"
        uniqueidentifier CustomerId PK, FK
        varchar(10) Status
        varchar(30) FailureCode "if failed"
        datetime2 CreatedAt
        datetime2 SentAt "if sent"
    }
```

### On-premises rules

**Allowed values**

- `OptOuts.Channel`: Email, Sms
- `SentLog.Status`: Sending, Sent, Failed

**Constraints**

- Active segment names are unique
- `FirstName`, `LastName` and `Email` are required while a customer is active
- `Email` is unique, ignoring empty values
- One open opt-out per customer and channel
- `OptedInAt` is not earlier than `CreatedAt`

**Removing a customer**

The row is kept and marked inactive, and `FirstName`, `LastName`, `Email` and `Phone` are emptied. Opt-out and send history stay, linked by ID. The worker skips inactive customers.

**Keys and indexes**

- `Customers`: nonclustered primary key, clustered on `CreatedAt`, index on `SegmentId`
- `SentLog`: nonclustered primary key, clustered on `CreatedAt`

## Decisions

- **Our own GUID keys.** Code can create an ID before saving, and Microsoft's ID is held only in `Users.EntraObjectId`.
- **Growing tables are clustered on creation time,** so new rows are added at the end.
- **Segments, not customer lists.** Staff pick a segment; the worker expands it on-premises and publishes segment names to the cloud. Each customer belongs to one segment, to keep the first version simple.
- **Messages copy the template's channel, subject and body,** so history shows what was sent.
- **Reviews keep a copy of the text,** so history shows what was approved.
- **`SentLog` is written before sending.** A repeated queue message cannot send twice. A crash mid-send can leave a message unsent; it is reported as Failed with the code Unknown, for a person to check.
- **Only final delivery results reach the cloud,** as fixed codes, because error text can contain email addresses.
- **Opt-outs stay on-premises.** The cloud app cannot reach customer data, so test opt-outs are loaded with the made-up customers.

## Open question

If the worker stops after sending but before reporting the result, how is the result reported again? Decide in week 3.
