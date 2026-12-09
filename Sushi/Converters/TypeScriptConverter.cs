using System.Globalization;
using System.Text;
using Sushi.Descriptors;
using Sushi.Documentation;
using Sushi.Enum;
using Sushi.Extensions;
using Sushi.Helpers;
using Sushi.Interfaces;

namespace Sushi.Converters;

/// <summary>
///     Add the TypeScript class declaration to the <see cref="SushiConverter.Models" />.
/// </summary>
public sealed class TypeScriptConverter : ModelConverter
{
    /// <inheritdoc />
    public TypeScriptConverter(SushiConverter converter, IConverterConfig config) : base(converter, config)
    {
    }

    /// <inheritdoc />
    protected override IEnumerable<string> ConvertToScript(IEnumerable<ClassDescriptor> descriptors)
    {
        foreach (var line in Config.Headers)
            yield return line;

        yield return string.Empty;

        foreach (var model in EnumModels)
            yield return ToTypeScriptEnum(model);

        foreach (var model in descriptors)
            yield return Config.OutputKind == ScriptOutputKind.Interface
                ? ToTypeScriptInterface(model)
                : ToTypeScriptClass(model);
    }

    /// <summary>
    ///     Write a member of a TypeScript interface: no default value, no definite-assignment
    ///     assertion and no <c>override</c>. Static members are skipped because interfaces
    ///     cannot declare them.
    /// </summary>
    internal void ConvertInterfaceProperty(StringBuilder builder, ClassDescriptor classDescriptor,
        IPropertyDescriptor property)
    {
        var scriptType = ResolveScriptType(property.Type, string.Empty, property.IsNullable);
        if (property.Type.IsGenericParameter && !classDescriptor.GenericParameterNames.Contains(scriptType))
            throw new InvalidOperationException($"Generic parameter {scriptType} not resolved.");

        var name = ApplyCasingStyle(property.Name);
        var readonlyPrefix = property.Readonly ? "readonly " : string.Empty;
        var optionalSuffix = Config.OptionalProperties ? "?" : string.Empty;

        builder.AppendJsDoc(XmlDocument, property, Config.Indent, scriptType);
        builder.Append($"{Config.Indent}{readonlyPrefix}{name}{optionalSuffix}: {scriptType};");
    }

    internal void ConvertProperty(StringBuilder builder, ClassDescriptor classDescriptor, IPropertyDescriptor property)
    {
        var scriptType = ResolveScriptType(property.Type, string.Empty, property.IsNullable);
        if (property.Type.IsGenericParameter && !classDescriptor.GenericParameterNames.Contains(scriptType))
            throw new InvalidOperationException($"Generic parameter {scriptType} not resolved.");

        var name = ApplyCasingStyle(property.Name);
        var defaultValue = ResolveDefaultValue(property);
        if (string.IsNullOrWhiteSpace(defaultValue))
            name += "!";

        var readonlyPrefix = property is { Readonly: true, DefaultValue: not null } ? "readonly " : string.Empty;
        var staticPrefix = property.IsStatic ? "static " : string.Empty;
        var overridePrefix = classDescriptor.IsPropertyInherited(property.Name) ? "override " : string.Empty;
        var valueSuffix = string.IsNullOrWhiteSpace(defaultValue) ? string.Empty : $" = {defaultValue}";

        builder.AppendJsDoc(XmlDocument, property, Config.Indent, scriptType);
        builder.Append(
            $"{Config.Indent}{staticPrefix}{overridePrefix}{readonlyPrefix}{name}: {scriptType}{valueSuffix};");
    }

