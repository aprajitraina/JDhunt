using System.Net;

namespace JDhunt.Infrastructure.AI;

public class ProviderRequestException : Exception
{
    public string ProviderName { get; }

    public HttpStatusCode? StatusCode { get; }

    public bool IsFallbackEligible { get; }

    public ProviderRequestException(
        string providerName,
        string message,
        HttpStatusCode? statusCode = null,
        bool isFallbackEligible = true,
        Exception? innerException = null)
        : base(message, innerException)
    {
        ProviderName = providerName;
        StatusCode = statusCode;
        IsFallbackEligible = isFallbackEligible;
    }

    public static bool IsFallbackEligibleStatusCode(HttpStatusCode statusCode) =>
        statusCode is HttpStatusCode.Unauthorized
            or HttpStatusCode.Forbidden
            or HttpStatusCode.TooManyRequests
            or >= HttpStatusCode.InternalServerError;
}
