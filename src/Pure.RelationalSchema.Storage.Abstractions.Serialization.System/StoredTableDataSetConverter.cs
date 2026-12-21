using System.Collections;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Storage.Abstractions.Serialization.System;

internal sealed record StoredTableDataSetFromJsonModel : IStoredTableDataSet
{
    public StoredTableDataSetFromJsonModel(StoredTableDataSetJsonModel model)
        : this(model.TableSchema, model.Rows.AsQueryable()) { }

    public StoredTableDataSetFromJsonModel(ITable tableSchema, IQueryable<IRow> rows)
    {
        TableSchema = tableSchema;
        Rows = rows;
    }

    public ITable TableSchema { get; }

    public IQueryable<IRow> Rows { get; }

    [JsonIgnore]
    public Type ElementType => Rows.ElementType;

    [JsonIgnore]
    public Expression Expression => Rows.Expression;

    [JsonIgnore]
    public IQueryProvider Provider => Rows.Provider;

    public bool Equals(StoredTableDataSetFromJsonModel? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }

    public async IAsyncEnumerator<IRow> GetAsyncEnumerator(
        CancellationToken cancellationToken = default
    )
    {
        foreach (IRow row in Rows)
        {
            yield return await Task.FromResult(row);
        }
    }

    public IEnumerator<IRow> GetEnumerator()
    {
        return Rows.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

internal sealed record StoredTableDataSetJsonModel
{
    public StoredTableDataSetJsonModel(IStoredTableDataSet dataset)
        : this(dataset.TableSchema, dataset) { }

    [JsonConstructor]
    public StoredTableDataSetJsonModel(ITable tableSchema, IEnumerable<IRow> rows)
    {
        TableSchema = tableSchema;
        Rows = rows;
    }

    public ITable TableSchema { get; }

    public IEnumerable<IRow> Rows { get; }
}

public sealed class StoredTableDataSetConverter : JsonConverter<IStoredTableDataSet>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(IStoredTableDataSet).IsAssignableFrom(typeToConvert);
    }

    public override IStoredTableDataSet Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (!typeToConvert.IsAssignableFrom(typeof(StoredTableDataSetFromJsonModel)))
        {
            throw new NotSupportedException(
                $"Cannot read {typeToConvert}, the converter creates "
                    + $"its own {nameof(IStoredTableDataSet)}."
            );
        }

        StoredTableDataSetJsonModel model =
            JsonSerializer.Deserialize<StoredTableDataSetJsonModel>(ref reader, options)!;

        return new StoredTableDataSetFromJsonModel(model);
    }

    public override void Write(
        Utf8JsonWriter writer,
        IStoredTableDataSet value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, new StoredTableDataSetJsonModel(value), options);
    }
}
