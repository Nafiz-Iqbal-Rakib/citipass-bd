# CitiPass BD
# Database Schema Specification
**Version:** Proposed Baseline v1.0  
**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core  
**Architecture:** Modular Monolith + Layered Architecture  
**Total Schemas:** 10  
**Total Baseline Tables:** 23

---

# 1. Database Design Principles

CitiPass BD is a centralized citizen identity and public-service integration platform.

It is NOT a hospital management system, university management system, banking system, or government departmental management system.

External institutions retain their own databases, operational records, and business logic. CitiPass communicates with them through standardized and authenticated APIs.

## Core Principles

1. A single centralized SQL Server database named `CitiPassDB`.
2. Organize database tables using 10 SQL Server schemas.
3. Maintain the 23 baseline tables listed in this document.
4. Citizens and system users have separate identity records.
5. Citizens authenticate using CitiPass Number or registered phone with OTP.
6. Admins, officers, and authorized staff use password-based authentication with JWT and refresh tokens.
7. Citizen–Institution linking requires citizen OTP verification.
8. No separate consent-management table is included in the baseline.
9. Institution operational data remains in the institution's own database.
10. Physical cards and digital credentials have separate lifecycles.
11. QR codes must not expose sensitive personal information.
12. Sensitive identifiers and authentication data must be protected.
13. Audit and security events must be recorded.
14. Database credentials and third-party API secrets must not be stored as plaintext.

## Important Scope Exclusions

Do not create tables for:

- Hospital appointments
- Medical prescriptions
- Diagnoses
- Laboratory results
- Medical history
- Hospital billing
- University student management
- Institution staff management
- External institution operational records

These belong to their respective external systems.

---

# 2. Database Schema Overview

| SQL Schema | Tables |
|---|---|
| Identity | Citizens, CitizenGovernmentIdentities |
| Registration | CitizenApplications, ApplicationDocuments, ApplicationReviews |
| Auth | Users, Roles, UserRoles, RefreshTokens |
| Organization | Organizations |
| Card | Cards, CardCredentials, CardStatusHistory |
| Linking | CitizenInstitutionLinks |
| Integration | IntegrationLogs |
| Notification | Notifications, NotificationDeliveries, DeviceTokens |
| Audit | AuditLogs, AuthenticationEvents, SecurityEvents |
| System | SystemSettings, ReferenceData |

Total: 23 tables.

---

# 3. Common Database Conventions

The following are proposed conventions.

## 3.1 Primary Keys

Use `BIGINT IDENTITY(1,1)` for primary keys unless a specific security or integration requirement justifies another identifier.

## 3.2 Date and Time

Use `DATETIME2(0)` for date-time fields.

All stored timestamps must use UTC.

Examples:

- CreatedAt
- UpdatedAt
- DeletedAt
- VerifiedAt
- ExpiresAt
- RevokedAt

## 3.3 Boolean Fields

Use SQL Server `BIT`.

## 3.4 Text Fields

Use `NVARCHAR` for Unicode text.

Use `NVARCHAR(MAX)` only when variable-length content genuinely requires it.

## 3.5 Monetary and Geographic Values

Use suitable `DECIMAL` types for financial values and appropriate decimal precision for geographic coordinates if required in future.

## 3.6 Status and Type Values

Use documented C# enums where appropriate.

Persist enum values consistently. Prefer explicit string conversion or stable numeric values; never rely on enum ordering without defining the mapping.

## 3.7 Audit Columns

Where appropriate:

- CreatedAt
- UpdatedAt
- CreatedBy
- UpdatedBy

Do not add these columns indiscriminately to every table. Audit-specific tables have their own event timestamps and actor references.

---

# 4. Detailed Table Specifications

The following column definitions are proposed for the initial baseline. They must be reviewed against the approved business requirements before being treated as final.

# 4.1 Identity Schema

## Table 1: Identity.Citizens

