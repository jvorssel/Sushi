using System.Reflection;
using Sushi.Attributes;
using Sushi.Descriptors;
using Sushi.Extensions;
using Sushi.Interfaces;

namespace Sushi.Helpers;

/// <summary>
///     Logic for describing C# model.
/// </summary>
internal static class DescriptorHelpers
{
    /// <summary>
    ///     Iterate over every property of the given <see cref="Type" />
    ///     and map them to <see cref="PropertyDescriptor" />s.
    /// </summary>
    public static ICollection<PropertyDescriptor> GetPropertyDescriptors(this Type @this)
    {
        var instance = @this.CreateInstance();
        var control = instance == null ? null : @this.CreateInstance();
        return @this.GetPropertyDescriptors(new HashSet<Type> { @this }, instance, control);
    }

    /// <summary>
    ///     Map the readable, non-indexer public instance properties declared on one of the
    ///     <paramref name="declaringTypes" /> to <see cref="PropertyDescriptor" />s, reading the
    ///     default values from <paramref name="instance" />.
    /// </summary>
    internal static ICollection<PropertyDescriptor> GetPropertyDescriptors(this Type @this,
        ICollection<Type> declaringTypes, object? instance, object? control)
    {
        return @this.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => x.DeclaringType != null && declaringTypes.Contains(x.DeclaringType))
            .Where(x => x.GetIndexParameters().Length == 0 && x.GetGetMethod() != null)
            .Where(x => !Attribute.IsDefined(x, typeof(IgnoreForScriptAttribute), true))
            .Select(x => new PropertyDescriptor(x, ReadDefaultValue(x, instance, control)))
            .ToList();
    }

    /// <summary>
    ///     Iterate over every field of the given <see cref="Type" />
    ///     and map them to <see cref="FieldDescriptor" />s.
    /// </summary>
    public static ICollection<FieldDescriptor> GetFieldDescriptors(this Type @this)
    {
        var instance = @this.CreateInstance();
        var control = instance == null ? null : @this.CreateInstance();
        return @this.GetFieldDescriptors(new HashSet<Type> { @this }, instance, control);
    }

    /// <summary>
    ///     Map the public (static and instance) fields declared on one of the
    ///     <paramref name="declaringTypes" /> to <see cref="FieldDescriptor" />s.
    /// </summary>
    internal static ICollection<FieldDescriptor> GetFieldDescriptors(this Type @this,
        ICollection<Type> declaringTypes, object? instance, object? control)
    {
        return @this.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static |
                               BindingFlags.FlattenHierarchy)
            .Where(x => x.DeclaringType != null && declaringTypes.Contains(x.DeclaringType))
            .Where(x => !Attribute.IsDefined(x, typeof(IgnoreForScriptAttribute), true))
            .Select(x => new FieldDescriptor(x, ReadDefaultValue(x, instance, control)))
            .ToList();
    }

    private static object? ReadDefaultValue(MemberInfo member, object? instance, object? control)
    {
        var value = member.TryGetValue(instance);
        return control == null
            ? value
            : ReflectionExtensions.NormalizeRuntimeDefault(value, member.TryGetValue(control));
    }

    public static bool IsPropertyInherited(this ClassDescriptor model, string propertyName)
    {
        var parent = model.Parent;
        while (parent != null)
        {
            var sameName = parent.Properties.ContainsKey(propertyName);
            if (sameName)
                return true;

            parent = parent.Parent;
        }

        return false;
    }

    public static bool IsApplicable(this ClassDescriptor descriptor)
    {
        return descriptor.Type.IsScriptModelType();
    }

    /// <summary>
    ///     If the given class or struct is marked with <see cref="ConvertToScriptAttribute" /> or implements
    ///     <see cref="IScriptModel" />, and is not excluded with <see cref="IgnoreForScriptAttribute" />.
    /// </summary>
    internal static bool IsScriptModelType(this Type type)
    {
        var isClassOrStruct = type.IsClass || type is { IsValueType: true, IsEnum: false, IsPrimitive: false };
        if (!isClassOrStruct || type.GetCustomAttributes(typeof(IgnoreForScriptAttribute), true).Any())
            return false;

        return type.GetCustomAttributes(typeof(ConvertToScriptAttribute), true).Any() ||
               type.IsOrInheritsInterface<IScriptModel>();
    }

    /// <summary>
    ///     If the given enum is explicitly marked with <see cref="ConvertToScriptAttribute" />.
    /// </summary>
    internal static bool IsMarkedForScript(this Type type)
    {
        return type.GetCustomAttributes(typeof(ConvertToScriptAttribute), false).Any();
    }
}