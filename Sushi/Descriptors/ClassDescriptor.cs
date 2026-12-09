using System.Diagnostics;
using Sushi.Extensions;
using Sushi.Helpers;
using Sushi.Interfaces;

namespace Sushi.Descriptors;

/// <summary>
///     Describes a <see cref="System.Type" />.
/// </summary>
[DebuggerDisplay("Name = {Name}")]
public sealed class ClassDescriptor : ITypeDescriptor
{
    public Type Type { get; }

    /// <summary>
    ///     The actual <see cref="Name" /> of the model that the given <see cref="System.Type" /> refers to.
    /// </summary>
    public string Name { get; }

    /// <summary>
    ///     The <see cref="FullName" /> of the model that the given <see cref="System.Type" /> refers to.
    /// </summary>
    public string FullName => Type.FullName!;

    public bool HasParameterlessCtor => Type.IsValueType || Type.GetConstructor(Type.EmptyTypes) != null;

    public bool IsApplicable { get; }

    public Dictionary<string, IPropertyDescriptor> Properties { get; } = new();

    public IReadOnlyList<string> GenericParameterNames { get; } = new List<string>();

    public ClassDescriptor? Parent { get; set; }

    /// <summary>
    ///     The (possibly closed generic) base type that is converted as the <see cref="Parent" />,
    ///     the first ancestor that is a script model. Ancestors in between are merged into this model.
    /// </summary>
    public Type? ParentType { get; }

    public HashSet<ClassDescriptor> Children { get; } = new();

    public bool GenerateConstructor => Properties.Any(x => x.Value is { Readonly: false, IsStatic: false });

    public ClassDescriptor(Type type)
    {
        Type = type;
        Name = Type.Name.Split('`')[0];
        IsApplicable = this.IsApplicable();
        if (!IsApplicable)
            return;

        // Members declared on base types that are not converted themselves are merged into this model.
        var declaringTypes = new HashSet<Type> { type };
        var baseType = type.BaseType;
        while (baseType != null && baseType != typeof(object) && baseType != typeof(ValueType))
        {
            if (baseType.IsScriptModelType())
            {
                ParentType = baseType;
                break;
            }

            declaringTypes.Add(baseType);
            baseType = baseType.BaseType;
        }

        // A second instance is used to detect defaults that are generated at runtime.
        var instance = Type.CreateInstance();
        var control = instance == null ? null : Type.CreateInstance();

        var properties = Type.GetPropertyDescriptors(declaringTypes, instance, control);
        var fields = Type.GetFieldDescriptors(declaringTypes, instance, control);
        foreach (var descriptor in properties.Cast<IPropertyDescriptor>().Concat(fields))
            if (!Properties.ContainsKey(descriptor.Name))
                Properties.Add(descriptor.Name, descriptor);

        if (!Type.IsGenericTypeDefinition)
            return;

        GenericParameterNames = type.GetGenericArguments().Select(x => x.Name).ToList();
    }

    /// <summary>
    ///     Get the <see cref="Properties" /> <see cref="List{T}" />.
    /// </summary>
    public IEnumerable<IPropertyDescriptor> GetProperties()
    {
        foreach (var prop in Properties.Select(x => x.Value))
        {
            // No parent, return the property.
            if (Parent == null)
            {
                yield return prop;
                continue;
            }

            // Check if parent contains a property with the same name.
            var isInherited = Parent.Properties.ContainsKey(prop.Name);
            if (!isInherited)
            {
                yield return prop;
                continue;
            }

            // Throw an error if the name changes.
            var parentPropertyType = Parent.Properties[prop.Name].Type;
            if (parentPropertyType != prop.Type)
            {
                var message =
                    $"Casting the type for {Name}.{prop.Name} from {parentPropertyType.Name} to {prop.Type.Name} is not supported.";
                throw new InvalidCastException(message);
            }

            yield return prop;
        }
    }

    public IPropertyDescriptor GetProperty(string name)
    {
        return Properties[name];
    }

    public static bool operator ==(ClassDescriptor? m1, ClassDescriptor? m2)
    {
        if (m1 is null || m2 is null)
            return m1 is null == m2 is null;

        return m1.Type == m2.Type;
    }

    public static bool operator !=(ClassDescriptor? m1, ClassDescriptor? m2)
    {
        return !(m1 == m2);
    }

    /// <summary>
    ///     Descriptors are equal when they describe the same <see cref="Type" />, consistent with <c>==</c>.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is ClassDescriptor other && Type == other.Type;
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }
}