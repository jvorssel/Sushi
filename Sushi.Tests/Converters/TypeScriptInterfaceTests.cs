using System;
using System.Collections.Generic;
using System.IO;
using Sushi.Attributes;
using Sushi.Configurations;
using Sushi.Enum;
using Sushi.TestModels;
using Xunit;

namespace Sushi.Tests.Converters;

/// <summary>
///     Tests for <see cref="ScriptOutputKind.Interface" /> output of the TypeScript converter.
/// </summary>
public sealed class TypeScriptInterfaceTests : TestBase
{
    public enum Status
    {
        Active,
        Inactive
    }

    [ConvertToScript]
    public class Entity<TKey>
    {
        public TKey Id { get; set; } = default!;
        public DateTime Created { get; set; }
    }

    [ConvertToScript]
    public class Customer : Entity<int>
    {
        public const string Prefix = "C";
        public static int Count = 3;

        public string Name { get; set; } = "unknown";
        public string? Nickname { get; set; }
        public int? Age { get; set; }
        public Status Status { get; set; }
        public Status? PreviousStatus { get; set; }
        public List<Address> Addresses { get; set; } = new();
        public Dictionary<string, int> Scores { get; set; } = new();
        public string Display => Name;
        public readonly int Version = 1;
    }

    [ConvertToScript]
    public class Address
    {
        public string Street { get; set; } = string.Empty;
    }

    [ConvertToScript]
    public class Page<TItem>
    {
        public List<TItem> Items { get; set; } = new();
        public long Total { get; set; }
    }

    private static readonly Type[] Types =
        { typeof(Entity<>), typeof(Customer), typeof(Address), typeof(Page<>), typeof(Status) };

    private static string ToInterfaces(bool optional = false)
    {
        var config = new DefaultConverterConfig
        {
            OutputKind = ScriptOutputKind.Interface,
            OptionalProperties = optional
        };
        return new SushiConverter(Types).TypeScript(config).ToString();
    }

    [Fact]
    public void Interface_ShouldDeclareInterfacesWithoutClassesOrConstructors()
    {
        var script = ToInterfaces();

        Assert.Contains("export interface Address {", script);
        Assert.Contains("export interface Page<TItem> {", script);
        Assert.DoesNotContain("export class", script);
        Assert.DoesNotContain("constructor(", script);
        Assert.DoesNotContain(" = ", script.Replace("Active = 0", string.Empty).Replace("Inactive = 1", string.Empty));
    }

    [Fact]
    public void Interface_ShouldExtendClosedGenericParent()
    {
        var script = ToInterfaces();

        Assert.Contains("export interface Entity<TKey> {", script);
        Assert.Contains("    id: TKey;", script);
        Assert.Contains("export interface Customer extends Entity<number> {", script);
    }

    [Fact]
    public void Interface_ShouldResolveMemberTypes()
    {
        var script = ToInterfaces();

        Assert.Contains("    name: string;", script);
        Assert.Contains("    nickname: string | null;", script);
        Assert.Contains("    age: number | null;", script);
        Assert.Contains("    status: Status | number;", script);
        Assert.Contains("    previousStatus: Status | number | null;", script);
        Assert.Contains("    addresses: Array<Address>;", script);
        Assert.Contains("    scores: { [key: string]: number };", script);
        Assert.Contains("    items: Array<TItem>;", script);
        Assert.Contains("    created: string;", script);
    }

    [Fact]
    public void Interface_ShouldKeepReadonlyAndSkipStaticMembers()
    {
        var script = ToInterfaces();

        Assert.Contains("    readonly display: string;", script);
        Assert.Contains("    readonly version: number;", script);
        Assert.DoesNotContain("prefix", script);
        Assert.DoesNotContain("count", script);
        Assert.DoesNotContain("static", script);
    }

    [Fact]
    public void Interface_ShouldNotUseOverrideOrDefiniteAssignment()
    {
        var script = ToInterfaces();

        Assert.DoesNotContain("override", script);
        Assert.DoesNotContain("!:", script);
    }

    [Fact]
    public void Interface_ShouldLeaveEnumsUnchanged()
    {
        var classScript = new SushiConverter(Types).TypeScript().ToString();
        var interfaceScript = ToInterfaces();

        const string expectedEnum = "export enum Status {";
        Assert.Contains(expectedEnum, interfaceScript);
        var enumStart = classScript.IndexOf(expectedEnum, StringComparison.Ordinal);
        var enumEnd = classScript.IndexOf('}', enumStart);
        Assert.Contains(classScript.Substring(enumStart, enumEnd - enumStart + 1), interfaceScript);
    }

    [Fact]
    public void Interface_OptionalProperties_ShouldMarkMembersOptional()
    {
        var script = ToInterfaces(optional: true);

        Assert.Contains("    name?: string;", script);
        Assert.Contains("    nickname?: string | null;", script);
        Assert.Contains("    readonly version?: number;", script);
        Assert.Contains("    id?: TKey;", script);
    }

    [Fact]
    public void OptionalProperties_ShouldNotAffectClassOutput()
    {
        var defaultScript = new SushiConverter(Types).TypeScript().ToString();
        var config = new DefaultConverterConfig { OutputKind = ScriptOutputKind.Class, OptionalProperties = true };
        var classScript = new SushiConverter(Types).TypeScript(config).ToString();

        Assert.Equal(defaultScript, classScript);
    }

    [Fact]
    public void Interface_ShouldKeepJsDoc()
    {
        var xmlDocPath = Path.Combine(Environment.CurrentDirectory, XmlFileName);
        var config = new DefaultConverterConfig { OutputKind = ScriptOutputKind.Interface };
        var script = new SushiConverter(typeof(GenericStandalone<>))
            .UseDocumentation(xmlDocPath)
            .TypeScript(config)
            .ToString();

        Assert.Contains("A Generic class for a collection and a total amount of available entries.", script);
        Assert.Contains("     * The total amount of available entries.", script);
        Assert.Contains("     * @type (number)", script);
        Assert.Contains("export interface GenericStandalone<TEntry> {", script);
        Assert.Contains("    totalAmount: number;", script);
    }
}
