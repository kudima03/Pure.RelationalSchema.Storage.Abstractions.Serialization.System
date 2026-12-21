using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Serialization.System;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.Storage.HashCodes;
using Char = Pure.Primitives.Char.Char;

namespace Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests;

public sealed record StoredTableDataSetConverterTests
{
    private readonly JsonSerializerOptions _options;

    public StoredTableDataSetConverterTests()
    {
        _options = new JsonSerializerOptions();

        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            _options.Converters.Add(converter);
        }

        foreach (JsonConverter converter in new RelationalSchemaConverters())
        {
            _options.Converters.Add(converter);
        }

        foreach (JsonConverter converter in new RelationalSchemaStorageConverters())
        {
            _options.Converters.Add(converter);
        }

        _options.WriteIndented = true;
        _options.NewLine = "\n";
    }

    [Fact]
    public void Write()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString columnName2 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue1 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue2 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet dataset = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [
                    new Column.Column(columnName1, new StringColumnType()),
                    new Column.Column(columnName2, new StringColumnType()),
                ],
                []
            ),
            [
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(cellValue1)
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(cellValue2)
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
            ]
        );

        string serialized = JsonSerializer.Serialize(dataset, _options);

        Assert.Equal(
            $$"""
            {
              "TableSchema": {
                "Name": "{{tableName.TextValue}}",
                "Columns": [
                  {
                    "Name": "{{columnName1.TextValue}}",
                    "Type": "string"
                  },
                  {
                    "Name": "{{columnName2.TextValue}}",
                    "Type": "string"
                  }
                ],
                "Indexes": []
              },
              "Rows": [
                [
                  {
                    "Column": {
                      "Name": "{{columnName1.TextValue}}",
                      "Type": "string"
                    },
                    "Cell": {
                      "Value": "{{cellValue1.TextValue}}"
                    }
                  },
                  {
                    "Column": {
                      "Name": "{{columnName2.TextValue}}",
                      "Type": "string"
                    },
                    "Cell": {
                      "Value": "{{cellValue2.TextValue}}"
                    }
                  }
                ]
              ]
            }
            """,
            serialized
        );
    }

    [Fact]
    public void Read()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString columnName2 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue1 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue2 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet dataset = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [
                    new Column.Column(columnName1, new StringColumnType()),
                    new Column.Column(columnName2, new StringColumnType()),
                ],
                []
            ),
            [
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(cellValue1)
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(cellValue2)
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
            ]
        );

        string input = $$"""
               {
                 "TableSchema": {
                   "Name": "{{tableName.TextValue}}",
                   "Columns": [
                     {
                       "Name": "{{columnName1.TextValue}}",
                       "Type": "string"
                     },
                     {
                       "Name": "{{columnName2.TextValue}}",
                       "Type": "string"
                     }
                   ],
                   "Indexes": []
                 },
                 "Rows": [
                   [
                     {
                       "Column": {
                         "Name": "{{columnName1.TextValue}}",
                         "Type": "string"
                       },
                       "Cell": {
                         "Value": "{{cellValue1.TextValue}}"
                       }
                     },
                     {
                       "Column": {
                         "Name": "{{columnName2.TextValue}}",
                         "Type": "string"
                       },
                       "Cell": {
                         "Value": "{{cellValue2.TextValue}}"
                       }
                     }
                   ]
                 ]
               }
            """;

        Assert.True(
            new StoredTableDataSetHash(dataset).SequenceEqual(
                new StoredTableDataSetHash(
                    JsonSerializer.Deserialize<IStoredTableDataSet>(input, _options)!
                )
            )
        );
    }

    [Fact]
    public void RoundTrip()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString columnName2 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue1 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue2 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet dataset = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [
                    new Column.Column(columnName1, new StringColumnType()),
                    new Column.Column(columnName2, new StringColumnType()),
                ],
                []
            ),
            [
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(cellValue1)
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(cellValue2)
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
            ]
        );

        IStoredTableDataSet deserialized =
            JsonSerializer.Deserialize<IStoredTableDataSet>(
                JsonSerializer.Serialize(dataset, _options),
                _options
            )!;

        Assert.True(
            new StoredTableDataSetHash(dataset).SequenceEqual(
                new StoredTableDataSetHash(deserialized)
            )
        );
    }

    [Fact]
    public void WriteNoRows()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet dataset = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [new Column.Column(columnName1, new StringColumnType())],
                []
            ),
            []
        );

        string serialized = JsonSerializer.Serialize(dataset, _options);

        Assert.Equal(
            $$"""
            {
              "TableSchema": {
                "Name": "{{tableName.TextValue}}",
                "Columns": [
                  {
                    "Name": "{{columnName1.TextValue}}",
                    "Type": "string"
                  }
                ],
                "Indexes": []
              },
              "Rows": []
            }
            """,
            serialized
        );
    }

    [Fact]
    public void ReadNoRows()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet expected = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [new Column.Column(columnName1, new StringColumnType())],
                []
            ),
            []
        );

        string input = $$"""
            {
              "TableSchema": {
                "Name": "{{tableName.TextValue}}",
                "Columns": [
                  {
                    "Name": "{{columnName1.TextValue}}",
                    "Type": "string"
                  }
                ],
                "Indexes": []
              },
              "Rows": []
            }
            """;

        Assert.True(
            new StoredTableDataSetHash(expected).SequenceEqual(
                new StoredTableDataSetHash(
                    JsonSerializer.Deserialize<IStoredTableDataSet>(input, _options)!
                )
            )
        );
    }

    [Fact]
    public async Task AsyncEnumerationYieldsAllRows()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString columnName2 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue1 = new RandomString(new Char('a'), new Char('z'));

        IString cellValue2 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet dataset = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [
                    new Column.Column(columnName1, new StringColumnType()),
                    new Column.Column(columnName2, new StringColumnType()),
                ],
                []
            ),
            [
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(cellValue1)
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(cellValue2)
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
            ]
        );

        IStoredTableDataSet deserialized =
            JsonSerializer.Deserialize<IStoredTableDataSet>(
                JsonSerializer.Serialize(dataset, _options),
                _options
            )!;

        List<IRow> rows = [];

        await foreach (IRow row in deserialized)
        {
            rows.Add(row);
        }

        _ = Assert.Single(rows);

        Assert.True(new RowHash(dataset.Single()).SequenceEqual(new RowHash(rows[0])));
    }

    [Fact]
    public void RoundTripMultipleRows()
    {
        IString columnName1 = new RandomString(new Char('a'), new Char('z'));

        IString columnName2 = new RandomString(new Char('a'), new Char('z'));

        IString tableName = new RandomString(new Char('a'), new Char('z'));

        IStoredTableDataSet dataset = new FakeStoredTableDataset(
            new Table.Table(
                tableName,
                [
                    new Column.Column(columnName1, new StringColumnType()),
                    new Column.Column(columnName2, new StringColumnType()),
                ],
                []
            ),
            [
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(new RandomString(new Char('a'), new Char('z')))
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(new RandomString(new Char('a'), new Char('z')))
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(new RandomString(new Char('a'), new Char('z')))
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(new RandomString(new Char('a'), new Char('z')))
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
                new Row(
                    new Collections.Generic.Dictionary<
                        KeyValuePair<IColumn, ICell>,
                        IColumn,
                        ICell
                    >(
                        [
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName1, new StringColumnType()),
                                new Cell(new RandomString(new Char('a'), new Char('z')))
                            ),
                            new KeyValuePair<IColumn, ICell>(
                                new Column.Column(columnName2, new StringColumnType()),
                                new Cell(new RandomString(new Char('a'), new Char('z')))
                            ),
                        ],
                        x => x.Key,
                        x => x.Value,
                        x => new ColumnHash(x)
                    )
                ),
            ]
        );

        IStoredTableDataSet deserialized =
            JsonSerializer.Deserialize<IStoredTableDataSet>(
                JsonSerializer.Serialize(dataset, _options),
                _options
            )!;

        Assert.True(
            new StoredTableDataSetHash(dataset).SequenceEqual(
                new StoredTableDataSetHash(deserialized)
            )
        );
    }

    [Fact]
    public void ConvertsInterface()
    {
        Assert.True(
            new StoredTableDataSetConverter().CanConvert(typeof(IStoredTableDataSet))
        );
    }

    [Fact]
    public void ConvertsImplementation()
    {
        Assert.True(
            new StoredTableDataSetConverter().CanConvert(typeof(FakeStoredTableDataset))
        );
    }

    [Fact]
    public void DoesNotConvertRows()
    {
        Assert.False(
            new StoredTableDataSetConverter().CanConvert(typeof(IQueryable<IRow>))
        );
    }

    [Fact]
    public void WriteReadImplementationAsRuntimeType()
    {
        JsonSerializerOptions options = SampleData.Options(new JsonSerializerOptions());

        IStoredTableDataSet deserialized =
            JsonSerializer.Deserialize<IStoredTableDataSet>(
                JsonSerializer.Serialize(SampleData.TableDataSet(), options),
                options
            )!;

        Assert.Equal(
            JsonSerializer.Serialize(deserialized, options),
            JsonSerializer.Serialize(deserialized, deserialized.GetType(), options)
        );
    }

    [Fact]
    public void ThrowsOnReadAsOtherImplementation()
    {
        NotSupportedException exception = Assert.Throws<NotSupportedException>(() =>
            JsonSerializer.Deserialize<FakeStoredTableDataset>("{}", _options)
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeStoredTableDataset)}, the converter creates "
                + $"its own {nameof(IStoredTableDataSet)}.",
            exception.Message
        );
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        IStoredTableDataSet dataset = Deserialized();

        _ = Assert.Throws<NotSupportedException>(() => dataset.Equals(Deserialized()));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithItself()
    {
        IStoredTableDataSet dataset = Deserialized();

        _ = Assert.Throws<NotSupportedException>(() => dataset.Equals(dataset));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            Deserialized().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => Deserialized().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => Deserialized().ToString());
    }

    private IStoredTableDataSet Deserialized()
    {
        return JsonSerializer.Deserialize<IStoredTableDataSet>(
            JsonSerializer.Serialize<IStoredTableDataSet>(
                SampleData.TableDataSet(),
                _options
            ),
            _options
        )!;
    }
}