Purpose: Stores the central identity profile of registered citizens.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitiPassNumber | NVARCHAR(50) | No | Unique citizen identifier |
| FullName | NVARCHAR(200) | No | Citizen's full name |
| DateOfBirth | DATE | Yes | Date of birth |
| Gender | NVARCHAR(30) | Yes | Gender reference |
| PhoneNumber | NVARCHAR(20) | No | Registered phone |
| Email | NVARCHAR(254) | Yes | Email address |
| PresentAddress | NVARCHAR(500) | Yes | Present address |
| PermanentAddress | NVARCHAR(500) | Yes | Permanent address |
| ProfilePhotoUrl | NVARCHAR(1000) | Yes | Photo reference |
| Status | NVARCHAR(30) | No | Citizen account status |
| IsPhoneVerified | BIT | No | Phone verification status |
| RegisteredAt | DATETIME2(0) | No | Registration timestamp |
| CreatedAt | DATETIME2(0) | No | Record creation |
| UpdatedAt | DATETIME2(0) | Yes | Last update |

Constraints:

- PK: Id
- UNIQUE: CitiPassNumber
- Index: PhoneNumber
- Index: Email
- Status should use a defined CitizenStatus enum.
- PhoneNumber must be normalized before storage.
- Protect personally identifiable information.

Relationship:

- One Citizen can have multiple Government Identity records.
- One Citizen can have multiple Applications.
- One Citizen can have multiple Cards over time.
- One Citizen can have multiple Institution Links.
- One Citizen can have multiple Notifications.

## Table 2: Identity.CitizenGovernmentIdentities

Purpose: Stores references to a citizen's verified government identities.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitizenId | BIGINT | No | FK to Citizens |
| IdentityType | NVARCHAR(50) | No | NID, Birth Registration, Passport, etc. |
| IdentifierEncrypted | NVARCHAR(1000) | No | Encrypted identifier |
| IdentifierHash | NVARCHAR(256) | No | Searchable protected hash |
| IssuingAuthority | NVARCHAR(200) | Yes | Issuing authority |
| IsVerified | BIT | No | Verification status |
| VerifiedAt | DATETIME2(0) | Yes | Verification timestamp |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| UpdatedAt | DATETIME2(0) | Yes | Update timestamp |

Constraints:

- PK: Id
- FK: CitizenId → Identity.Citizens.Id
- Unique index: IdentityType + IdentifierHash
- Index: CitizenId
- Never store sensitive government identifiers as plaintext.

---

# 4.2 Registration Schema

## Table 3: Registration.CitizenApplications

Purpose: Stores citizen registration and other supported application requests.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| ApplicationNumber | NVARCHAR(50) | No | Unique application number |
| CitizenId | BIGINT | Yes | FK to Citizens, if already registered |
| ApplicationType | NVARCHAR(50) | No | Application category |
| ApplicantName | NVARCHAR(200) | No | Applicant name |
| ApplicantPhone | NVARCHAR(20) | No | Applicant phone |
| ApplicantEmail | NVARCHAR(254) | Yes | Applicant email |
| ApplicationData | NVARCHAR(MAX) | Yes | Structured application data |
| Status | NVARCHAR(30) | No | Application status |
| SubmittedAt | DATETIME2(0) | Yes | Submission timestamp |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| UpdatedAt | DATETIME2(0) | Yes | Last update |

Constraints:

- PK: Id
- UNIQUE: ApplicationNumber
- FK: CitizenId → Identity.Citizens.Id
- Index: Status
- Index: ApplicationType
- Index: SubmittedAt

ApplicationData must be validated against the relevant application type. Do not use it as an unrestricted replacement for structured database fields.

## Table 4: Registration.ApplicationDocuments

Purpose: Stores metadata and references for documents submitted with applications.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| ApplicationId | BIGINT | No | FK to CitizenApplications |
| DocumentType | NVARCHAR(50) | No | Document category |
| FileName | NVARCHAR(255) | No | Original filename |
| StorageKey | NVARCHAR(1000) | No | Secure storage reference |
| ContentType | NVARCHAR(150) | Yes | MIME type |
| FileSize | BIGINT | No | File size in bytes |
| FileHash | NVARCHAR(256) | Yes | Integrity hash |
| UploadedAt | DATETIME2(0) | No | Upload timestamp |
| UploadedBy | BIGINT | Yes | System user reference, if applicable |

Constraints:

- PK: Id
- FK: ApplicationId → Registration.CitizenApplications.Id
- Index: ApplicationId
- Store files in secure object/file storage, not directly as database binary data by default.

## Table 5: Registration.ApplicationReviews

