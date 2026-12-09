using System.Reflection;
using Sushi.Descriptors;
using Sushi.Documentation;
using Sushi.Extensions;
using Sushi.Helpers;
using Sushi.Interfaces;

namespace Sushi;

/// <summary>
///     Converts a set of types to the desired class script equivalent.
/// </summary>
/// <inheritdoc />
public sealed class SushiConverter : IConvertModels
{
    public IReadOnlyCollection<ClassDescriptor> Models { get; }
    public IReadOnlyCollection<EnumDescriptor> EnumModels { get; }

    public XmlDocumentationReader? Documentation { get; private set; }

    /// <summary>
    ///     Initialize a new <see cref="SushiConverter" /> with given <paramref name="types" /> to convert.
    /// </summary>
    public SushiConverter(ICollection<Type> types)
    {
        // Closed generic types are described by their generic definition.
        var descriptors = types
            .Where(x => !x.IsEnum)
            .Select(x => x.GetModelType())
            .Distinct()
            .Select(x => new ClassDescriptor(x))
            .Where(x => x.IsApplicable)
            .ToList();

        // Include script-model base types that were not given explicitly.
        var described = new HashSet<Type>(descriptors.Select(x => x.Type));
        for (var i = 0; i < descriptors.Count; i++)
        {
            var parentType = descriptors[i].ParentType?.GetModelType();
            if (parentType != null && described.Add(parentType))
                descriptors.Add(new ClassDescriptor(parentType));
        }

        Models = descriptors
            .BuildTree()
            .Flatten()
            .ToHashSet();

        // Enums are converted when marked, or when one of the models uses them.
        var referencedTypes = new HashSet<Type>(Models
            .SelectMany(x => x.Properties.Values.Select(p => p.Type).Concat(new[] { x.ParentType }))
            .Where(x => x != null)
            .SelectMany(x => x!.GetComposingTypes())
            .Select(x => Nullable.GetUnderlyingType(x) ?? x));

        EnumModels = types
            .Where(x => x.IsEnum && (x.IsMarkedForScript() || referencedTypes.Contains(x)))
            .Distinct()
            .Select(x => new EnumDescriptor(x))
            .ToHashSet();

        EnsureUniqueNames();
    }

    /// <summary>
    ///     Script types are exported by name, so two types with the same name would collide in the output.
    /// </summary>
    private void EnsureUniqueNames()
    {
        var duplicates = Models.Select(x => (x.Name, x.Type))
            .Concat(EnumModels.Select(x => (x.Name, x.Type)))
            .GroupBy(x => x.Name)
            .Where(x => x.Count() > 1)
            .Select(x => $"'{x.Key}' ({string.Join(", ", x.Select(t => t.Type.FullName))})")
            .ToList();

        if (duplicates.Any())
            throw new InvalidOperationException(
                $"Multiple types would be converted to the same script name: {string.Join("; ", duplicates)}. " +
                $"Rename one of them or exclude it with [{nameof(Attributes.IgnoreForScriptAttribute)}].");
    }

    /// <summary>
    ///     Initialize a new <see cref="SushiConverter" /> for the given <paramref name="types" />.
    /// </summary>
    /// <inheritdoc />
    public SushiConverter(params Type[] types) : this(types.ToList())
    {
    }

    /// <summary>
    ///     Initialize a new <see cref="SushiConverter" /> and find the classes that
    ///     inherit <see cref="IScriptModel" /> in the given <paramref name="assembly" />.
    /// </summary>
    /// <inheritdoc />
    public SushiConverter(Assembly assembly) : this(assembly.ExportedTypes.ToList())
    {
    }

    /// <summary>
    ///		Use the msbuild xml file to provide documentation.
    /// </summary>
    public SushiConverter UseDocumentation(string msBuildXmlFilePath)
    {
        if (string.IsNullOrWhiteSpace(msBuildXmlFilePath))
            throw new ArgumentNullException(nameof(msBuildXmlFilePath));

        var extension = Path.GetExtension(msBuildXmlFilePath);
        if (extension != ".xml")
            throw new ArgumentException($"Expected the path '{msBuildXmlFilePath}' to lead to a XML file.");

        if (!File.Exists(msBuildXmlFilePath))
            throw new ArgumentException("XML documentation file not found.", nameof(msBuildXmlFilePath));

        Documentation = new XmlDocumentationReader(msBuildXmlFilePath);
        return this;
    }
}