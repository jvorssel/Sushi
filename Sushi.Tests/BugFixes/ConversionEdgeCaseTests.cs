using System;
using System.Collections.Generic;
using Sushi.Attributes;
using Sushi.Configurations;
using Sushi.Documentation;
using Xunit;

namespace Sushi.Tests.BugFixes;

/// <summary>
///     Regression tests for conversion edge cases that produced invalid or incorrect script.
/// </summary>
public sealed class ConversionEdgeCaseTests
{
    public enum Color
    {
        Red,
        Green
    }

    public enum UnusedEnum
    {
        Foo
    }

    [ConvertToScript]
    public enum EmptyEnum
    {
    }

    [ConvertToScript]
    public enum LongEnum : long
    {
        One = 1,
        Huge = 5000000000
    }

    [ConvertToScript]
    public enum ByteEnum : byte
    {
        A = 1
    }

    [ConvertToScript]
    public class StringModel
    {
        public string Quoted { get; set; } = "say \"hi\" \\ \n\t";
    }

    [ConvertToScript]
    public class NumberModel
    {
        public double Large { get; set; } = 1e20;
        public decimal Precise { get; set; } = 12345678901234567.89m;
        public double Max { get; set; } = double.MaxValue;
        public double NotANumber { get; set; } = double.NaN;
        public float Single { get; set; } = 0.1f;
    }

    [ConvertToScript]
    public class EnumModel
    {
        public Color? MaybeColor { get; set; }
        public Dictionary<Color, int> PerColor { get; set; } = new();
    }

    [ConvertToScript]
    public class DictionaryModel
    {
        public IReadOnlyDictionary<string, int> ReadOnly { get; set; } = new Dictionary<string, int>();
        public SortedDictionary<int, string> Sorted { get; set; } = new();
        public Dictionary<Guid, bool> ByGuid { get; set; } = new();
    }

    [ConvertToScript]
    public class FieldModel
    {
        public const string Constant = "const";
        public static int Counter = 3;
        public int InstanceField = 5;
        public readonly string ReadonlyField = "readonly";
        [IgnoreForScript] public string IgnoredField = "secret";
    }

    [ConvertToScript]
    public class GetOnlyModel
    {
        public string ReadOnlyProp { get; } = "ro";
        public string this[int index] => index.ToString();
    }

    public class PlainBase
    {
        public int Inherited { get; set; } = 7;
    }

    [ConvertToScript]
    public class FromPlain : PlainBase
    {
        public int Own { get; set; } = 1;
    }

    [ConvertToScript]
    public class GenericBase<T>
    {
        public T? Value { get; set; }
    }

    public class FromGeneric : GenericBase<int>
    {
        public string Name { get; set; } = "generic";
    }

    [ConvertToScript]
    public struct StructModel
    {
        public int A { get; set; }
    }

