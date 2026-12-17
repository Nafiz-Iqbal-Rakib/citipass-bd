# CitiPass BD
# Database Schema Specification
**Version:** v1.1 (Updated Baseline — Pending Final Enum & Open-Item Approval)  
**Supersedes:** `CitiPass_Database_Schema_v1.md` (Proposed Baseline v1.0)  
**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core  
**Architecture:** Modular Monolith + Layered Architecture (`citipassBD`, `citipassBD.BLL`, `citipassBD.DAL`)  
**Total Schemas:** 10  
**Total Baseline Tables:** 23

---

# 1. Decision Status Legend

Throughout this specification, items are explicitly categorized as:

- **[APPROVED]**: Finalized architectural and schema decisions approved for implementation.
- **[PROPOSED]**: Recommended baseline details (such as proposed C# enum members) awaiting your final sign-off.
- **[UNRESOLVED]**: Open questions requiring explicit business/technical confirmation before or during implementation.

---

# 2. Approved Architectural & Database Decisions

1. **Enum Strategy [APPROVED]:** Use C# enums with EF Core string conversion (`HasConversion<string>()`). SQL Server stores enum values as `NVARCHAR`.
2. **Citizen & Linking OTP Storage [APPROVED]:**
   - Citizens authenticate using **`CitiPassNumber + OTP`** as the primary login method. The system retrieves the citizen's registered `PhoneNumber` using `CitiPassNumber` and sends the OTP to that number.
   - Phone number alone must **not** be used to identify a citizen account (multiple citizens, including family members, may share a phone number).
   - OTP challenges will use **Redis / Distributed Cache** (not an in-memory cache). Do **not** add an OTP table in this phase.
3. **MFA Deferred [APPROVED]:** MFA implementation is deferred to a later security phase. Do **not** add MFA tables or invent secret-storage columns now (`Auth.Users.IsMfaEnabled` remains as a baseline flag).
4. **Organization OAuth Client Mapping [APPROVED]:** Add a nullable `ClientId` (`NVARCHAR(150)`) column to `Organization.Organizations` with a filtered unique index (`WHERE ClientId IS NOT NULL`) for institution OAuth 2.0 client mapping. Client secrets must **never** be stored as plaintext in the database.
5. **Default Foreign Key Delete Behavior [APPROVED]:** Use `DeleteBehavior.NoAction` as the default for all foreign keys. `DeleteBehavior.Cascade` is allowed only for strictly owned child/junction records where explicitly documented.
6. **Normalized Non-Unique Citizen Phone [APPROVED]:** `Identity.Citizens.PhoneNumber` must be normalized to **E.164** format before storage and indexed with a **non-unique** index for lookup. It must **not** have a `UNIQUE` constraint or unique index, as multiple citizens (including family members) may share the same phone number. `CitiPassNumber` remains `UNIQUE` as the primary citizen identifier.
7. **Users ↔ Citizens 1:1 Optional Association [APPROVED]:** `Auth.Users.CitizenId` is nullable and enforced as unique when not null via a filtered unique index (`WHERE CitizenId IS NOT NULL`).
8. **One Identity Record per Type per Citizen [APPROVED]:** `Identity.CitizenGovernmentIdentities` enforces a unique constraint on `(CitizenId, IdentityType)` in addition to `(IdentityType, IdentifierHash)`.
9. **One Active Card per CardType [APPROVED]:** A citizen may have at most one `Active` card per `CardType`, enforced via a filtered unique index on `Card.Cards(CitizenId, CardType) WHERE Status = 'Active'`.
10. **Institution Link Deduplication [APPROVED]:** `Linking.CitizenInstitutionLinks` prevents duplicate `Active` or `Pending` links for `(CitizenId, OrganizationId, LinkType)` via a filtered unique index (`WHERE Status IN ('Pending', 'Active')`). Historical `Revoked` / `Rejected` links are retained.
11. **DeviceToken Uniqueness via Hash [APPROVED]:** `Notification.DeviceTokens` includes `TokenHash` (`NVARCHAR(256)`) with a `UNIQUE` constraint to prevent duplicate device token registrations.
12. **Dual-Identity `CHECK` Constraints [APPROVED]:**
    - `Notification.Notifications` and `Notification.DeviceTokens` enforce **exactly one** of `CitizenId` or `UserId` via `CHECK` constraint:
      `(CitizenId IS NOT NULL AND UserId IS NULL) OR (CitizenId IS NULL AND UserId IS NOT NULL)`.
    - Audit tables (`AuditLogs`, `AuthenticationEvents`, `SecurityEvents`) enforce **at most one** actor/subject (`NOT (UserId IS NOT NULL AND CitizenId IS NOT NULL)` / `NOT (ActorUserId IS NOT NULL AND ActorCitizenId IS NOT NULL)`) so unauthenticated/system events can still have both null without allowing conflicting dual actors. *(See Section 11 for confirmation.)*
13. **Missing User-Reference Foreign Keys Added [APPROVED]:**
    - `Registration.ApplicationDocuments.UploadedBy` → `Auth.Users.Id` (`NoAction`)
    - `Auth.UserRoles.AssignedBy` → `Auth.Users.Id` (`NoAction`)
    - `Organization.Organizations.ApprovedBy` → `Auth.Users.Id` (`NoAction`)
14. **23-Table Baseline Preserved [APPROVED]:** Keep the existing 23 tables across 10 schemas. Do not add new tables without explicit approval.
15. **DAL Entity Namespace & Migration [APPROVED]:** Use `citipassBD.DAL/Entities/` (`namespace citipassBD.DAL.Entities`) instead of `Model/`. Migrate the existing `citipassBD.DAL/Model/User.cs` into `citipassBD.DAL/Entities/User.cs`.

---

# 3. Database Design Principles & Scope

CitiPass BD is a centralized citizen identity and public-service integration platform. It is **not** a hospital, university, banking, or departmental operational system. External institutions retain their own databases and operational records.

## Scope Exclusions
Do not create tables for: hospital appointments, medical prescriptions, diagnoses, lab results, medical history, hospital billing, university student management, institution staff management, or external institution operational records.

## Schema Overview (10 Schemas, 23 Tables)

| SQL Schema | Tables | Count |
|---|---|---|
| `Identity` | `Citizens`, `CitizenGovernmentIdentities` | 2 |
| `Registration` | `CitizenApplications`, `ApplicationDocuments`, `ApplicationReviews` | 3 |
| `Auth` | `Users`, `Roles`, `UserRoles`, `RefreshTokens` | 4 |
| `Organization` | `Organizations` | 1 |
| `Card` | `Cards`, `CardCredentials`, `CardStatusHistory` | 3 |
| `Linking` | `CitizenInstitutionLinks` | 1 |
| `Integration` | `IntegrationLogs` | 1 |
| `Notification` | `Notifications`, `NotificationDeliveries`, `DeviceTokens` | 3 |
| `Audit` | `AuditLogs`, `AuthenticationEvents`, `SecurityEvents` | 3 |
| `System` | `SystemSettings`, `ReferenceData` | 2 |
| **Total** | | **23** |

---

# 4. Common Database Conventions

- **Primary Keys [APPROVED]:** `BIGINT IDENTITY(1,1)` for all single-column PKs (`Auth.UserRoles` uses composite PK `(UserId, RoleId)`).
- **Date and Time [APPROVED]:** `DATETIME2(0)` storing UTC timestamps (`CreatedAt`, `UpdatedAt`, `VerifiedAt`, `ExpiresAt`, `RevokedAt`, etc.).
- **Boolean Fields [APPROVED]:** SQL Server `BIT`.
- **Text Fields [APPROVED]:** `NVARCHAR` for Unicode text; `NVARCHAR(MAX)` only where variable-length structured/configuration content requires it.
- **Enums [APPROVED]:** C# `enum` properties mapped via EF Core string conversion (`HasConversion<string>()`) to `NVARCHAR(30)` or `NVARCHAR(50)`.
- **Audit Columns [APPROVED]:** Applied where appropriate; audit/event tables use their own event timestamps and actor references.

---

# 5. Detailed Table Specifications (All 23 Tables)

---

## 5.1 `Identity` Schema

### Table 1: `Identity.Citizens`
Purpose: Stores the central identity profile of registered citizens.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitiPassNumber` | `NVARCHAR(50)` | No | Unique citizen identifier |
| `FullName` | `NVARCHAR(200)` | No | Citizen's full name |
| `DateOfBirth` | `DATE` | Yes | Date of birth |
| `Gender` | `NVARCHAR(30)` | Yes | Enum: `Gender` |
| `PhoneNumber` | `NVARCHAR(20)` | No | Registered phone (E.164 normalized) |
| `Email` | `NVARCHAR(254)` | Yes | Email address |
| `PresentAddress` | `NVARCHAR(500)` | Yes | Present address |
| `PermanentAddress` | `NVARCHAR(500)` | Yes | Permanent address |
| `ProfilePhotoUrl` | `NVARCHAR(1000)` | Yes | Photo reference |
| `Status` | `NVARCHAR(30)` | No | Enum: `CitizenStatus` |
| `IsPhoneVerified` | `BIT` | No | Phone verification status |
| `RegisteredAt` | `DATETIME2(0)` | No | Registration timestamp (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Record creation (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Last update (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `UNIQUE`: `CitiPassNumber` (primary citizen identifier)
- `Index`: `PhoneNumber` (non-unique lookup index; E.164 normalized; shared phone numbers allowed) **[APPROVED]**
- `Index`: `Email`

---

### Table 2: `Identity.CitizenGovernmentIdentities`
Purpose: Stores references to a citizen's verified government identities.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitizenId` | `BIGINT` | No | FK → `Identity.Citizens.Id` |
| `IdentityType` | `NVARCHAR(50)` | No | Enum: `GovernmentIdentityType` |
| `IdentifierEncrypted` | `NVARCHAR(1000)` | No | Encrypted identifier |
| `IdentifierHash` | `NVARCHAR(256)` | No | Searchable protected hash |
| `IssuingAuthority` | `NVARCHAR(200)` | Yes | Issuing authority |
| `IsVerified` | `BIT` | No | Verification status |
| `VerifiedAt` | `DATETIME2(0)` | Yes | Verification timestamp (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Update timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `UNIQUE`: `(CitizenId, IdentityType)` **[APPROVED]**
- `UNIQUE`: `(IdentityType, IdentifierHash)`
- `Index`: `CitizenId`

---

## 5.2 `Registration` Schema

### Table 3: `Registration.CitizenApplications`
Purpose: Stores citizen registration and other supported application requests.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `ApplicationNumber` | `NVARCHAR(50)` | No | Unique application number |
| `CitizenId` | `BIGINT` | Yes | FK → `Identity.Citizens.Id` (optional) |
| `ApplicationType` | `NVARCHAR(50)` | No | Enum: `ApplicationType` |
| `ApplicantName` | `NVARCHAR(200)` | No | Applicant name |
| `ApplicantPhone` | `NVARCHAR(20)` | No | Applicant phone |
| `ApplicantEmail` | `NVARCHAR(254)` | Yes | Applicant email |
| `ApplicationData` | `NVARCHAR(MAX)` | Yes | Structured application payload |
| `Status` | `NVARCHAR(30)` | No | Enum: `ApplicationStatus` |
| `SubmittedAt` | `DATETIME2(0)` | Yes | Submission timestamp (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Last update (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `UNIQUE`: `ApplicationNumber`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `Index`: `CitizenId`, `Status`, `ApplicationType`, `SubmittedAt`

---

### Table 4: `Registration.ApplicationDocuments`
Purpose: Stores metadata and references for documents submitted with applications.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `ApplicationId` | `BIGINT` | No | FK → `Registration.CitizenApplications.Id` |
| `DocumentType` | `NVARCHAR(50)` | No | Enum: `DocumentType` |
| `FileName` | `NVARCHAR(255)` | No | Original filename |
| `StorageKey` | `NVARCHAR(1000)` | No | Secure storage reference |
| `ContentType` | `NVARCHAR(150)` | Yes | MIME type |
| `FileSize` | `BIGINT` | No | File size in bytes |
| `FileHash` | `NVARCHAR(256)` | Yes | Integrity hash |
| `UploadedAt` | `DATETIME2(0)` | No | Upload timestamp (UTC) |
| `UploadedBy` | `BIGINT` | Yes | FK → `Auth.Users.Id` (optional) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `ApplicationId` → `Registration.CitizenApplications.Id` (`NoAction` — preserves application audit trail)
- `FK`: `UploadedBy` → `Auth.Users.Id` (`NoAction`) **[APPROVED]**
- `Index`: `ApplicationId`, `UploadedBy`

---

### Table 5: `Registration.ApplicationReviews`
Purpose: Stores application review and decision history.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `ApplicationId` | `BIGINT` | No | FK → `Registration.CitizenApplications.Id` |
| `ReviewerUserId` | `BIGINT` | No | FK → `Auth.Users.Id` |
| `ReviewStatus` | `NVARCHAR(30)` | No | Enum: `ReviewStatus` |
| `Remarks` | `NVARCHAR(1000)` | Yes | Reviewer remarks |
| `ReviewedAt` | `DATETIME2(0)` | No | Review timestamp (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `ApplicationId` → `Registration.CitizenApplications.Id` (`NoAction`)
- `FK`: `ReviewerUserId` → `Auth.Users.Id` (`NoAction`)
- `Index`: `ApplicationId`, `ReviewerUserId`, `ReviewedAt`

---

## 5.3 `Auth` Schema

### Table 6: `Auth.Users`
Purpose: Stores system users (administrators, officers, authorized institutional operators).

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitizenId` | `BIGINT` | Yes | Optional 1:1 FK → `Identity.Citizens.Id` |
| `OrganizationId` | `BIGINT` | Yes | Optional FK → `Organization.Organizations.Id` |
| `FullName` | `NVARCHAR(200)` | No | User full name |
| `Email` | `NVARCHAR(254)` | No | Login email |
| `PhoneNumber` | `NVARCHAR(20)` | Yes | Contact phone |
| `PasswordHash` | `NVARCHAR(500)` | No | Password hash |
| `Status` | `NVARCHAR(30)` | No | Enum: `UserStatus` |
| `IsEmailVerified` | `BIT` | No | Email verification status |
| `IsMfaEnabled` | `BIT` | No | MFA status (MFA storage deferred) |
| `LastLoginAt` | `DATETIME2(0)` | Yes | Last successful login (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Update timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `FK`: `OrganizationId` → `Organization.Organizations.Id` (`NoAction`)
- `UNIQUE`: `Email`
- Filtered `UNIQUE` Index: `CitizenId` (`WHERE CitizenId IS NOT NULL`) **[APPROVED]**
- `Index`: `OrganizationId`

---

### Table 7: `Auth.Roles`
Purpose: Stores system authorization roles.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `Name` | `NVARCHAR(100)` | No | Unique role name |
| `Description` | `NVARCHAR(500)` | Yes | Role description |
| `IsSystemRole` | `BIT` | No | Protected system role flag |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `UNIQUE`: `Name`

---

### Table 8: `Auth.UserRoles`
Purpose: Junction table for many-to-many relationship between `Users` and `Roles`.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `UserId` | `BIGINT` | No | Composite PK, FK → `Auth.Users.Id` |
| `RoleId` | `BIGINT` | No | Composite PK, FK → `Auth.Roles.Id` |
| `AssignedAt` | `DATETIME2(0)` | No | Assignment timestamp (UTC) |
| `AssignedBy` | `BIGINT` | Yes | FK → `Auth.Users.Id` (optional) |

Constraints & Indexes:
- Composite `PK`: `(UserId, RoleId)`
- `FK`: `UserId` → `Auth.Users.Id` (`Cascade`) **[APPROVED]**
- `FK`: `RoleId` → `Auth.Roles.Id` (`Cascade`) **[APPROVED]**
- `FK`: `AssignedBy` → `Auth.Users.Id` (`NoAction` — avoids multiple cascade paths on `Auth.Users`) **[APPROVED]**
- `Index`: `RoleId`, `AssignedBy`

---

### Table 9: `Auth.RefreshTokens`
Purpose: Stores hashed refresh tokens for system-user authentication.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `UserId` | `BIGINT` | No | FK → `Auth.Users.Id` |
| `TokenHash` | `NVARCHAR(256)` | No | Hashed refresh token |
| `ExpiresAt` | `DATETIME2(0)` | No | Expiration timestamp (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `RevokedAt` | `DATETIME2(0)` | Yes | Revocation timestamp (UTC) |
| `ReplacedByTokenId` | `BIGINT` | Yes | Self-FK → `Auth.RefreshTokens.Id` |
| `CreatedByIp` | `NVARCHAR(64)` | Yes | Creation IP |
| `RevokedByIp` | `NVARCHAR(64)` | Yes | Revocation IP |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `UserId` → `Auth.Users.Id` (`NoAction`)
- `FK`: `ReplacedByTokenId` → `Auth.RefreshTokens.Id` (`NoAction`)
- `UNIQUE`: `TokenHash`
- `Index`: `UserId`, `ExpiresAt`, `ReplacedByTokenId`

---

## 5.4 `Organization` Schema

### Table 10: `Organization.Organizations`
Purpose: Stores institutions registered with the CitiPass platform.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `OrganizationCode` | `NVARCHAR(50)` | No | Unique organization identifier |
| `Name` | `NVARCHAR(250)` | No | Organization name |
| `OrganizationType` | `NVARCHAR(50)` | No | Enum: `OrganizationType` |
| `RegistrationNumber` | `NVARCHAR(100)` | Yes | Official registration reference |
| `ClientId` | `NVARCHAR(150)` | Yes | OAuth 2.0 client identifier **[APPROVED]** |
| `Email` | `NVARCHAR(254)` | Yes | Contact email |
| `PhoneNumber` | `NVARCHAR(20)` | Yes | Contact phone |
| `Address` | `NVARCHAR(500)` | Yes | Organization address |
| `Status` | `NVARCHAR(30)` | No | Enum: `OrganizationStatus` |
| `ApiBaseUrl` | `NVARCHAR(1000)` | Yes | Registered API endpoint |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Update timestamp (UTC) |
| `ApprovedAt` | `DATETIME2(0)` | Yes | Approval timestamp (UTC) |
| `ApprovedBy` | `BIGINT` | Yes | FK → `Auth.Users.Id` (optional) |

Constraints & Indexes:
- `PK`: `Id`
- `UNIQUE`: `OrganizationCode`
- Filtered `UNIQUE` Index: `ClientId` (`WHERE ClientId IS NOT NULL`) **[APPROVED]**
- `FK`: `ApprovedBy` → `Auth.Users.Id` (`NoAction`) **[APPROVED]**
- `Index`: `OrganizationType`, `Status`, `ApprovedBy`
- Note: Client secrets must **never** be stored in plaintext in this table.

---

## 5.5 `Card` Schema

### Table 11: `Card.Cards`
Purpose: Stores physical and digital card records.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitizenId` | `BIGINT` | No | FK → `Identity.Citizens.Id` |
| `CardNumber` | `NVARCHAR(50)` | No | Unique card number |
| `CardType` | `NVARCHAR(30)` | No | Enum: `CardType` |
| `Status` | `NVARCHAR(30)` | No | Enum: `CardStatus` |
| `IssuedAt` | `DATETIME2(0)` | Yes | Issuance timestamp (UTC) |
| `ExpiresAt` | `DATETIME2(0)` | Yes | Expiration timestamp (UTC) |
| `RevokedAt` | `DATETIME2(0)` | Yes | Revocation timestamp (UTC) |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Last update (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `UNIQUE`: `CardNumber`
- Filtered `UNIQUE` Index: `(CitizenId, CardType)` (`WHERE Status = 'Active'`) **[APPROVED]**
- `Index`: `CitizenId`, `Status`, `CardType`

---

### Table 12: `Card.CardCredentials`
Purpose: Stores digital card credentials and QR verification references.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CardId` | `BIGINT` | No | FK → `Card.Cards.Id` |
| `CredentialType` | `NVARCHAR(30)` | No | Enum: `CredentialType` |
| `CredentialIdentifier` | `NVARCHAR(100)` | No | Unique credential reference |
| `CredentialHash` | `NVARCHAR(256)` | No | Protected credential hash |
| `IssuedAt` | `DATETIME2(0)` | No | Issuance timestamp (UTC) |
| `ExpiresAt` | `DATETIME2(0)` | Yes | Expiration timestamp (UTC) |
| `RevokedAt` | `DATETIME2(0)` | Yes | Revocation timestamp (UTC) |
| `Status` | `NVARCHAR(30)` | No | Enum: `CredentialStatus` |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CardId` → `Card.Cards.Id` (`NoAction`)
- `UNIQUE`: `CredentialIdentifier`
- `Index`: `CardId`, `Status`

---

### Table 13: `Card.CardStatusHistory`
Purpose: Stores card status transition history.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CardId` | `BIGINT` | No | FK → `Card.Cards.Id` |
| `PreviousStatus` | `NVARCHAR(30)` | Yes | Enum: `CardStatus` (nullable for initial state) |
| `NewStatus` | `NVARCHAR(30)` | No | Enum: `CardStatus` |
| `ChangedBy` | `BIGINT` | Yes | FK → `Auth.Users.Id` (optional) |
| `Reason` | `NVARCHAR(500)` | Yes | Status change reason |
| `ChangedAt` | `DATETIME2(0)` | No | Change timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CardId` → `Card.Cards.Id` (`NoAction`)
- `FK`: `ChangedBy` → `Auth.Users.Id` (`NoAction`)
- `Index`: `CardId`, `ChangedAt`, `ChangedBy`

---

## 5.6 `Linking` Schema

### Table 14: `Linking.CitizenInstitutionLinks`
Purpose: Stores verified relationships between citizens and approved institutions.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitizenId` | `BIGINT` | No | FK → `Identity.Citizens.Id` |
| `OrganizationId` | `BIGINT` | No | FK → `Organization.Organizations.Id` |
| `LinkType` | `NVARCHAR(50)` | No | Enum: `LinkType` |
| `Status` | `NVARCHAR(30)` | No | Enum: `LinkStatus` |
| `RequestedAt` | `DATETIME2(0)` | No | Request timestamp (UTC) |
| `VerifiedAt` | `DATETIME2(0)` | Yes | OTP verification timestamp (UTC) |
| `LinkedAt` | `DATETIME2(0)` | Yes | Successful linking timestamp (UTC) |
| `RevokedAt` | `DATETIME2(0)` | Yes | Revocation timestamp (UTC) |
| `RevocationReason` | `NVARCHAR(500)` | Yes | Revocation reason |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `FK`: `OrganizationId` → `Organization.Organizations.Id` (`NoAction`)
- Filtered `UNIQUE` Index: `(CitizenId, OrganizationId, LinkType)` (`WHERE Status IN ('Pending', 'Active')`) **[APPROVED]**
- `Index`: `CitizenId`, `OrganizationId`, `Status`

---

## 5.7 `Integration` Schema

### Table 15: `Integration.IntegrationLogs`
Purpose: Records communication and execution details for external institution API integrations.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `OrganizationId` | `BIGINT` | Yes | FK → `Organization.Organizations.Id` |
| `CorrelationId` | `NVARCHAR(100)` | Yes | Request correlation ID |
| `IntegrationType` | `NVARCHAR(50)` | No | Enum: `IntegrationType` |
| `Endpoint` | `NVARCHAR(1000)` | Yes | External endpoint |
| `HttpMethod` | `NVARCHAR(10)` | Yes | HTTP method (e.g., `GET`, `POST`) |
| `RequestTimestamp` | `DATETIME2(0)` | No | Request timestamp (UTC) |
| `ResponseTimestamp` | `DATETIME2(0)` | Yes | Response timestamp (UTC) |
| `HttpStatusCode` | `INT` | Yes | HTTP response status |
| `IsSuccessful` | `BIT` | No | Success indicator |
| `ErrorCode` | `NVARCHAR(100)` | Yes | Error code |
| `ErrorMessage` | `NVARCHAR(2000)` | Yes | Sanitized error message |
| `DurationMs` | `BIGINT` | Yes | Execution duration |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `OrganizationId` → `Organization.Organizations.Id` (`NoAction`)
- `Index`: `OrganizationId`, `CorrelationId`, `RequestTimestamp`, `IsSuccessful`

---

## 5.8 `Notification` Schema

### Table 16: `Notification.Notifications`
Purpose: Stores logical notification records for citizens or system users.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitizenId` | `BIGINT` | Yes | FK → `Identity.Citizens.Id` |
| `UserId` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `Title` | `NVARCHAR(200)` | No | Notification title |
| `Message` | `NVARCHAR(2000)` | No | Notification message |
| `NotificationType` | `NVARCHAR(50)` | No | Enum: `NotificationType` |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `FK`: `UserId` → `Auth.Users.Id` (`NoAction`)
- `CHECK`: `(CitizenId IS NOT NULL AND UserId IS NULL) OR (CitizenId IS NULL AND UserId IS NOT NULL)` **[APPROVED]**
- `Index`: `CitizenId`, `UserId`, `CreatedAt`

---

### Table 17: `Notification.NotificationDeliveries`
Purpose: Tracks individual notification delivery attempts.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `NotificationId` | `BIGINT` | No | FK → `Notification.Notifications.Id` |
| `Channel` | `NVARCHAR(30)` | No | Enum: `NotificationChannel` |
| `Recipient` | `NVARCHAR(254)` | No | Delivery destination |
| `Status` | `NVARCHAR(30)` | No | Enum: `DeliveryStatus` |
| `ProviderMessageId` | `NVARCHAR(200)` | Yes | Provider reference |
| `AttemptCount` | `INT` | No | Number of attempts |
| `SentAt` | `DATETIME2(0)` | Yes | Successful send time (UTC) |
| `FailedAt` | `DATETIME2(0)` | Yes | Failure time (UTC) |
| `ErrorMessage` | `NVARCHAR(1000)` | Yes | Sanitized failure details |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `NotificationId` → `Notification.Notifications.Id` (`Cascade` — strictly owned child delivery attempts) **[APPROVED]**
- `Index`: `NotificationId`, `Status`

---

### Table 18: `Notification.DeviceTokens`
Purpose: Stores registered device push-notification tokens.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `CitizenId` | `BIGINT` | Yes | FK → `Identity.Citizens.Id` |
| `UserId` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `DeviceTokenEncrypted` | `NVARCHAR(2000)` | No | Encrypted push token |
| `TokenHash` | `NVARCHAR(256)` | No | Searchable unique hash of token **[APPROVED]** |
| `DevicePlatform` | `NVARCHAR(30)` | No | Enum: `DevicePlatform` |
| `IsActive` | `BIT` | No | Active status |
| `CreatedAt` | `DATETIME2(0)` | No | Registration timestamp (UTC) |
| `LastUsedAt` | `DATETIME2(0)` | Yes | Last usage timestamp (UTC) |
| `RevokedAt` | `DATETIME2(0)` | Yes | Revocation timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `FK`: `UserId` → `Auth.Users.Id` (`NoAction`)
- `UNIQUE`: `TokenHash` **[APPROVED]**
- `CHECK`: `(CitizenId IS NOT NULL AND UserId IS NULL) OR (CitizenId IS NULL AND UserId IS NOT NULL)` **[APPROVED]**
- `Index`: `CitizenId`, `UserId`, `IsActive`

---

## 5.9 `Audit` Schema

### Table 19: `Audit.AuditLogs`
Purpose: Records important business and administrative activities (append-only).

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `ActorUserId` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `ActorCitizenId` | `BIGINT` | Yes | FK → `Identity.Citizens.Id` |
| `Action` | `NVARCHAR(100)` | No | Action performed |
| `EntityName` | `NVARCHAR(150)` | Yes | Affected entity |
| `EntityId` | `NVARCHAR(100)` | Yes | Affected record identifier |
| `Description` | `NVARCHAR(1000)` | Yes | Activity description |
| `IpAddress` | `NVARCHAR(64)` | Yes | Source IP |
| `UserAgent` | `NVARCHAR(500)` | Yes | Client information |
| `CorrelationId` | `NVARCHAR(100)` | Yes | Request correlation ID |
| `CreatedAt` | `DATETIME2(0)` | No | Event timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `ActorUserId` → `Auth.Users.Id` (`NoAction`)
- `FK`: `ActorCitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `CHECK` **[PROPOSED]**: `NOT (ActorUserId IS NOT NULL AND ActorCitizenId IS NOT NULL)` (allows system/anonymous actions where both are null, while preventing conflicting dual actors)
- `Index`: `ActorUserId`, `ActorCitizenId`, `Action`, `CreatedAt`, `(EntityName, EntityId)`

---

### Table 20: `Audit.AuthenticationEvents`
Purpose: Records authentication-related events.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `UserId` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `CitizenId` | `BIGINT` | Yes | FK → `Identity.Citizens.Id` |
| `AuthenticationMethod` | `NVARCHAR(30)` | No | Enum: `AuthenticationMethod` |
| `EventType` | `NVARCHAR(50)` | No | Enum: `AuthEventType` |
| `IsSuccessful` | `BIT` | No | Success indicator |
| `IpAddress` | `NVARCHAR(64)` | Yes | Source IP |
| `UserAgent` | `NVARCHAR(500)` | Yes | Client details |
| `FailureReason` | `NVARCHAR(500)` | Yes | Sanitized failure reason |
| `CreatedAt` | `DATETIME2(0)` | No | Event timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `UserId` → `Auth.Users.Id` (`NoAction`)
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `CHECK` **[PROPOSED]**: `NOT (UserId IS NOT NULL AND CitizenId IS NOT NULL)` (allows failed login attempts for unknown accounts where both are null)
- `Index`: `UserId`, `CitizenId`, `CreatedAt`, `IsSuccessful`

---

### Table 21: `Audit.SecurityEvents`
Purpose: Records security-related events and suspicious activities.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `UserId` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `CitizenId` | `BIGINT` | Yes | FK → `Identity.Citizens.Id` |
| `EventType` | `NVARCHAR(100)` | No | Enum: `SecurityEventType` |
| `Severity` | `NVARCHAR(30)` | No | Enum: `SecuritySeverity` |
| `Description` | `NVARCHAR(1000)` | Yes | Event details |
| `IpAddress` | `NVARCHAR(64)` | Yes | Source IP |
| `CorrelationId` | `NVARCHAR(100)` | Yes | Correlation reference |
| `IsResolved` | `BIT` | No | Resolution status |
| `ResolvedAt` | `DATETIME2(0)` | Yes | Resolution timestamp (UTC) |
| `ResolvedBy` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `CreatedAt` | `DATETIME2(0)` | No | Event timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `UserId` → `Auth.Users.Id` (`NoAction`)
- `FK`: `CitizenId` → `Identity.Citizens.Id` (`NoAction`)
- `FK`: `ResolvedBy` → `Auth.Users.Id` (`NoAction`)
- `CHECK` **[PROPOSED]**: `NOT (UserId IS NOT NULL AND CitizenId IS NOT NULL)`
- `Index`: `Severity`, `EventType`, `IsResolved`, `CreatedAt`, `UserId`, `CitizenId`

---

## 5.10 `System` Schema

### Table 22: `System.SystemSettings`
Purpose: Stores configurable system-level settings (non-secret configuration).

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `SettingKey` | `NVARCHAR(150)` | No | Unique setting key |
| `SettingValue` | `NVARCHAR(MAX)` | Yes | Setting value |
| `DataType` | `NVARCHAR(30)` | No | Enum: `SettingDataType` |
| `Description` | `NVARCHAR(500)` | Yes | Setting description |
| `IsEncrypted` | `BIT` | No | Whether value is encrypted |
| `UpdatedBy` | `BIGINT` | Yes | FK → `Auth.Users.Id` |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Update timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `UNIQUE`: `SettingKey`
- `FK`: `UpdatedBy` → `Auth.Users.Id` (`NoAction`)

---

### Table 23: `System.ReferenceData`
Purpose: Stores configurable reference and lookup data.

| Column | SQL Server Type | Nullable | Description |
|---|---|---|---|
| `Id` | `BIGINT IDENTITY(1,1)` | No | Primary Key |
| `Category` | `NVARCHAR(100)` | No | Reference category |
| `Code` | `NVARCHAR(100)` | No | Reference code |
| `DisplayName` | `NVARCHAR(200)` | No | Display name |
| `Description` | `NVARCHAR(500)` | Yes | Description |
| `ParentId` | `BIGINT` | Yes | Self-FK → `System.ReferenceData.Id` |
| `SortOrder` | `INT` | No | Display order |
| `IsActive` | `BIT` | No | Active status |
| `CreatedAt` | `DATETIME2(0)` | No | Creation timestamp (UTC) |
| `UpdatedAt` | `DATETIME2(0)` | Yes | Update timestamp (UTC) |

Constraints & Indexes:
- `PK`: `Id`
- `FK`: `ParentId` → `System.ReferenceData.Id` (`NoAction`)
- `UNIQUE`: `(Category, Code)`
- `Index`: `Category`, `ParentId`, `IsActive`

---

# 6. Foreign Key & Delete Behavior Matrix

All 35 foreign keys across the 23 tables are listed below:

| Child Table | FK Column | Parent Table | Delete Behavior | Status |
|---|---|---|---|---|
| `Identity.CitizenGovernmentIdentities` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Registration.CitizenApplications` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Registration.ApplicationDocuments` | `ApplicationId` | `Registration.CitizenApplications` | `NoAction` | **[APPROVED]** |
| `Registration.ApplicationDocuments` | `UploadedBy` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Registration.ApplicationReviews` | `ApplicationId` | `Registration.CitizenApplications` | `NoAction` | **[APPROVED]** |
| `Registration.ApplicationReviews` | `ReviewerUserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Auth.Users` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Auth.Users` | `OrganizationId` | `Organization.Organizations` | `NoAction` | **[APPROVED]** |
| `Auth.UserRoles` | `UserId` | `Auth.Users` | `Cascade` | **[APPROVED]** |
| `Auth.UserRoles` | `RoleId` | `Auth.Roles` | `Cascade` | **[APPROVED]** |
| `Auth.UserRoles` | `AssignedBy` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Auth.RefreshTokens` | `UserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Auth.RefreshTokens` | `ReplacedByTokenId` | `Auth.RefreshTokens` | `NoAction` | **[APPROVED]** |
| `Organization.Organizations` | `ApprovedBy` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Card.Cards` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Card.CardCredentials` | `CardId` | `Card.Cards` | `NoAction` | **[APPROVED]** |
| `Card.CardStatusHistory` | `CardId` | `Card.Cards` | `NoAction` | **[APPROVED]** |
| `Card.CardStatusHistory` | `ChangedBy` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Linking.CitizenInstitutionLinks` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Linking.CitizenInstitutionLinks` | `OrganizationId` | `Organization.Organizations` | `NoAction` | **[APPROVED]** |
| `Integration.IntegrationLogs` | `OrganizationId` | `Organization.Organizations` | `NoAction` | **[APPROVED]** |
| `Notification.Notifications` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Notification.Notifications` | `UserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Notification.NotificationDeliveries` | `NotificationId` | `Notification.Notifications` | `Cascade` | **[APPROVED]** |
| `Notification.DeviceTokens` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Notification.DeviceTokens` | `UserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Audit.AuditLogs` | `ActorUserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Audit.AuditLogs` | `ActorCitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Audit.AuthenticationEvents` | `UserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Audit.AuthenticationEvents` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Audit.SecurityEvents` | `UserId` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `Audit.SecurityEvents` | `CitizenId` | `Identity.Citizens` | `NoAction` | **[APPROVED]** |
| `Audit.SecurityEvents` | `ResolvedBy` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `System.SystemSettings` | `UpdatedBy` | `Auth.Users` | `NoAction` | **[APPROVED]** |
| `System.ReferenceData` | `ParentId` | `System.ReferenceData` | `NoAction` | **[APPROVED]** |

---

# 7. SQL Server Filtered Unique Indexes

| Table | Index Name (Convention) | Columns | Filter Expression | Status |
|---|---|---|---|---|
| `Auth.Users` | `UX_Users_CitizenId` | `CitizenId` | `WHERE [CitizenId] IS NOT NULL` | **[APPROVED]** |
| `Organization.Organizations` | `UX_Organizations_ClientId` | `ClientId` | `WHERE [ClientId] IS NOT NULL` | **[APPROVED]** |
| `Card.Cards` | `UX_Cards_CitizenId_CardType_Active` | `CitizenId, CardType` | `WHERE [Status] = N'Active'` | **[APPROVED]** |
| `Linking.CitizenInstitutionLinks` | `UX_CitizenInstitutionLinks_ActiveOrPending` | `CitizenId, OrganizationId, LinkType` | `WHERE [Status] IN (N'Pending', N'Active')` | **[APPROVED]** |
| `Organization.Organizations` | `UX_Organizations_RegistrationNumber` | `RegistrationNumber` | `WHERE [RegistrationNumber] IS NOT NULL` | **[PROPOSED]** |

---

# 8. Proposed C# Enum Catalog (For Review)

Per Approved Decision #1, all enum properties will be stored as `NVARCHAR` using EF Core `.HasConversion<string>()`.  
**All enum member lists below are [PROPOSED] and require your approval before entity implementation.**

| Enum Name | Used In | Proposed Members **[PROPOSED]** |
|---|---|---|
| `Gender` | `Citizens.Gender` | `Male`, `Female`, `Other`, `PreferNotToSay` |
| `CitizenStatus` | `Citizens.Status` | `PendingVerification`, `Active`, `Suspended`, `Deactivated` |
| `GovernmentIdentityType` | `CitizenGovernmentIdentities.IdentityType` | `NID`, `BirthRegistration`, `Passport` |
| `ApplicationType` | `CitizenApplications.ApplicationType` | `CitizenRegistration`, `CardIssuance`, `CardReplacement`, `IdentityUpdate`, `OrganizationRegistration` |
| `ApplicationStatus` | `CitizenApplications.Status` | `Draft`, `Submitted`, `UnderReview`, `Approved`, `Rejected`, `Cancelled` |
| `DocumentType` | `ApplicationDocuments.DocumentType` | `NidFront`, `NidBack`, `BirthCertificate`, `Passport`, `Photo`, `OrganizationLicense`, `SupportingDocument` |
| `ReviewStatus` | `ApplicationReviews.ReviewStatus` | `Pending`, `Approved`, `Rejected`, `NeedsCorrection` |
| `UserStatus` | `Users.Status` | `Pending`, `Active`, `Locked`, `Suspended`, `Inactive` |
| `OrganizationType` | `Organizations.OrganizationType` | `Hospital`, `University`, `GovernmentAgency`, `Bank`, `Other` |
| `OrganizationStatus` | `Organizations.Status` | `PendingApproval`, `Active`, `Suspended`, `Rejected`, `Inactive` |
| `CardType` | `Cards.CardType` | `Physical`, `Digital` |
| `CardStatus` | `Cards.Status`, `CardStatusHistory.PreviousStatus/NewStatus` | `Pending`, `Active`, `Suspended`, `Expired`, `Revoked`, `Lost`, `Replaced` |
| `CredentialType` | `CardCredentials.CredentialType` | `QrCode`, `DigitalToken` |
| `CredentialStatus` | `CardCredentials.Status` | `Active`, `Expired`, `Revoked` |
| `LinkType` | `CitizenInstitutionLinks.LinkType` | `Healthcare`, `Education`, `GovernmentService`, `General` |
| `LinkStatus` | `CitizenInstitutionLinks.Status` | `Pending`, `Active`, `Rejected`, `Revoked`, `Expired` |
| `IntegrationType` | `IntegrationLogs.IntegrationType` | `CitizenVerification`, `RecordFetch`, `LinkNotification`, `HealthCheck` |
| `NotificationType` | `Notifications.NotificationType` | `ApplicationUpdate`, `OtpAlert`, `LinkRequest`, `LinkApproved`, `CardStatusUpdate`, `SecurityAlert`, `SystemNotice` |
| `NotificationChannel` | `NotificationDeliveries.Channel` | `Email`, `Push` |
| `DeliveryStatus` | `NotificationDeliveries.Status` | `Pending`, `Sent`, `Failed`, `Retrying` |
| `DevicePlatform` | `DeviceTokens.DevicePlatform` | `Android`, `iOS`, `Web` |
| `AuthenticationMethod` | `AuthenticationEvents.AuthenticationMethod` | `Password`, `Otp`, `RefreshToken`, `ClientCredentials` |
| `AuthEventType` | `AuthenticationEvents.EventType` | `LoginSuccess`, `LoginFailed`, `Logout`, `OtpRequested`, `OtpVerified`, `OtpFailed`, `TokenRefreshed`, `TokenRevoked` |
| `SecurityEventType` | `SecurityEvents.EventType` | `BruteForceAttempt`, `InvalidTokenReuse`, `UnauthorizedAccess`, `SuspiciousIp`, `RateLimitExceeded` |
| `SecuritySeverity` | `SecurityEvents.Severity` | `Low`, `Medium`, `High`, `Critical` |
| `SettingDataType` | `SystemSettings.DataType` | `String`, `Integer`, `Boolean`, `Decimal`, `Json` |

*Note: `IntegrationLogs.HttpMethod` (`NVARCHAR(10)`) can use a `HttpMethodType` enum (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`) or remain `string` — see Section 11.*

---

# 9. EF Core & DAL Architecture Rules

1. **Entity Location [APPROVED]:** Create all 23 entity classes in `citipassBD.DAL/Entities/` (`namespace citipassBD.DAL.Entities`).
2. **Existing `User.cs` [APPROVED]:** Migrate `citipassBD.DAL/Model/User.cs` to `citipassBD.DAL/Entities/User.cs` and remove the obsolete `Model/` placeholder once references are updated.
3. **Configuration Separation:** `IEntityTypeConfiguration<T>` classes belong in `citipassBD.DAL/EF/Configurations/` (to be implemented in a separate task after entity approval).
4. **No Business Logic:** Entities contain data properties and navigation properties only.
5. **No Migrations Yet:** Do not generate EF Core migrations until entities and Fluent API configurations are completed and approved.

---

# 10. Items Deferred to Later Phases

- **MFA Secrets & Recovery Codes** (deferred per Approved Decision #3).
- **Consent / Fine-Grained Scope & Permission Tables** (Business Rule 9 enforcement beyond `CitizenInstitutionLinks` — deferred until Phase 2 approval).
- **Data Retention & Archival Policies** (for `AuditLogs`, `IntegrationLogs`, `AuthenticationEvents`, `SecurityEvents`).

---

# 11. Unresolved Questions Requiring Confirmation

1. **Proposed Enum Catalog (Section 8):** Do you approve the proposed enum names and members in Section 8, or would you like to add/rename/remove any members before entity implementation?
2. **`IntegrationLogs.HttpMethod`:** Should `HttpMethod` be a C# enum (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`) or remain `string?`?
3. **Audit Dual-Identity `CHECK` Constraint:** For `AuditLogs`, `AuthenticationEvents`, and `SecurityEvents`, do you approve the `CHECK` constraint `NOT (UserId IS NOT NULL AND CitizenId IS NOT NULL)` (allowing both to be `NULL` for failed/unauthenticated/system events), rather than requiring one to always be non-null?
4. **`Organization.Organizations.RegistrationNumber`:** Should `RegistrationNumber` have a filtered unique index (`WHERE RegistrationNumber IS NOT NULL`)?

---

**End of Revised Specification v1.1**