Purpose: Stores application review and decision history.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| ApplicationId | BIGINT | No | FK to CitizenApplications |
| ReviewerUserId | BIGINT | No | FK to Auth.Users |
| ReviewStatus | NVARCHAR(30) | No | Review decision |
| Remarks | NVARCHAR(1000) | Yes | Reviewer remarks |
| ReviewedAt | DATETIME2(0) | No | Review timestamp |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |

Constraints:

- PK: Id
- FK: ApplicationId → Registration.CitizenApplications.Id
- FK: ReviewerUserId → Auth.Users.Id
- Index: ApplicationId
- Index: ReviewerUserId
- Index: ReviewedAt

---

# 4.3 Auth Schema

## Table 6: Auth.Users

Purpose: Stores system users such as administrators, officers, and authorized institutional operators.

Citizens do not require a separate Users record for ordinary citizen authentication.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitizenId | BIGINT | Yes | Optional FK to Citizens |
| OrganizationId | BIGINT | Yes | Optional FK to Organizations |
| FullName | NVARCHAR(200) | No | User name |
| Email | NVARCHAR(254) | No | Login email |
| PhoneNumber | NVARCHAR(20) | Yes | Contact phone |
| PasswordHash | NVARCHAR(500) | No | Password hash |
| Status | NVARCHAR(30) | No | Account status |
| IsEmailVerified | BIT | No | Email verification |
| IsMfaEnabled | BIT | No | MFA status |
| LastLoginAt | DATETIME2(0) | Yes | Last successful login |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| UpdatedAt | DATETIME2(0) | Yes | Update timestamp |

Constraints:

- PK: Id
- FK: CitizenId → Identity.Citizens.Id
- FK: OrganizationId → Organization.Organizations.Id
- UNIQUE: Email
- Index: OrganizationId
- PasswordHash must never contain plaintext passwords.

MFA secrets and recovery codes require additional secure storage design if MFA is implemented.

## Table 7: Auth.Roles

Purpose: Stores system authorization roles.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| Name | NVARCHAR(100) | No | Role name |
| Description | NVARCHAR(500) | Yes | Role description |
| IsSystemRole | BIT | No | Protected system role |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |

Constraints:

- PK: Id
- UNIQUE: Name

Examples:

- ADMIN
- OFFICER
- CITIZEN (only if needed for system authorization)
- ORGANIZATION_USER

Do not create duplicate role definitions.

## Table 8: Auth.UserRoles

Purpose: Implements many-to-many relationships between Users and Roles.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| UserId | BIGINT | No | FK to Users |
| RoleId | BIGINT | No | FK to Roles |
| AssignedAt | DATETIME2(0) | No | Assignment timestamp |
| AssignedBy | BIGINT | Yes | Assigning user reference |

Constraints:

- Composite PK: UserId + RoleId
- FK: UserId → Auth.Users.Id
- FK: RoleId → Auth.Roles.Id
- Index: RoleId

## Table 9: Auth.RefreshTokens

Purpose: Stores refresh token records for system-user authentication.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| UserId | BIGINT | No | FK to Users |
| TokenHash | NVARCHAR(256) | No | Hashed refresh token |
| ExpiresAt | DATETIME2(0) | No | Expiration timestamp |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| RevokedAt | DATETIME2(0) | Yes | Revocation timestamp |
| ReplacedByTokenId | BIGINT | Yes | Replacement token reference |
| CreatedByIp | NVARCHAR(64) | Yes | Creation IP |
| RevokedByIp | NVARCHAR(64) | Yes | Revocation IP |

Constraints:

- PK: Id
- FK: UserId → Auth.Users.Id
- Self-referencing FK: ReplacedByTokenId → Auth.RefreshTokens.Id
- UNIQUE: TokenHash
- Index: UserId
- Index: ExpiresAt

Refresh token rotation and revocation must be enforced by the authentication service.

Citizen OTP authentication is separate from this system-user refresh-token mechanism.

---

# 4.4 Organization Schema

## Table 10: Organization.Organizations

Purpose: Stores institutions registered with the CitiPass platform.

