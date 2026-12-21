using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Serialization.System;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.HashCodes;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests.Fakes;

internal static class SampleData
{
    public static IEnumerable<string> OptionNames()
    {
        return ["default", "indented", "web", "relaxed-snake-case"];
    }

    public static JsonSerializerOptions Options(string name)
    {
        JsonSerializerOptions options = name switch
        {
            "default" => new JsonSerializerOptions(),
            "indented" => new JsonSerializerOptions
            {
                WriteIndented = true,
                NewLine = "\n",
            },
            "web" => new JsonSerializerOptions(JsonSerializerDefaults.Web),
            "relaxed-snake-case" => new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            },
            _ => throw new ArgumentOutOfRangeException(nameof(name)),
        };

        return Options(options);
    }

    public static JsonSerializerOptions Options(JsonSerializerOptions options)
    {
        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            options.Converters.Add(converter);
        }

        foreach (JsonConverter converter in new RelationalSchemaConverters())
        {
            options.Converters.Add(converter);
        }

        foreach (JsonConverter converter in new RelationalSchemaStorageConverters())
        {
            options.Converters.Add(converter);
        }

        return options;
    }

    public static Cell Cell()
    {
        return new Cell(new String("<Ann & \"Bob\"> Zoë 日本"));
    }

    public static Row Row()
    {
        return Row("1", "<Ann & \"Bob\">", "Zoë 日本");
    }

    public static FakeStoredTableDataset TableDataSet()
    {
        return new FakeStoredTableDataset(
            Users(),
            [Row("1", "<Ann & \"Bob\">", "Zoë 日本"), Row("2", "Eve", "")]
        );
    }

    public static StoredSchemaDataset SchemaDataSet()
    {
        return new StoredSchemaDataset(
            new Schema.Schema(
                new String("shop"),
                [Users(), Orders()],
                [
                    new ForeignKey.ForeignKey(
                        Orders(),
                        [UserIdColumn()],
                        Users(),
                        [IdColumn()]
                    ),
                ]
            ),
            new Collections.Generic.Dictionary<
                KeyValuePair<ITable, IStoredTableDataSet>,
                ITable,
                IStoredTableDataSet
            >(
                [
                    new KeyValuePair<ITable, IStoredTableDataSet>(
                        Users(),
                        TableDataSet()
                    ),
                    new KeyValuePair<ITable, IStoredTableDataSet>(
                        Orders(),
                        new FakeStoredTableDataset(Orders(), [])
                    ),
                ],
                x => x.Key,
                x => x.Value,
                x => new TableHash(x)
            )
        );
    }

    private static Row Row(string id, string name, string note)
    {
        return new Row(
            new Collections.Generic.Dictionary<
                KeyValuePair<IColumn, ICell>,
                IColumn,
                ICell
            >(
                [
                    new KeyValuePair<IColumn, ICell>(
                        IdColumn(),
                        new Cell(new String(id))
                    ),
                    new KeyValuePair<IColumn, ICell>(
                        NameColumn(),
                        new Cell(new String(name))
                    ),
                    new KeyValuePair<IColumn, ICell>(
                        NoteColumn(),
                        new Cell(new String(note))
                    ),
                ],
                x => x.Key,
                x => x.Value,
                x => new ColumnHash(x)
            )
        );
    }

    private static ITable Users()
    {
        return new Table.Table(
            new String("users"),
            [IdColumn(), NameColumn(), NoteColumn()],
            [new Index.Index(new True(), [IdColumn()])]
        );
    }

    private static ITable Orders()
    {
        return new Table.Table(
            new String("orders"),
            [
                new Column.Column(new String("number"), new LongColumnType()),
                UserIdColumn(),
            ],
            []
        );
    }

    private static IColumn IdColumn()
    {
        return new Column.Column(new String("id"), new IntColumnType());
    }

    private static IColumn NameColumn()
    {
        return new Column.Column(new String("name"), new StringColumnType());
    }

    private static IColumn NoteColumn()
    {
        return new Column.Column(new String("note"), new StringColumnType());
    }

    private static IColumn UserIdColumn()
    {
        return new Column.Column(new String("user_id"), new IntColumnType());
    }
}
