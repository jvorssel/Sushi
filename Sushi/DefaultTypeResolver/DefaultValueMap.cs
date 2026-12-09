using System.Globalization;
using System.Text;
using Sushi.Descriptors;
using Sushi.Extensions;
using Sushi.Interfaces;

namespace Sushi.DefaultTypeResolver;

public class DefaultValueMap : IDefaultValueMap
{
    public virtual string GetArrayValue(IPropertyDescriptor descriptor)
    {
        return "[]";
    }

    public virtual string GetClassValue(IPropertyDescriptor property, ClassDescriptor? classDescriptor)
    {
        var defaultValueType = property.DefaultValue!.GetType();
        if (classDescriptor != null)
            return $"new {classDescriptor.Name}()";

        return defaultValueType.IsDictionary() ? "{}" : string.Empty;
    }

    public virtual string GetNumericValue(IPropertyDescriptor descriptor)
    {
        var value = descriptor.DefaultValue;
        if (value == null)
            return string.Empty;

        // Enum values are written as their underlying numeric value.
        if (value is System.Enum)
            value = Convert.ChangeType(value, System.Enum.GetUnderlyingType(value.GetType()),
                CultureInfo.InvariantCulture);

        return value switch
        {
            double d => FormatFloatingPoint(d, d.ToString("R", CultureInfo.InvariantCulture)),
            float f => FormatFloatingPoint(f, f.ToString("R", CultureInfo.InvariantCulture)),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
        };
    }

    public virtual string GetStringValue(IPropertyDescriptor descriptor)
    {
        return ToStringLiteral(descriptor.DefaultValue?.ToString());
    }

    public virtual string GetBooleanValue(IPropertyDescriptor descriptor)
    {
        return descriptor.DefaultValue as bool? == true ? "true" : "false";
    }

    /// <summary>
    ///     A fixed date is written as an ISO-8601 string literal; an unset (default) date,
    ///     or one generated at runtime such as <see cref="DateTime.Now" />, becomes the current date.
    /// </summary>
    public virtual string GetDateValue(IPropertyDescriptor descriptor)
    {
        return descriptor.DefaultValue switch
        {
            DateTime date when date != default =>
                ToStringLiteral(date.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture)),
            DateTimeOffset date when date != default =>
                ToStringLiteral(date.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", CultureInfo.InvariantCulture)),
            _ => "(new Date()).toISOString()"
        };
    }

    public virtual string GetNull()
    {
        return "null";
    }

    public virtual string GetNullOrEmptyValue(IPropertyDescriptor descriptor)
    {
        return descriptor.IsNullable ? GetNull() : string.Empty;
    }

    /// <summary>
    ///     Write the given <paramref name="value" /> as a double-quoted script string literal.
    /// </summary>
    protected static string ToStringLiteral(string? value)
    {
        var builder = new StringBuilder("\"");
        foreach (var c in value ?? string.Empty)
            switch (c)
            {
                case '\\':
                    builder.Append("\\\\");
                    break;
                case '"':
                    builder.Append("\\\"");
                    break;
                case '\n':
                    builder.Append("\\n");
                    break;
                case '\r':
                    builder.Append("\\r");
                    break;
                case '\t':
                    builder.Append("\\t");
                    break;
                default:
                    if (c < 0x20 || c == (char)0x2028 || c == (char)0x2029)
                        builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else
                        builder.Append(c);
                    break;
            }

        return builder.Append('"').ToString();
    }

    private static string FormatFloatingPoint(double value, string formatted)
    {
        if (double.IsNaN(value))
            return "NaN";

        if (double.IsPositiveInfinity(value))
            return "Infinity";

        return double.IsNegativeInfinity(value) ? "-Infinity" : formatted;
    }
}
