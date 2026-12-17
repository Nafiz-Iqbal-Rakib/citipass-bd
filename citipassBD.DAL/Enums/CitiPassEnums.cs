namespace citipassBD.DAL.Enums
{
    public enum Gender
    {
        Male,
        Female,
        Other,
        PreferNotToSay
    }

    public enum CitizenStatus
    {
        PendingVerification,
        Active,
        Suspended,
        Deactivated
    }

    public enum GovernmentIdentityType
    {
        NID,
        BirthRegistration,
        Passport
    }

    public enum ApplicationType
    {
        CitizenRegistration,
        CardIssuance,
        CardReplacement,
        IdentityUpdate,
        OrganizationRegistration
    }

    public enum ApplicationStatus
    {
        Draft,
        Submitted,
        UnderReview,
        Approved,
        Rejected,
        Cancelled
    }

    public enum DocumentType
    {
        NidFront,
        NidBack,
        BirthCertificate,
        Passport,
        Photo,
        OrganizationLicense,
        SupportingDocument
    }

    public enum ReviewStatus
    {
        Pending,
        Approved,
        Rejected,
        NeedsCorrection
    }

    public enum UserStatus
    {
        Pending,
        Active,
        Locked,
        Suspended,
        Inactive
    }

    public enum OrganizationType
    {
        Hospital,
        University,
        GovernmentAgency,
        Bank,
        Other
    }

    public enum OrganizationStatus
    {
        PendingApproval,
        Active,
        Suspended,
        Rejected,
        Inactive
    }

    public enum CardType
    {
        Physical,
        Digital
    }

    public enum CardStatus
    {
        Pending,
        Active,
        Suspended,
        Expired,
        Revoked,
        Lost,
        Replaced
    }

    public enum CredentialType
    {
        QrCode,
        DigitalToken
    }

    public enum CredentialStatus
    {
        Active,
        Expired,
        Revoked
    }

    public enum LinkType
    {
        Healthcare,
        Education,
        GovernmentService,
        General
    }

    public enum LinkStatus
    {
        Pending,
        Active,
        Rejected,
        Revoked,
        Expired
    }

    public enum IntegrationType
    {
        CitizenVerification,
        RecordFetch,
        LinkNotification,
        HealthCheck
    }

    public enum NotificationType
    {
        ApplicationUpdate,
        OtpAlert,
        LinkRequest,
        LinkApproved,
        CardStatusUpdate,
        SecurityAlert,
        SystemNotice
    }

    public enum NotificationChannel
    {
        Email,
        Push
    }

    public enum DeliveryStatus
    {
        Pending,
        Sent,
        Failed,
        Retrying
    }

    public enum DevicePlatform
    {
        Android,
        iOS,
        Web
    }

    public enum AuthenticationMethod
    {
        Password,
        Otp,
        RefreshToken,
        ClientCredentials
    }

    public enum AuthEventType
    {
        LoginSuccess,
        LoginFailed,
        Logout,
        OtpRequested,
        OtpVerified,
        OtpFailed,
        TokenRefreshed,
        TokenRevoked
    }

    public enum SecurityEventType
    {
        BruteForceAttempt,
        InvalidTokenReuse,
        UnauthorizedAccess,
        SuspiciousIp,
        RateLimitExceeded
    }

    public enum SecuritySeverity
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum SettingDataType
    {
        String,
        Integer,
        Boolean,
        Decimal,
        Json
    }
}