    public string ResolveScriptType(Type type, string prefix = "", bool isNullable = false)
    {
        if (type.IsGenericParameter)
            return type.Name;

        // Nullable<T> is resolved as T | null, e.g. an enum? becomes "Gender | number | null".
        var nullableUnderlyingType = Nullable.GetUnderlyingType(type);
        if (nullableUnderlyingType != null)
        {
            type = nullableUnderlyingType;
            isNullable = true;
        }

        string typeName;
        var inheritsNullable = false;
        var baseType = type.IsGenericType ? type.GetGenericTypeDefinition() : type;
        var classModel = Models.SingleOrDefault(x => x.Type == baseType);
        var dictionaryTypes = type.GetDictionaryTypes();

        if (classModel != null)
        {
            var genericArguments = type.IsGenericType
                ? string.Join(", ", GetGenericTypeArguments(type, prefix, false))
                : string.Empty;
            typeName = prefix + Config.TypeMap.GetClassType(classModel, genericArguments);
            inheritsNullable = true;
        }
        else if (dictionaryTypes != null)
        {
            // Object keys are always strings in JSON, so enum, Guid and date keys are typed as string.
            var keyType = Nullable.GetUnderlyingType(dictionaryTypes[0]) ?? dictionaryTypes[0];
            var keyScriptType = keyType.IsEnum || keyType.IsStringType() || keyType.IsDateType()
                ? "string"
                : ResolveScriptType(keyType, prefix);
            var valueScriptType = ResolveScriptType(dictionaryTypes[1], prefix);
            typeName = Config.TypeMap.GetDictionaryType(new List<string> { keyScriptType, valueScriptType });
        }
        else if (type.IsArrayType())
        {
            var elementScriptType = ResolveScriptType(type.GetEnumerableElementType(), prefix);
            typeName = Config.TypeMap.GetArrayType(elementScriptType);
            inheritsNullable = true;
        }
        else if (type.IsEnum && EnumModels.SingleOrDefault(x => x.Type == type) is { } enumModel)
        {
            typeName = Config.TypeMap.GetEnumType(enumModel);
        }
        else if (type.IsDateType())
        {
            typeName = Config.TypeMap.GetDateType();
        }
        else
        {
            var actualType = type.GetBaseType(deep: false)!;
            typeName = Config.TypeMap.GetSimpleType(actualType);
            if (Config.Strict && typeName == "any" && actualType != typeof(object))
                throw new InvalidOperationException(
                    $"No script type available for {type.FullName ?? type.Name}; mark it with " +
                    $"[ConvertToScript], include it in the converter or disable {nameof(IConverterConfig.Strict)}.");
        }

        return typeName + (isNullable && !inheritsNullable ? " | null" : string.Empty);
    }

    public string ResolveDefaultValue(IPropertyDescriptor prop)
    {
        if (prop.Type.IsGenericParameter)
            return string.Empty;

        if (prop.Type.IsArrayType())
            return Config.DefaultValueMap.GetArrayValue(prop);

        var isNullableString = prop.Type == typeof(string);
        if ((prop.IsNullable || isNullableString) && prop.DefaultValue == null)
            return Config.DefaultValueMap.GetNull();

        if (prop.DefaultValue != null)
        {
            var defaultValueType = prop.DefaultValue.GetType();
            var descriptor = Models.SingleOrDefault(x => x.Type == defaultValueType && x.HasParameterlessCtor);
            var defaultValue = Config.DefaultValueMap.GetClassValue(prop, descriptor);
            if (!string.IsNullOrWhiteSpace(defaultValue))
                return defaultValue;
        }

        if (prop.Type.IsBooleanType())
            return Config.DefaultValueMap.GetBooleanValue(prop);

        if (prop.Type.IsNumericType())
            return Config.DefaultValueMap.GetNumericValue(prop);

        if (prop.Type.IsStringType())
            return Config.DefaultValueMap.GetStringValue(prop);

        if (prop.Type.IsDateType())
            return Config.DefaultValueMap.GetDateValue(prop);

        return Config.DefaultValueMap.GetNullOrEmptyValue(prop);
    }

