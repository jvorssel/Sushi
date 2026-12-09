using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Sushi.Configurations;
using Sushi.Enum;
using Sushi.TestModels;
using Xunit;

namespace Sushi.Tests;

public sealed class HappyFlowTests : TestBase
{
    private const string SourcePath = "TestResults";
    private const string SolutionFileName = "JVorssel.Sushi.sln";

    private static string GetFilePath(string fileName)
    {
        // Walk up from the test assembly until the solution file is found,
        // so the output location does not depend on the name of the clone folder.
        var directory = new DirectoryInfo(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            directory = directory.Parent;

        if (directory == null)
            throw new DirectoryNotFoundException($"Unable to locate '{SolutionFileName}' above the test assembly.");

        return Path.Combine(directory.FullName, SourcePath, fileName);
    }

    private string XmlDocPath => Path.Combine(Environment.CurrentDirectory, XmlFileName);

    [Fact]
    public void LoadCorrectlyTest()
    {
        // Arrange
        var assembly = typeof(PersonViewModel).Assembly;

        // Act
        var converter = new SushiConverter(assembly).UseDocumentation(XmlDocPath);

        // Assert
        Assert.NotNull(converter.Documentation);
        Assert.True(converter.Documentation.Members.Any());
    }

    [Fact]
    public void ECMAScript5_CompileTest()
    {
        // Arrange
        var assembly = typeof(PersonViewModel).Assembly;
        var converter = new SushiConverter(assembly).UseDocumentation(XmlDocPath);

        // Act
        var script = converter.ECMAScript5().ToString();

        WriteToFile(script, GetFilePath("models.es5.js"));
    }

    [Fact]
    public void ECMAScript5_WithUnderscore_CompileTest()
    {
        // Arrange
        var assembly = typeof(PersonViewModel).Assembly;
        var converter = new SushiConverter(assembly).UseDocumentation(XmlDocPath);

        // Act
        var script = converter.ECMAScript5()
            .IncludeUnderscoreMapper()
            .ToString();

        WriteToFile(script, GetFilePath("models.es5.map.js"));
    }

    [Fact]
    public void ECMAScript6_CompileTest()
    {
        // Arrange
        var assembly = typeof(PersonViewModel).Assembly;
        var converter = new SushiConverter(assembly).UseDocumentation(XmlDocPath);

        // Act
        var script = converter.ECMAScript6().ToString();
        WriteToFile(script, GetFilePath("models.es6.js"));
    }

    [Fact]
    public void Typescript_CompileTest()
    {
        // Arrange
        var assembly = typeof(PersonViewModel).Assembly;
        var config = new DefaultConverterConfig
        {
            Strict = false
        };
        var converter = new SushiConverter(assembly).UseDocumentation(XmlDocPath);

        // Act
        var script = converter.TypeScript(config).ToString();

        WriteToFile(script, GetFilePath("models.latest.ts"));
    }

    [Fact]
    public void Typescript_WithoutComments_CompileTest()
    {
        // Arrange
        // 1) Get the assembly with the exported types.
        var assembly = typeof(PersonViewModel).Assembly;
        var converter = new SushiConverter(assembly);
        var config = new DefaultConverterConfig
        {
            Strict = false
        };

        // Act
        // 2) Specify the target language and invoke ToString().
        var script = converter.TypeScript(config).ToString();

        // 3) The resulting script can be written to a file(stream).
        WriteToFile(script, GetFilePath("models.no-comments.ts"));
    }

    [Fact]
    public void Typescript_Interfaces_CompileTest()
    {
        // Arrange
        var assembly = typeof(PersonViewModel).Assembly;
        var config = new DefaultConverterConfig
        {
            Strict = false,
            OutputKind = ScriptOutputKind.Interface
        };
        var converter = new SushiConverter(assembly).UseDocumentation(XmlDocPath);

        // Act
        var script = converter.TypeScript(config).ToString();

        // Assert
        Assert.DoesNotContain("export class", script);
        Assert.DoesNotContain("constructor(", script);
        WriteToFile(script, GetFilePath("models.interfaces.ts"));
    }
}