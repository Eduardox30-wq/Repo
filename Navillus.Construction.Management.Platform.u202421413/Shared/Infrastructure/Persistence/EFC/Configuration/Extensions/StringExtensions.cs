using Humanizer;

namespace Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// String extensions for database object naming conventions (snake_case and pluralization).
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static class StringExtensions
{
    public static string ToSnakeCase(this string text)
    {
        return new string(Convert(text.GetEnumerator()).ToArray());

        static IEnumerable<char> Convert(CharEnumerator e)
        {
            if (!e.MoveNext()) yield break;
            yield return char.ToLower(e.Current);
            while (e.MoveNext())
            {
                if (char.IsUpper(e.Current))
                {
                    yield return '_';
                    yield return char.ToLower(e.Current);
                }
                else
                {
                    yield return e.Current;
                }
            }
        }
    }

    public static string ToPlural(this string text)
    {
        return text.Pluralize(inputIsKnownToBeSingular: false);
    }
}
