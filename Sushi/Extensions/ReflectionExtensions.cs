using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using Sushi.Descriptors;

namespace Sushi.Extensions;

internal static class ReflectionExtensions
{
    /// <summary>
    ///     Attempts to create an instance of the given type.
    ///     Does not support generic type defs, interfaces or abstract classes
    ///     and it uses the default value for constructors with parameters.
    /// </summary>
    internal static object? CreateInstance(this Type type)
    {
        if (type.IsInterface || type.IsAbstract || type.ContainsGenericParameters)
            return null;

        try
        {
            // Structs always have an implicit parameterless constructor.
            var emptyCtor = type.GetConstructor(Type.EmptyTypes);
            if (emptyCtor != null || type.IsValueType)
                return Activator.CreateInstance(type);
        }
        catch
        {
            return null;
        }

        // Try every public constructor with default arguments until one succeeds.
        foreach (var ctor in type.GetConstructors())
            try
            {
                var arguments = ctor.GetParameters().Select(x => GetDefault(x.ParameterType)).ToArray();
                return ctor.Invoke(arguments);
            }
            catch
            {
                // Try the next constructor.
            }

        return null;
    }

    private static object? GetDefault(Type type)
    {
        // Source: https://stackoverflow.com/questions/407337/net-get-default-value-for-a-reflected-propertyinfo
        // If no Type was supplied, if the Type was a reference type, or if the Type was a System.Void, return null
        if (!type.IsValueType || type == typeof(void))
            return null;

        // If the supplied Type has generic parameters, its default value cannot be determined
        if (type.ContainsGenericParameters)
            throw new ArgumentException(
                "{" + MethodBase.GetCurrentMethod() + "} Error:\n\nThe supplied value type <" + type +
                "> contains generic parameters, so the default value cannot be retrieved");

        // If the Type is a primitive type, or if it is another publicly-visible value type (i.e. struct), return a 
        //  default instance of the value type
        if (type is { IsPrimitive: false, IsNotPublic: true })
            throw new ArgumentException("{" + MethodBase.GetCurrentMethod() + "} Error:\n\nThe supplied value type <" +
                                        type +
                                        "> is not a publicly-visible type, so the default value cannot be retrieved");
        try
        {
            return Activator.CreateInstance(type);
        }
        catch (Exception e)
        {
            throw new ArgumentException(
                "{" + MethodBase.GetCurrentMethod() +
                "} Error:\n\nThe Activator.CreateInstance method could not " +
                "create a default instance of the supplied value type <" + type +
                "> (Inner Exception message: \"" + e.Message + "\")",
                e);
        }
    }

