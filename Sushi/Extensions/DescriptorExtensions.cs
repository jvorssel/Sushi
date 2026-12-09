using Sushi.Descriptors;

namespace Sushi.Extensions;

internal static class DescriptorExtensions
{
    /// <summary>
    ///		Flatten the <see cref="ClassDescriptor"/> tree to a flat list.
    /// </summary>
    internal static IEnumerable<ClassDescriptor> Flatten(this IEnumerable<ClassDescriptor> tree)
    {
        foreach (var cd in tree)
        {
            yield return cd;
            foreach (var cdc in cd.Children.Flatten())
                yield return cdc;
        }
    }
    
    internal static IEnumerable<ClassDescriptor> BuildTree(this IEnumerable<ClassDescriptor> values)
    {
        var flat = values.ToList();
        var dict = flat.ToDictionary(x => x.Type, x => x);

        var tree = new HashSet<ClassDescriptor>();
        foreach (var cd in flat)
        {
            if (cd.ParentType == null)
            {
                tree.Add(cd);
                continue;
            }

            // A closed generic base (Base<int>) is described by its definition (Base<T>).
            var parentKey = cd.ParentType.GetModelType();
            if (!dict.TryGetValue(parentKey, out var parent))
                throw new InvalidOperationException($"Base type {cd.ParentType} for {cd.Type} is missing.");

            cd.Parent = parent;
            parent.Children.Add(cd);
        }

        return tree;
    }

    /// <summary>
    ///     The type that describes the model: the generic definition for a closed generic type.
    /// </summary>
    internal static Type GetModelType(this Type type)
    {
        return type is { IsGenericType: true, IsGenericTypeDefinition: false } ? type.GetGenericTypeDefinition() : type;
    }

    internal static bool HasParameterizedSuperConstructor(this ClassDescriptor tree)
    {
        var descriptor = tree;
        while (descriptor != null)
        {
            if (descriptor.Parent?.GenerateConstructor ?? false)
                return true;

            descriptor = descriptor.Parent;
        }

        return false;
    }
}