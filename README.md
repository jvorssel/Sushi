# Sushi: convert .NET classes to TypeScript and JavaScript

[![NuGet](https://img.shields.io/nuget/v/SushiScriptCore.svg)](https://www.nuget.org/packages/SushiScriptCore)

**Currently supports** ([sample output](https://github.com/jvorssel/Sushi/tree/master/TestResults))

- **TypeScript** classes or interfaces
- **ECMAScript 5**
- **ECMAScript 6**

**Author**

Jeroen Vorsselman, **[GitHub](https://github.com/jvorssel)**

---

## Features
- Converts .NET classes, structs and enums to script languages (TypeScript / ECMAScript)
- Compiled using **[.NET Standard 2.0](https://learn.microsoft.com/en-us/dotnet/standard/net-standard?tabs=net-standard-2-0)**
- Supports native types, type inheritance, generics and enum types
- Adds documentation using the generated MS build XML file
- Covered by unit tests; the generated sample output in `TestResults/` type-checks with `tsc --strict`
---
## About
``` 
// The MSBuild XML documentation file of the assembly with the models (optional, adds JSDoc comments).
string xmlDocPath = Path.Combine(Environment.CurrentDirectory, "Sushi.TestModels.xml");

// Specify the types to convert using a Type[] or an Assembly (its exported types).
Assembly assembly = typeof(PersonViewModel).Assembly;
SushiConverter converter = new SushiConverter(assembly).UseDocumentation(xmlDocPath);

// Specify the script language and convert by invoking ToString().
var config = new DefaultConverterConfig { Indent = "  " };
string result = converter.TypeScript(config).ToString();
```

Create a new `SushiConverter` instance with the given `Assembly` or `Type[]` that contain the types you want to convert.  
These classes (or structs) must be decorated with the `ConvertToScriptAttribute` or inherit the `IScriptModel` interface. Classes, properties and fields can be excluded using the `IgnoreForScriptAttribute`.
The converter contains a collection of type- and enum-descriptors. These are used to generate script models.  

**Conversion rules**
- Enums are converted when they are marked with `ConvertToScriptAttribute` or used by one of the converted models.
- Members of base classes that are not converted themselves are merged into the derived model; converted base classes are included automatically and generate `extends` (including generic arguments, e.g. `extends Base<number>`).
- Default values are read from a new instance. Defaults that are generated at runtime, such as `Guid.NewGuid()` or `DateTime.Now`, are written as the type's default value (an empty Guid, or the current date for dates) so the output is deterministic.
- Two converted types with the same name throw an `InvalidOperationException`, as they would collide in the output.
- Types without a script equivalent become `any`; set `DefaultConverterConfig.Strict = true` to throw instead.
- Customize the output by overriding `DefaultTypeMap` / `DefaultValueMap` and assigning them to the config.

## TypeScript interfaces
For DTOs that only describe the shape of an API, emit `export interface` declarations instead of classes:

```
var config = new DefaultConverterConfig
{
    OutputKind = ScriptOutputKind.Interface, // default: ScriptOutputKind.Class
    OptionalProperties = false               // true writes every member as "name?: type"
};
string result = converter.TypeScript(config).ToString();
```

```typescript
export interface Customer extends Entity<number> {
    name: string;
    nickname: string | null;
    readonly version: number;
}
```

- Members have no default values and the interface has no constructor; `override` and `!` are not used.
- Nullable members keep `| null`, readonly fields and get-only properties keep `readonly`.
- Static members (including `const`) are left out, because an interface cannot declare them. Use class output if you need them.
- Inheritance and generics work as with classes (`extends Entity<number>`), and JSDoc comments are kept.
- Enums are emitted as `export enum`, the same as in class output.
- `OutputKind` and `OptionalProperties` only apply to the TypeScript converter; the ECMAScript converters always emit classes.


## Helpers
You can check if a type exists using: 
`IsSushiType(IConvertModels converter, Type type, out Type resolvedType) : boolean`

You can convert types using:
`TypeScriptConverter.ResolveScriptType(Type type, string prefix = "") : string`

You can get the script default value using:
`TypeScriptConverter.ResolveDefaultValue(IPropertyDescriptor prop) : string`

## Conversion result
### C# class
```
/// <summary>
///     Simple model to verify complex types.
/// </summary>
public sealed class TypeModel : ViewModel
{
  /// <summary>
  ///     A nullable boolean.
  /// </summary>
  public bool? NullableBool { get; set; } = null;
  
  /// <summary>
  ///     A nullable string, defaults to null.
  /// </summary>
  public string? NullableString { get; set; } = null;
  
  /// <summary>
  ///     A readonly string.
  /// </summary>
  public readonly string ReadonlyString = "readonly";
  
  /// <inheritdoc cref="Guid" />
  public new Guid Guid { get; set; } = Guid.NewGuid();
  
  /// <summary>
  ///     A DateTime instance.
  /// </summary>
  public DateTime Date{get;set;} = DateTime.Now;
  
  public StudentViewModel Student { get; set; } = new StudentViewModel();
  
  public List<StudentViewModel> Students { get; set; }
  
  public Dictionary<string, StudentViewModel[]> StudentPerClass { get; set; } = new ();
}
```
### Typescript class

```typescript
/**
 * Simple model to verify complex types.
 * Sushi.TestModels.TypeModel
 * @extends ViewModel
 */
export class TypeModel extends ViewModel {

    /**
     * A nullable boolean.
     * @type (boolean | null)
     */
    nullableBool: boolean | null = null;

    /**
     * A nullable string, defaults to null.
     * @type (string | null)
     */
    nullableString: string | null = null;

    /**
     * .
     * @type (string)
     */
    override guid: string = "00000000-0000-0000-0000-000000000000";

    /**
     * A DateTime instance.
     * @type (string)
     */
    date: string = (new Date()).toISOString();
    student: StudentViewModel = new StudentViewModel();
    students: Array<StudentViewModel> = [];
    studentPerClass: { [key: string]: Array<StudentViewModel> } = {};

    /**
     * A readonly string.
     * @type (string)
     */
    readonly readonlyString: string = "readonly";

    constructor(value: Partial<TypeModel> = {}) {
        super(value);

        if (value.nullableBool !== undefined) this.nullableBool = value.nullableBool;
        if (value.nullableString !== undefined) this.nullableString = value.nullableString;
        if (value.guid !== undefined) this.guid = value.guid;
        if (value.date !== undefined) this.date = value.date;
        if (value.student !== undefined) this.student = value.student;
        if (value.students !== undefined) this.students = value.students;
        if (value.studentPerClass !== undefined) this.studentPerClass = value.studentPerClass;
    }
}
```
