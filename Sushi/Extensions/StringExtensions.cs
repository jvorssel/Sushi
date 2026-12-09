namespace Sushi.Extensions;

internal static class StringExtensions
{
    /// <summary>
    ///     The name used for the given <paramref name="type" /> in the MSBuild XML documentation file,
    ///     e.g. <c>Namespace.Outer.Inner</c> or <c>Namespace.Generic`1</c>.
    /// </summary>
    internal static string ToXmlDocTypeName(this Type type)
    {
        var definition = type.IsGenericType ? type.GetGenericTypeDefinition() : type;
        return (definition.FullName ?? definition.Name).Replace('+', '.');
    }

    /// <summary>
    ///     Remove the escaped characters from the given <see cref="string"/> <paramref name="this"/>.
    /// </summary>
    internal static string RemoveEscapedCharacters(this string @this)
    {
        return @this.Replace("\r", string.Empty)
            .Replace("\n", string.Empty)
            .Replace("\t", string.Empty)
            .Replace("\0", string.Empty);
    }
}