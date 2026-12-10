namespace Likvido.Domain.Enums;

public enum CreditorIntegrationSyncErrorReason
{
    /// <summary>The accounting system refuses Likvido: access or consent was removed.</summary>
    NotAuthorized = 0,

    /// <summary>The integration points at something that is gone or misconfigured.</summary>
    IncorrectlySetup = 1,

    Other = 2,
}
