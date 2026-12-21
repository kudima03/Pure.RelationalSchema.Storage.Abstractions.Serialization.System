using System.Text.Json;
using Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests;

// The files in Golden were written by the released package 0.1.0-preview.1.2.0
// from the values in SampleData, with the options of the same name.
public sealed record ReleasedOutputTests
{
    public static TheoryData<string> OptionNames()
    {
        return [.. SampleData.OptionNames()];
    }

    private static string Golden(string value, string options)
    {
        return File.ReadAllText(Path.Combine("Golden", $"{value}.{options}.json"));
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesCellAsReleased(string options)
    {
        Assert.Equal(
            Golden("cell", options),
            JsonSerializer.Serialize<ICell>(
                SampleData.Cell(),
                SampleData.Options(options)
            )
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesRowAsReleased(string options)
    {
        Assert.Equal(
            Golden("row", options),
            JsonSerializer.Serialize<IRow>(SampleData.Row(), SampleData.Options(options))
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesTableDataSetAsReleased(string options)
    {
        Assert.Equal(
            Golden("table", options),
            JsonSerializer.Serialize<IStoredTableDataSet>(
                SampleData.TableDataSet(),
                SampleData.Options(options)
            )
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesSchemaDataSetAsReleased(string options)
    {
        Assert.Equal(
            Golden("schema", options),
            JsonSerializer.Serialize<IStoredSchemaDataSet>(
                SampleData.SchemaDataSet(),
                SampleData.Options(options)
            )
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesCellRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden("cell", options),
            JsonSerializer.Serialize(SampleData.Cell(), SampleData.Options(options))
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesRowRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden("row", options),
            JsonSerializer.Serialize(SampleData.Row(), SampleData.Options(options))
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesTableDataSetRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden("table", options),
            JsonSerializer.Serialize(
                SampleData.TableDataSet(),
                SampleData.Options(options)
            )
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesSchemaDataSetRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden("schema", options),
            JsonSerializer.Serialize(
                SampleData.SchemaDataSet(),
                SampleData.Options(options)
            )
        );
    }

    [Theory]
    [MemberData(nameof(OptionNames))]
    public void WritesObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden("schema", options),
            JsonSerializer.Serialize<object>(
                SampleData.SchemaDataSet(),
                SampleData.Options(options)
            )
        );
    }
}