Examples: Hospitals, universities, government organizations, and other approved service providers.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| OrganizationCode | NVARCHAR(50) | No | Unique organization identifier |
| Name | NVARCHAR(250) | No | Organization name |
| OrganizationType | NVARCHAR(50) | No | Organization category |
| RegistrationNumber | NVARCHAR(100) | Yes | Official registration reference |
| Email | NVARCHAR(254) | Yes | Contact email |
| PhoneNumber | NVARCHAR(20) | Yes | Contact phone |
| Address | NVARCHAR(500) | Yes | Organization address |
| Status | NVARCHAR(30) | No | Approval/active status |
| ApiBaseUrl | NVARCHAR(1000) | Yes | Registered API endpoint |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| UpdatedAt | DATETIME2(0) | Yes | Update timestamp |
| ApprovedAt | DATETIME2(0) | Yes | Approval timestamp |
| ApprovedBy | BIGINT | Yes | Approving system user |

Constraints:

- PK: Id
- UNIQUE: OrganizationCode
- Unique RegistrationNumber only when present and required by business rules.
- Index: OrganizationType
- Index: Status

Do not store API client secrets or passwords in plaintext in this table.

Organization approval and registration review use this existing table and the existing registration workflow. Do not create duplicate organization tables.

Institution staff management is outside the CitiPass baseline scope.

---

# 4.5 Card Schema

## Table 11: Card.Cards

Purpose: Stores physical and digital card records.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitizenId | BIGINT | No | FK to Citizens |
| CardNumber | NVARCHAR(50) | No | Unique card number |
| CardType | NVARCHAR(30) | No | Physical or Digital |
| Status | NVARCHAR(30) | No | Card status |
| IssuedAt | DATETIME2(0) | Yes | Issuance timestamp |
| ExpiresAt | DATETIME2(0) | Yes | Expiration timestamp |
| RevokedAt | DATETIME2(0) | Yes | Revocation timestamp |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| UpdatedAt | DATETIME2(0) | Yes | Last update |

Constraints:

- PK: Id
- FK: CitizenId → Identity.Citizens.Id
- UNIQUE: CardNumber
- Index: CitizenId
- Index: Status
- Index: CardType

Physical and digital cards must have separate lifecycle rules.

## Table 12: Card.CardCredentials

Purpose: Stores digital card credentials and QR verification references.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CardId | BIGINT | No | FK to Cards |
| CredentialType | NVARCHAR(30) | No | Credential category |
| CredentialIdentifier | NVARCHAR(100) | No | Credential reference |
| CredentialHash | NVARCHAR(256) | No | Protected credential hash |
| IssuedAt | DATETIME2(0) | No | Issuance timestamp |
| ExpiresAt | DATETIME2(0) | Yes | Expiration timestamp |
| RevokedAt | DATETIME2(0) | Yes | Revocation timestamp |
| Status | NVARCHAR(30) | No | Credential status |

Constraints:

- PK: Id
- FK: CardId → Card.Cards.Id
- UNIQUE: CredentialIdentifier
- Index: CardId
- Index: Status

QR verification must not expose NID, phone number, date of birth, or other sensitive personal information.

## Table 13: Card.CardStatusHistory

Purpose: Stores card status transition history.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CardId | BIGINT | No | FK to Cards |
| PreviousStatus | NVARCHAR(30) | Yes | Previous status |
| NewStatus | NVARCHAR(30) | No | New status |
| ChangedBy | BIGINT | Yes | System user reference |
| Reason | NVARCHAR(500) | Yes | Status change reason |
| ChangedAt | DATETIME2(0) | No | Change timestamp |

Constraints:

- PK: Id
- FK: CardId → Card.Cards.Id
- FK: ChangedBy → Auth.Users.Id, if user-based
- Index: CardId
- Index: ChangedAt

---

# 4.6 Linking Schema

## Table 14: Linking.CitizenInstitutionLinks

Purpose: Stores verified relationships between citizens and approved institutions.

The citizen must confirm the linking request using OTP.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitizenId | BIGINT | No | FK to Citizens |
| OrganizationId | BIGINT | No | FK to Organizations |
| LinkType | NVARCHAR(50) | No | Relationship category |
| Status | NVARCHAR(30) | No | Link status |
| RequestedAt | DATETIME2(0) | No | Request timestamp |
| VerifiedAt | DATETIME2(0) | Yes | OTP verification timestamp |
| LinkedAt | DATETIME2(0) | Yes | Successful linking timestamp |
| RevokedAt | DATETIME2(0) | Yes | Revocation timestamp |
| RevocationReason | NVARCHAR(500) | Yes | Revocation reason |

