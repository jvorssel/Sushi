using System.Globalization;

namespace Sushi.Descriptors;

public sealed class EnumDescriptor : ITypeDescriptor
{
    public Type Type { get; }
    public string Name => Type.Name;

    /// <summary>
    ///     The enum member names and their numeric values, for any underlying type
    ///     (<see cref="byte" /> up to <see cref="long" />).
    /// </summary>
    public readonly Dictionary<string, long> Values = new();

    public EnumDescriptor(Type type)
    {
        Type = type;
        if (!type.IsEnum)
            throw new ArgumentException($"Given {nameof(type)} must be an enum Type.");

        foreach (var name in System.Enum.GetNames(Type))
        {
            var value = System.Enum.Parse(type, name);
            try
            {
                Values[name] = Convert.ToInt64(value, CultureInfo.InvariantCulture);
            }
            catch (OverflowException e)
            {
                throw new NotSupportedException(
                    $"The value of {type.FullName}.{name} does not fit in a 64-bit signed integer.", e);
            }
        }
    }
}