    /// <summary>
    ///     Read the value of the given property or field <paramref name="member" /> from the <paramref name="instance" />,
    ///     returns <c>null</c> when there is no instance or the getter throws.
    /// </summary>
    internal static object? TryGetValue(this MemberInfo member, object? instance)
    {
        try
        {
            return member switch
            {
                FieldInfo { IsStatic: true } field => field.GetValue(null),
                FieldInfo field when instance != null => field.GetValue(instance),
                PropertyInfo property when instance != null => property.GetValue(instance),
                _ => null
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    ///     Value-type defaults that differ between two fresh instances (e.g. <see cref="Guid.NewGuid" /> or
    ///     <see cref="DateTime.Now" />) are generated at runtime; replace them with the type's default value
    ///     so the generated script is deterministic.
    /// </summary>
    internal static object? NormalizeRuntimeDefault(object? value, object? controlValue)
    {
        if (value == null || Equals(value, controlValue) || !value.GetType().IsValueType)
            return value;

        return Activator.CreateInstance(value.GetType());
    }

    /// <summary>
    ///     Get the <see cref="PropertyInfo" /> of the property <paramref name="propertyLambda" /> in
    ///     <typeparamref name="TSource" />.
    /// </summary>
    internal static PropertyInfo GetPropertyInfo<TSource, TProperty>(this TSource @this,
        Expression<Func<TSource, TProperty>> propertyLambda,
        bool checkReflectedType = false)
    {
        var type = typeof(TSource);
        if (typeof(TSource) == typeof(Type))
            type = @this as Type;

        var unary = propertyLambda.Body as UnaryExpression;
        var member = unary?.Operand as MemberExpression ?? propertyLambda.Body as MemberExpression;
        if (member == null)
            throw new ArgumentException($"Expression '{propertyLambda}' refers to a method, not a property.",
                nameof(propertyLambda));

        var propInfo = member.Member as PropertyInfo;
        if (propInfo == null)
            throw new ArgumentException($"Expression '{propertyLambda}' refers to a field, not a property.",
                nameof(propertyLambda));

        var reflectedType = propInfo.ReflectedType!;
        if (type != reflectedType && !type!.IsSubclassOf(reflectedType) &&
            checkReflectedType)
            throw new ArgumentException(
                $"Expression '{propertyLambda}' refers to a property that is not from type {type}.",
                nameof(propertyLambda));

        return propInfo;
    }

    /// <summary>
    ///     A T extension method that query if '@this' is type or inherits of.
    /// </summary>
    internal static bool IsOrInheritsInterface<T>(this Type objectType)
    {
        var type = typeof(T);
        if (!type.IsInterface)
            throw new ArgumentException($"Expected {type.Name} to be an interface.");

        var interfaces = objectType.GetInterfaces();
        return objectType == type || interfaces.Any(x => x.Name == type.Name);
    }

    /// <summary>
    ///     Simple check if the given <see cref="Type" /> is <see cref="Nullable" />.
    /// </summary>
    internal static bool IsNullable(this Type @this)
    {
        return !@this.IsClass && Nullable.GetUnderlyingType(@this) != null;
    }

    /// <summary>
    ///     If the given type is a dictionary.
    /// </summary>
    internal static bool IsDictionary(this Type type)
    {
        return type.GetDictionaryTypes() != null;
    }

    /// <summary>
    ///     Get the key and value <see cref="Type" /> when the given <paramref name="type" /> is, or implements,
    ///     <see cref="IDictionary{TKey,TValue}" /> or <see cref="IReadOnlyDictionary{TKey,TValue}" />.
    /// </summary>
    internal static Type[]? GetDictionaryTypes(this Type type)
    {
        static bool IsDictionaryInterface(Type t)
        {
            if (!t.IsGenericType)
                return false;

            var definition = t.GetGenericTypeDefinition();
            return definition == typeof(IDictionary<,>) || definition == typeof(IReadOnlyDictionary<,>);
        }

        var dictionaryType = IsDictionaryInterface(type)
            ? type
            : type.GetInterfaces().FirstOrDefault(IsDictionaryInterface);

        return dictionaryType?.GetGenericArguments();
    }

    /// <summary>
    ///     Get the element <see cref="Type" /> of an array or <see cref="IEnumerable{T}" />,
    ///     falls back to <see cref="object" /> for non-generic collections.
    /// </summary>
    internal static Type GetEnumerableElementType(this Type type)
    {
        if (type.IsArray)
            return type.GetElementType()!;

        static bool IsEnumerableInterface(Type t)
        {
            return t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>);
        }

        var enumerableType = IsEnumerableInterface(type)
            ? type
            : type.GetInterfaces().FirstOrDefault(IsEnumerableInterface);

        return enumerableType?.GetGenericArguments()[0] ?? typeof(object);
    }

    /// <summary>
    ///     The given <paramref name="type" /> and every type it is composed of
    ///     (nullable underlying type, array element and generic arguments).
    /// </summary>
    internal static IEnumerable<Type> GetComposingTypes(this Type type)
    {
        yield return type;

        var nested = type.IsArray
            ? new[] { type.GetElementType()! }
            : type.IsGenericType
                ? type.GetGenericArguments()
                : Type.EmptyTypes;

        foreach (var composingType in nested.SelectMany(GetComposingTypes))
            yield return composingType;
    }

    /// <summary>
    ///     If the given type is an array.
    /// </summary>
    internal static bool IsArrayType(this Type type)
    {
        var isInterfaceArray = type.IsOrInheritsInterface<IEnumerable>() || type.IsArray;
        var isString = type == typeof(string);
        var isDict = type.IsDictionary();

        return isInterfaceArray && !isString && !isDict;
    }

    /// <summary>
    ///		Get the first base type if generic or array.
    /// </summary>
    internal static Type? GetBaseType(this Type type, IReadOnlyCollection<ITypeDescriptor>? descriptors = null,
        bool deep = true)
    {
        var currentType = type;

        while (true)
        {
            if (descriptors != null && descriptors.Any(x => x.Type == currentType))
                return currentType;

            if (currentType is { IsGenericType: false, IsArray: false, IsGenericTypeDefinition: false })
            {
                if (descriptors != null && descriptors.All(x => x.Type != currentType))
                    return null;

                return currentType;
            }

            if (currentType.IsArray)
            {
                currentType = currentType.GetElementType() ?? currentType;
                if (!deep)
                    return currentType;
            }
            else if (currentType.IsGenericType)
            {
                currentType = currentType.GetGenericArguments().First();
                if (!deep)
                    return currentType;
            }
            else
            {
                return currentType;
            }
        }
    }


    internal static bool IsPropertyHidingBaseClassProperty(this Type? derivedType, string propertyName)
    {
        // Get the base type of the derived type
        var baseType = derivedType?.BaseType;

        // Ensure the base type is not null (i.e., derivedType is not Object)
        if (derivedType == null || baseType == null) return false;

        // Get the property from the derived class
        var derivedProperty = derivedType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (derivedProperty == null)
            throw new ArgumentException($"Property '{propertyName}' does not exist in type '{derivedType.Name}'.");

        // Get the property from the base class
        var baseProperty = baseType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (baseProperty == null) return false;

        // Get the getter methods for both properties
        var baseMethod = baseProperty.GetGetMethod();
        var derivedMethod = derivedProperty.GetGetMethod();

        // Compare the methods to determine if they are different
        return derivedMethod != null && baseMethod != null && derivedMethod != baseMethod;
    }
}