Constraints:

- PK: Id
- FK: CitizenId → Identity.Citizens.Id
- FK: OrganizationId → Organization.Organizations.Id
- Index: CitizenId
- Index: OrganizationId
- Index: Status

Business Rules:

1. Only approved organizations can initiate linking.
2. A citizen must verify the request through OTP.
3. Invalid OTP must not create an active link.
4. Duplicate active links for the same citizen and organization must be prevented.
5. A citizen can revoke an existing link.
6. Historical revoked links should be retained.

Use an appropriate filtered unique index to prevent duplicate active links.

OTP verification proves control of the registered phone and confirms the linking action. It does not automatically grant unrestricted access to sensitive records.

No separate consent-management table is included in this baseline.

---

# 4.7 Integration Schema

## Table 15: Integration.IntegrationLogs

Purpose: Records communication and execution details for external institution API integrations.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| OrganizationId | BIGINT | Yes | FK to Organizations |
| CorrelationId | NVARCHAR(100) | Yes | Request correlation ID |
| IntegrationType | NVARCHAR(50) | No | Integration category |
| Endpoint | NVARCHAR(1000) | Yes | External endpoint |
| HttpMethod | NVARCHAR(10) | Yes | HTTP method |
| RequestTimestamp | DATETIME2(0) | No | Request timestamp |
| ResponseTimestamp | DATETIME2(0) | Yes | Response timestamp |
| HttpStatusCode | INT | Yes | HTTP response status |
| IsSuccessful | BIT | No | Success indicator |
| ErrorCode | NVARCHAR(100) | Yes | Error code |
| ErrorMessage | NVARCHAR(2000) | Yes | Sanitized error message |
| DurationMs | BIGINT | Yes | Execution duration |

Constraints:

- PK: Id
- FK: OrganizationId → Organization.Organizations.Id
- Index: OrganizationId
- Index: CorrelationId
- Index: RequestTimestamp
- Index: IsSuccessful

Do not store passwords, access tokens, refresh tokens, OTPs, or sensitive personal data in integration logs.

Request and response bodies should not be stored by default.

---

# 4.8 Notification Schema

## Table 16: Notification.Notifications

Purpose: Stores logical notification records for citizens or system users.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitizenId | BIGINT | Yes | FK to Citizens |
| UserId | BIGINT | Yes | FK to Users |
| Title | NVARCHAR(200) | No | Notification title |
| Message | NVARCHAR(2000) | No | Notification message |
| NotificationType | NVARCHAR(50) | No | Notification category |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |

Constraints:

- PK: Id
- FK: CitizenId → Identity.Citizens.Id
- FK: UserId → Auth.Users.Id
- Index: CitizenId
- Index: UserId
- Index: CreatedAt

Define the valid recipient rules. A notification should have an appropriate recipient rather than an ambiguous target.

## Table 17: Notification.NotificationDeliveries

Purpose: Tracks individual notification delivery attempts.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| NotificationId | BIGINT | No | FK to Notifications |
| Channel | NVARCHAR(30) | No | Email or Push |
| Recipient | NVARCHAR(254) | No | Delivery destination |
| Status | NVARCHAR(30) | No | Delivery status |
| ProviderMessageId | NVARCHAR(200) | Yes | Provider reference |
| AttemptCount | INT | No | Number of attempts |
| SentAt | DATETIME2(0) | Yes | Successful send time |
| FailedAt | DATETIME2(0) | Yes | Failure time |
| ErrorMessage | NVARCHAR(1000) | Yes | Sanitized failure details |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |

Constraints:

- PK: Id
- FK: NotificationId → Notification.Notifications.Id
- Index: NotificationId
- Index: Status

Version 1 notification channels:

- Email
- Push Notification

SMS and in-app notification delivery are excluded from the initial scope.

## Table 18: Notification.DeviceTokens

Purpose: Stores registered device push-notification tokens.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| CitizenId | BIGINT | Yes | FK to Citizens |
| UserId | BIGINT | Yes | FK to Users |
| DeviceTokenEncrypted | NVARCHAR(2000) | No | Encrypted push token |
| DevicePlatform | NVARCHAR(30) | No | Android, iOS, Web |
| IsActive | BIT | No | Active status |
| CreatedAt | DATETIME2(0) | No | Registration timestamp |
| LastUsedAt | DATETIME2(0) | Yes | Last usage timestamp |
| RevokedAt | DATETIME2(0) | Yes | Revocation timestamp |

