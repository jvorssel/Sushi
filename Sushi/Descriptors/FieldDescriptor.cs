using System.Diagnostics;
using System.Reflection;
using Sushi.Extensions;
using Sushi.Interfaces;

namespace Sushi.Descriptors;

[DebuggerDisplay("Name = {ClassType.Name}.{Name}, Default = {DefaultValue}, Type = {Type.Name}")]
public sealed class FieldDescriptor : IPropertyDescriptor
{
    private readonly FieldInfo _field;

    /// <inheritdoc />
    public string Name => _field.Name;

    /// <summary>
    ///     A <c>const</c> or <c>readonly</c> field.
    /// </summary>
    public bool Readonly => _field.IsInitOnly || _field.IsLiteral;

    /// <summary>
    ///     A <c>static</c> or <c>const</c> field.
    /// </summary>
    public bool IsStatic => _field.IsStatic;

    /// <inheritdoc />
    public Type Type => IsNullable ? Nullable.GetUnderlyingType(_field.FieldType)  ?? _field.FieldType : _field.FieldType;

    /// <inheritdoc />
    public Type? ClassType => _field.DeclaringType;

    /// <inheritdoc />
    public object? DefaultValue { get; }

    public bool IsNullable => _field.FieldType.IsNullable() || (_field.FieldType == typeof(string) && DefaultValue == null);

    /// <summary>
    ///     If a base type declares a public field or property with the same name.
    /// </summary>
    public bool IsOverridden
    {
        get
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
            var baseType = _field.DeclaringType?.BaseType;
            return baseType != null && (baseType.GetField(Name, flags) != null || baseType.GetProperty(Name, flags) != null);
        }
    }

    public FieldDescriptor(FieldInfo fieldInfo)
        : this(fieldInfo, fieldInfo.TryGetValue(fieldInfo.IsStatic ? null : fieldInfo.DeclaringType?.CreateInstance()))
    {
    }

    internal FieldDescriptor(FieldInfo fieldInfo, object? defaultValue)
    {
        _field = fieldInfo;
        DefaultValue = defaultValue;
    }
}
