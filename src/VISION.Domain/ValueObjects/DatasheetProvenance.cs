namespace VISION.Domain.ValueObjects;

public sealed record DatasheetProvenance
{
    public string DocumentIdentifier { get; }
    public string Revision { get; }
    public string PageOrSection { get; }
    public string? Title { get; }
    public string? Publisher { get; }

    public DatasheetProvenance(
        string documentIdentifier,
        string revision,
        string pageOrSection,
        string? title = null,
        string? publisher = null)
    {
        DocumentIdentifier = RequireValue(documentIdentifier, nameof(documentIdentifier));
        Revision = RequireValue(revision, nameof(revision));
        PageOrSection = RequireValue(pageOrSection, nameof(pageOrSection));
        Title = RequireOptionalValue(title, nameof(title));
        Publisher = RequireOptionalValue(publisher, nameof(publisher));
    }

    private static string RequireValue(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }

    private static string? RequireOptionalValue(string? value, string parameterName)
    {
        if (value is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        }

        return value;
    }
}
