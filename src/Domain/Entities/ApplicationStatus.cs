namespace JDhunt.Domain.Entities;

public static class ApplicationStatus
{
    public const string Draft = "Draft";
    public const string Applied = "Applied";
    public const string Interview = "Interview";
    public const string Rejected = "Rejected";
    public const string Offer = "Offer";

    public static readonly string[] All =
    [
        Draft,
        Applied,
        Interview,
        Rejected,
        Offer
    ];

    public static bool IsValid(string status) =>
        All.Contains(status, StringComparer.OrdinalIgnoreCase);
}
