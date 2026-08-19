using System.Collections.ObjectModel;

namespace MyApi.Shared.Catalog;
public static class MPOSCountry
{
    public const string India = nameof(India);

    public static IReadOnlyList<string> Countries { get; } = new ReadOnlyCollection<string>(new[]
    {
        India
    });
}
