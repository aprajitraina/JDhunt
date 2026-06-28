namespace JDhunt.Application.Exceptions;

public class AIProviderException : Exception
{
    public IReadOnlyList<string> ProviderErrors { get; }

    public AIProviderException(string message, IReadOnlyList<string> providerErrors)
        : base(message)
    {
        ProviderErrors = providerErrors;
    }

    public AIProviderException(string message, IReadOnlyList<string> providerErrors, Exception innerException)
        : base(message, innerException)
    {
        ProviderErrors = providerErrors;
    }
}