Constraints:

- PK: Id
- FK: CitizenId → Identity.Citizens.Id
- FK: UserId → Auth.Users.Id
- Index: CitizenId
- Index: UserId
- Index: IsActive

Define whether the token belongs to a citizen or system user. Enforce the chosen recipient rule.

---

# 4.9 Audit Schema

## Table 19: Audit.AuditLogs

Purpose: Records important business and administrative activities.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| ActorUserId | BIGINT | Yes | FK to Users |
| ActorCitizenId | BIGINT | Yes | FK to Citizens |
| Action | NVARCHAR(100) | No | Action performed |
| EntityName | NVARCHAR(150) | Yes | Affected entity |
| EntityId | NVARCHAR(100) | Yes | Affected record identifier |
| Description | NVARCHAR(1000) | Yes | Activity description |
| IpAddress | NVARCHAR(64) | Yes | Source IP |
| UserAgent | NVARCHAR(500) | Yes | Client information |
| CorrelationId | NVARCHAR(100) | Yes | Request correlation ID |
| CreatedAt | DATETIME2(0) | No | Event timestamp |

Constraints:

- PK: Id
- FK: ActorUserId → Auth.Users.Id
- FK: ActorCitizenId → Identity.Citizens.Id
- Index: ActorUserId
- Index: ActorCitizenId
- Index: Action
- Index: CreatedAt
- Index: EntityName + EntityId

Audit logs should be append-only from normal application workflows.

Avoid storing passwords, OTPs, tokens, or unnecessary sensitive personal information.

## Table 20: Audit.AuthenticationEvents

Purpose: Records authentication-related events.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| UserId | BIGINT | Yes | FK to Users |
| CitizenId | BIGINT | Yes | FK to Citizens |
| AuthenticationMethod | NVARCHAR(30) | No | Password or OTP |
| EventType | NVARCHAR(50) | No | Login, logout, failure, etc. |
| IsSuccessful | BIT | No | Success indicator |
| IpAddress | NVARCHAR(64) | Yes | Source IP |
| UserAgent | NVARCHAR(500) | Yes | Client details |
| FailureReason | NVARCHAR(500) | Yes | Sanitized failure reason |
| CreatedAt | DATETIME2(0) | No | Event timestamp |

Constraints:

- PK: Id
- FK: UserId → Auth.Users.Id
- FK: CitizenId → Identity.Citizens.Id
- Index: UserId
- Index: CitizenId
- Index: CreatedAt
- Index: IsSuccessful

Do not store actual OTP values or authentication secrets.

## Table 21: Audit.SecurityEvents

Purpose: Records security-related events and suspicious activities.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| UserId | BIGINT | Yes | FK to Users |
| CitizenId | BIGINT | Yes | FK to Citizens |
| EventType | NVARCHAR(100) | No | Security event type |
| Severity | NVARCHAR(30) | No | Severity level |
| Description | NVARCHAR(1000) | Yes | Event details |
| IpAddress | NVARCHAR(64) | Yes | Source IP |
| CorrelationId | NVARCHAR(100) | Yes | Correlation reference |
| IsResolved | BIT | No | Resolution status |
| ResolvedAt | DATETIME2(0) | Yes | Resolution timestamp |
| ResolvedBy | BIGINT | Yes | Resolving user |
| CreatedAt | DATETIME2(0) | No | Event timestamp |

Constraints:

- PK: Id
- FK: UserId → Auth.Users.Id
- FK: CitizenId → Identity.Citizens.Id
- FK: ResolvedBy → Auth.Users.Id
- Index: Severity
- Index: EventType
- Index: IsResolved
- Index: CreatedAt

---

# 4.10 System Schema

## Table 22: System.SystemSettings

Purpose: Stores configurable system-level settings.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| SettingKey | NVARCHAR(150) | No | Unique setting key |
| SettingValue | NVARCHAR(MAX) | Yes | Setting value |
| DataType | NVARCHAR(30) | No | Value data type |
| Description | NVARCHAR(500) | Yes | Setting description |
| IsEncrypted | BIT | No | Whether value is encrypted |
| UpdatedBy | BIGINT | Yes | Updating user |
| UpdatedAt | DATETIME2(0) | Yes | Update timestamp |