    [ConvertToScript]
    public class RuntimeDefaults
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Fixed { get; set; } = new(2000, 1, 2, 3, 4, 5, DateTimeKind.Utc);
    }

    [ConvertToScript]
    public class UnknownTypeModel
    {
        public TimeSpan Duration { get; set; }
    }

    public static class First
    {
        [ConvertToScript]
        public class Duplicate
        {
        }
    }

    public static class Second
    {
        [ConvertToScript]
        public class Duplicate
        {
        }
    }

    private static string ToTypeScript(params Type[] types)
    {
        return new SushiConverter(types).TypeScript().ToString();
    }

    [Fact]
    public void StringDefault_ShouldBeEscapedTest()
    {
        var script = ToTypeScript(typeof(StringModel));

        Assert.Contains("quoted: string = \"say \\\"hi\\\" \\\\ \\n\\t\";", script);
    }

    [Fact]
    public void NumericDefault_ShouldNotBeTruncatedOrOverflowTest()
    {
        var script = ToTypeScript(typeof(NumberModel));

        Assert.Contains("large: number = 1E+20;", script);
        Assert.Contains("precise: number = 12345678901234567.89;", script);
        Assert.Contains("max: number = 1.7976931348623157E+308;", script);
        Assert.Contains("notANumber: number = NaN;", script);
        Assert.Contains("single: number = 0.1;", script);
    }

    [Fact]
    public void NonInt32Enums_ShouldConvertTest()
    {
        var script = ToTypeScript(typeof(LongEnum), typeof(ByteEnum), typeof(EmptyEnum));

        Assert.Contains("Huge = 5000000000", script);
        Assert.Contains("export enum ByteEnum {", script);
        Assert.Contains("export enum EmptyEnum {", script);
    }

    [Fact]
    public void Enums_OnlyMarkedOrUsedShouldBeConvertedTest()
    {
        var script = ToTypeScript(typeof(EnumModel), typeof(Color), typeof(UnusedEnum), typeof(LongEnum));

        Assert.Contains("export enum Color {", script);
        Assert.Contains("export enum LongEnum {", script);
        Assert.DoesNotContain("UnusedEnum", script);
    }

    [Fact]
    public void NullableEnum_ShouldUseEnumTypeTest()
    {
        var script = ToTypeScript(typeof(EnumModel), typeof(Color));

        Assert.Contains("maybeColor: Color | number | null = null;", script);
    }

    [Fact]
    public void Dictionaries_ShouldMapToIndexSignatureTest()
    {
        var script = ToTypeScript(typeof(DictionaryModel), typeof(EnumModel), typeof(Color));

        Assert.Contains("readOnly: { [key: string]: number } = {};", script);
        Assert.Contains("sorted: { [key: string]: string } = {};", script);
        Assert.Contains("byGuid: { [key: string]: boolean } = {};", script);
        Assert.Contains("perColor: { [key: string]: number } = {};", script);
    }

    [Fact]
    public void Fields_ShouldKeepStaticAndReadonlySemanticsTest()
    {
        var script = ToTypeScript(typeof(FieldModel));

        Assert.Contains("static readonly constant: string = \"const\";", script);
        Assert.Contains("static counter: number = 3;", script);
        Assert.Contains("    instanceField: number = 5;", script);
        Assert.Contains("    readonly readonlyField: string = \"readonly\";", script);
        Assert.Contains("if (value.instanceField !== undefined)", script);
        Assert.DoesNotContain("value.counter", script);
        Assert.DoesNotContain("ignoredField", script);
        Assert.DoesNotContain("secret", script);
    }

    [Fact]
    public void GetOnlyProperty_ShouldKeepDefaultAndSkipIndexerTest()
    {
        var script = ToTypeScript(typeof(GetOnlyModel));

        Assert.Contains("readonly readOnlyProp: string = \"ro\";", script);
        Assert.DoesNotContain("item", script, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnmarkedBaseClass_ShouldBeMergedTest()
    {
        var script = ToTypeScript(typeof(FromPlain));

        Assert.Contains("export class FromPlain {", script);
        Assert.Contains("inherited: number = 7;", script);
        Assert.Contains("own: number = 1;", script);
    }

    [Fact]
    public void ClosedGenericBaseClass_ShouldExtendWithTypeArgumentsTest()
    {
        // The generic base is not given explicitly and should be included automatically.
        var script = ToTypeScript(typeof(FromGeneric));

        Assert.Contains("export class GenericBase<T> {", script);
        Assert.Contains("export class FromGeneric extends GenericBase<number> {", script);
        Assert.True(script.IndexOf("class GenericBase", StringComparison.Ordinal) <
                    script.IndexOf("class FromGeneric", StringComparison.Ordinal));
    }

    [Fact]
    public void Struct_ShouldConvertTest()
    {
        var script = ToTypeScript(typeof(StructModel));

        Assert.Contains("export class StructModel {", script);
        Assert.Contains("a: number = 0;", script);
    }

    [Fact]
    public void RuntimeDefaults_ShouldBeDeterministicTest()
    {
        var first = ToTypeScript(typeof(RuntimeDefaults));
        var second = ToTypeScript(typeof(RuntimeDefaults));

        Assert.Equal(first, second);
        Assert.Contains("id: string = \"00000000-0000-0000-0000-000000000000\";", first);
        Assert.Contains("created: string = (new Date()).toISOString();", first);
        Assert.Contains("fixed: string = \"2000-01-02T03:04:05.000Z\";", first);
    }

    [Fact]
    public void DuplicateNames_ShouldThrowTest()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new SushiConverter(typeof(First.Duplicate), typeof(Second.Duplicate)));

        Assert.Contains("'Duplicate'", exception.Message);
    }

    [Fact]
    public void Strict_UnknownType_ShouldThrowTest()
    {
        var converter = new SushiConverter(typeof(UnknownTypeModel));

        Assert.Contains("duration!: any;", converter.TypeScript().ToString());
        Assert.Throws<InvalidOperationException>(() =>
            converter.TypeScript(new DefaultConverterConfig { Strict = true }).ToString());
    }

    [Fact]
    public void EcmaScript6_MapFrom_ShouldUseClassNameTest()
    {
        var script = new SushiConverter(typeof(StringModel)).ECMAScript6().ToString();

        Assert.Contains("return Object.assign(new StringModel(), obj);", script);
    }

    [Fact]
    public void XmlDocumentation_NestedAndGenericTypes_ShouldMatchTest()
    {
        var nested = new XmlSummaryDescriptor(
            "Sushi.Tests.BugFixes.ConversionEdgeCaseTests.First.Duplicate", ReferenceType.Type,
            new Dictionary<string, string>());
        var generic = new XmlSummaryDescriptor(
            "Sushi.Tests.BugFixes.ConversionEdgeCaseTests.GenericBase`1", ReferenceType.Type,
            new Dictionary<string, string>());

        Assert.True(nested.IsSameType(typeof(First.Duplicate)));
        Assert.False(nested.IsSameType(typeof(Second.Duplicate)));
        Assert.True(generic.IsSameType(typeof(GenericBase<>)));
    }
}