    internal IEnumerable<string> GetGenericTypeArguments(Type type, string prefix, bool isNullable)
    {
        if (!type.IsGenericType)
            throw new ArgumentException("Expected given type to be generic.");

        var genericTypeArgs = type.GetGenericArguments()
            .Select(x => x.IsGenericParameter ? x.Name : ResolveScriptType(x, prefix, isNullable));
        return genericTypeArgs;
    }

    private string CreatePropertyDeclaration(ClassDescriptor classDescriptor,
        IEnumerable<IPropertyDescriptor> properties)
    {
        var builder = new StringBuilder();
        foreach (var prop in properties)
        {
            ConvertProperty(builder, classDescriptor, prop);
            builder.AppendLine();
        }

        return builder.ToString();
    }

    private string CreateConstructorDeclaration(string className, ClassDescriptor model)
    {
        var builder = new StringBuilder();
        var i = Config.Indent;
        builder.AppendLine($"{i}constructor(value: Partial<{className}> = {{}}) {{");
        if (model.Parent != null)
        {
            builder.AppendLine(i + i +
                               (model.HasParameterizedSuperConstructor() ? "super(value);" : "super();"));
            builder.AppendLine();
        }

        // Skip properties without a setter and static members.
        var properties = model.Properties
            .Select(x => x.Value)
            .Where(x => x is { Readonly: false, IsStatic: false })
            .ToList();

        foreach (var name in properties.Select(prop => ApplyCasingStyle(prop.Name)))
            builder.AppendLine($"{i + i}if (value.{name} !== undefined) this.{name} = value.{name};");

        builder.Append(i + "}");
        return builder.ToString();
    }

    private static string FormatClassName(ClassDescriptor descriptor)
    {
        if (!descriptor.GenericParameterNames.Any())
            return descriptor.Name;

        var genericTypeArgs = $"<{string.Join(", ", descriptor.GenericParameterNames)}>";
        return $"{descriptor.Name}{genericTypeArgs}";
    }

    private string ToTypeScriptEnum(EnumDescriptor descriptor)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"export enum {descriptor.Name} {{");
        var members = descriptor.Values.Select(kvp =>
            $"{Config.Indent}{kvp.Key} = {kvp.Value.ToString(CultureInfo.InvariantCulture)}");
        builder.AppendLine(string.Join("," + Environment.NewLine, members));
        builder.AppendLine("}");

        return builder.ToString();
    }

    private string ToTypeScriptClass(ClassDescriptor model)
    {
        var className = FormatClassName(model);
        var properties = model.GetProperties().ToList();
        // Resolve the parent from the closed base type, e.g. "extends Base<number>" for a class deriving Base<int>.
        var parentClass = model.Parent == null
            ? string.Empty
            : $" extends {(model.ParentType != null ? ResolveScriptType(model.ParentType) : model.Parent.Name)}";

        var builder = new StringBuilder();
        builder.AppendJsDoc(XmlDocument, model);
        builder.AppendLine($"export class {className}{parentClass} {{");

        // Add properties
        builder.AppendLine(CreatePropertyDeclaration(model, properties));

        // Add constructor if available
        if (model.GenerateConstructor)
            builder.AppendLine(CreateConstructorDeclaration(className, model));

        builder.AppendLine("}");
        return builder.ToString();
    }

    private string ToTypeScriptInterface(ClassDescriptor model)
    {
        var interfaceName = FormatClassName(model);
        var properties = model.GetProperties()
            .Where(x => !x.IsStatic)
            .ToList();
        var parentInterface = model.Parent == null
            ? string.Empty
            : $" extends {(model.ParentType != null ? ResolveScriptType(model.ParentType) : model.Parent.Name)}";

        var builder = new StringBuilder();
        builder.AppendJsDoc(XmlDocument, model);
        builder.AppendLine($"export interface {interfaceName}{parentInterface} {{");

        foreach (var prop in properties)
        {
            ConvertInterfaceProperty(builder, model, prop);
            builder.AppendLine();
        }

        builder.AppendLine("}");
        return builder.ToString();
    }
}