Constraints:

- PK: Id
- UNIQUE: SettingKey
- FK: UpdatedBy → Auth.Users.Id

Do not use this table as a replacement for a secure secret manager. Database connection passwords, API client secrets, signing keys, and encryption keys must remain in an appropriate secret-management system.

## Table 23: System.ReferenceData

Purpose: Stores configurable reference and lookup data.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| Id | BIGINT IDENTITY | No | Primary Key |
| Category | NVARCHAR(100) | No | Reference category |
| Code | NVARCHAR(100) | No | Reference code |
| DisplayName | NVARCHAR(200) | No | Display name |
| Description | NVARCHAR(500) | Yes | Description |
| ParentId | BIGINT | Yes | Optional self-reference |
| SortOrder | INT | No | Display order |
| IsActive | BIT | No | Active status |
| CreatedAt | DATETIME2(0) | No | Creation timestamp |
| UpdatedAt | DATETIME2(0) | Yes | Update timestamp |

Constraints:

- PK: Id
- FK: ParentId → System.ReferenceData.Id
- UNIQUE: Category + Code
- Index: Category
- Index: ParentId
- Index: IsActive

Reference data can represent configurable lookup values such as organization types and other approved categories. Do not duplicate security-critical or application-controlled enum definitions without a clear reason.

---

# 5. Relationship Summary

The following relationships are proposed based on the table definitions above.

| Parent Table | Child Table | Relationship |
|---|---|---|
| Citizens | CitizenGovernmentIdentities | One-to-Many |
| Citizens | CitizenApplications | One-to-Many, optional application ownership |
| Citizens | Users | One-to-Many or One-to-One, optional association |
| Organizations | Users | One-to-Many |
| Users | Roles | Many-to-Many through UserRoles |
| Users | RefreshTokens | One-to-Many |
| CitizenApplications | ApplicationDocuments | One-to-Many |
| CitizenApplications | ApplicationReviews | One-to-Many |
| Users | ApplicationReviews | One-to-Many |
| Citizens | Cards | One-to-Many |
| Cards | CardCredentials | One-to-Many |
| Cards | CardStatusHistory | One-to-Many |
| Citizens | CitizenInstitutionLinks | One-to-Many |
| Organizations | CitizenInstitutionLinks | One-to-Many |
| Organizations | IntegrationLogs | One-to-Many |
| Citizens | Notifications | One-to-Many |
| Users | Notifications | One-to-Many |
| Notifications | NotificationDeliveries | One-to-Many |
| Citizens | DeviceTokens | One-to-Many |
| Users | DeviceTokens | One-to-Many |
| Users | AuditLogs | One-to-Many |
| Citizens | AuditLogs | One-to-Many |
| Users | AuthenticationEvents | One-to-Many |
| Citizens | AuthenticationEvents | One-to-Many |
| Users | SecurityEvents | One-to-Many |
| Citizens | SecurityEvents | One-to-Many |
| Users | SystemSettings | One-to-Many |
| Users | SecurityEvents (ResolvedBy) | One-to-Many |
| ReferenceData | ReferenceData | Self-referencing |

All foreign keys must be implemented explicitly.

Avoid cascade deletion for historical, financial, security, authentication, and audit records. Prefer Restrict or NoAction where deleting a parent would destroy important history. Use cascade deletion only where the business rules explicitly permit it.

---

# 6. Authentication and Security Decisions

## Citizen Authentication

- Citizens authenticate using CitiPass Number or registered phone plus OTP.
- Citizens do not require a separate Users record.
- Citizen identity is maintained in Identity.Citizens.
- OTP must be delivered through the registered phone.
- OTP validation must be time-limited and rate-limited.
- OTP values must never be logged or stored as plaintext.

The baseline 23-table design does not currently include a dedicated OTP challenge table. The implementation must explicitly decide whether OTP challenges are handled by a trusted external OTP provider or whether a dedicated persistent OTP storage mechanism is required. Do not silently store OTPs in AuthenticationEvents.

## System User Authentication

- Admins and officers use email/password authentication.
- Passwords must be hashed using a suitable password-hashing algorithm.
- JWT access tokens must have controlled expiration.
- Refresh tokens must be securely stored as hashes.
- Refresh token rotation and revocation must be supported.
- MFA should be supported for privileged accounts.

