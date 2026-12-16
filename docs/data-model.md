# Data model (draft)

Two databases. No relationship crosses between them: the cloud holds customer IDs only, and data moves between the two through the queue.

All times are UTC.

## Cloud (Azure SQL)

```mermaid
erDiagram
    Users ||--o{ Templates : writes
    Users |o--o{ Templates : approves
    Users ||--o{ Messages : sends
    Templates ||--o{ Messages : "is used by"
    Segments ||--o{ Messages : targets
    Messages ||--o{ Deliveries : has

    Users {
        guid Id PK
        string Email
        string PasswordHash
        string Role "Author or Approver"
    }
    Templates {
        guid Id PK
        string Name
        string Channel "Email or Sms"
        string Subject "email only"
        string Body
        string Status "Draft, Submitted, Approved, Rejected"
        string RejectionReason "optional"
        guid AuthorId FK
        guid ApproverId FK "optional"
    }
    Segments {
        guid Id PK "set on-premises"
        string Name
    }
    Messages {
        guid Id PK
        guid TemplateId FK
        guid SegmentId FK
        guid CreatedById FK
        string Subject "copied from template"
        string Body "copied from template"
        datetime CreatedAt
    }
    Deliveries {
        guid Id PK
        guid MessageId FK
        guid CustomerId "no foreign key"
        string Status "Sent, Failed, Skipped"
        datetime UpdatedAt
    }
```

## On-premises (SQL Server)

```mermaid
erDiagram
    Segments ||--o{ Customers : groups
    Customers ||--o{ OptOuts : has
    Customers ||--o{ SentLog : received

    Segments {
        guid Id PK
        string Name
    }
    Customers {
        guid Id PK
        guid SegmentId FK
        string FirstName
        string LastName
        string Email
        string Phone "optional"
    }
    OptOuts {
        guid CustomerId PK, FK
        string Channel PK
        datetime CreatedAt
    }
    SentLog {
        guid MessageId PK "from the cloud"
        guid CustomerId PK, FK
        datetime SentAt
    }
```

## Decisions

- **Segments, not customer lists.** Staff pick a segment; the worker expands it on-premises and publishes segment names to the cloud. Each customer belongs to one segment, to keep the first version simple.
- **Messages copy the template's text,** so what was approved is what gets sent.
- **`SentLog` is keyed on message and customer,** so a repeated queue message is detected before sending.
- **Opt-outs stay on-premises.** The cloud app cannot reach customer data, so test opt-outs are loaded with the made-up customers.

## Open question

A crash between sending an email and writing `SentLog` could still send it twice. Decide how to handle this in week 3.