## Institution Authentication

Institution-to-system authentication should use a suitable machine-to-machine authentication mechanism, such as OAuth 2.0 Client Credentials.

Institution client secrets must be stored in a secure secret-management system, not plaintext database columns.

---

# 7. Important Business Rules

1. CitiPass is the central identity and service-integration platform.
2. Institutions retain their own operational databases.
3. CitiPass must not duplicate hospital or university operational records.
4. An institution must be approved before using authorized integrations.
5. A citizen must verify an institution-linking request through OTP.
6. Duplicate active links for the same citizen and organization must be prevented.
7. Citizens may revoke institution links.
8. A link does not automatically grant unlimited access to sensitive data.
9. Data access must enforce identity, active link, purpose, scope, permission, and applicable legal basis.
10. Physical and digital cards have distinct lifecycles.
11. QR codes expose only the minimum information required for verification.
12. Historical card, application, audit, and security events must be retained according to the applicable retention policy.
13. Citizen profile data and official institution records must have clear ownership.
14. Citizens can view connected service information but cannot directly modify official institution records.
15. Corrections to official records must follow the relevant institution's authorized review process.

---

# 8. EF Core Implementation Requirements

When implementing these tables in EF Core:

1. Create entity classes inside `citipassBD.DAL/Entities/`.
2. Keep `AppDbContext.cs` inside the existing `EF/` folder.
3. Create one `IEntityTypeConfiguration<T>` class per entity inside `EF/Configurations/`.
4. Map each entity to its correct SQL Server schema and table.
5. Configure primary keys, foreign keys, indexes, unique constraints, and delete behaviors explicitly.
6. Use appropriate navigation properties.
7. Avoid duplicating relationships through conflicting configurations.
8. Use decimal/string/DateTime mappings consistently with this specification.
9. Keep database-specific code inside DAL.
10. Do not put business logic in DAL entities.

Repository Interfaces and Implementations must follow the existing project architecture. Do not move them without explicit instruction.

---

# 9. Migration and Database Validation

Before applying the initial migration:

- Verify all 23 table definitions.
- Verify all 10 schema names.
- Verify all primary keys.
- Verify all foreign keys.
- Verify all unique constraints.
- Verify all indexes.
- Verify nullable and non-nullable properties.
- Verify enum persistence strategy.
- Verify delete behaviors.

After migration:

- Confirm that all 10 schemas exist.
- Confirm that all 23 tables exist.
- Confirm that relationships are correct.
- Confirm that unique constraints reject duplicate values.
- Confirm that invalid foreign keys are rejected.
- Confirm that migration can be applied successfully.

---

# 10. Items Requiring Final Business Approval

The following details are proposed and must not be treated as previously finalized decisions.

1. Exact columns and SQL types for all 23 tables.
2. Whether all primary keys should use BIGINT IDENTITY.
3. Whether CitizenGovernmentIdentities permits multiple identities of the same type per citizen.
4. Whether Users can be associated with multiple organizations.
5. Whether a CitizenApplication can exist before a Citizen record is created.
6. Exact application types and application status values.
7. Exact card types, card statuses, and credential lifecycle.
8. Whether multiple active cards of the same type are permitted.
9. Exact institution linking types and statuses.
10. OTP challenge persistence and verification design.
11. MFA secret and recovery-code persistence.
12. Exact notification recipient and delivery rules.
13. Device token ownership and uniqueness rules.
14. Data retention and archival policies.
15. Whether additional permission/scope tables are required in a later phase.

Do not add tables beyond the 23-table baseline without explicit approval.

---

# 11. Instructions for Antigravity

This document is the proposed database design baseline for CitiPass BD.

Before implementation:

1. Read this entire document.
2. Inspect the existing solution and source code.
3. Identify existing entity classes and project conventions.
4. Report any conflicts between this specification and existing source code.
5. Do not silently invent missing business rules.
6. Keep proposed decisions distinguishable from approved decisions.
7. Do not change the existing architecture.
8. Implement only the task explicitly requested by the user.

The first implementation task will be creating the 23 entity classes in `citipassBD.DAL/Entities/`.

Do not implement repositories, EF configurations, migrations, or other tasks until separately instructed.

**End of Proposed Baseline v1.0**