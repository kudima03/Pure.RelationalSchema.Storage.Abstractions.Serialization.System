# Pure.RelationalSchema.Storage.Abstractions.Serialization.System

`System.Text.Json` converters for relational schema storage abstractions in the **Pure** ecosystem.

[![.NET build & test](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions.Serialization.System/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions.Serialization.System/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.RelationalSchema.Storage.Abstractions.Serialization.System)](https://www.nuget.org/packages/Pure.RelationalSchema.Storage.Abstractions.Serialization.System)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.RelationalSchema.Storage.Abstractions.Serialization.System` provides a set of `System.Text.Json` converters that enable round-trip serialization of the core storage domain types from `Pure.RelationalSchema.Storage` — cells, rows, table data sets, and schema data sets.

The entry point is `RelationalSchemaStorageConverters`, an enumerable facade that yields all four converters so they can be added to `JsonSerializerOptions` in a single loop.

## Converters

| Type | Converts | Description |
|---|---|---|
| `RelationalSchemaStorageConverters` | — | Enumerable facade; yields all four converters |
| `CellConverter` | `ICell` | Serializes/deserializes a cell value as a JSON object with a single `Value` string field |
| `RowConverter` | `IRow` | Serializes/deserializes a row as an array of column–cell pairs |
| `StoredTableDataSetConverter` | `IStoredTableDataSet` | Serializes/deserializes a table data set; deserializes into an `IStoredTableDataSet` / `IQueryable<IRow>` implementation |
| `StoredSchemaDataSetConverter` | `IStoredSchemaDataSet` | Serializes/deserializes a full schema data set containing multiple tables |

Each converter handles its interface and every type that implements it, so a value is written with the same JSON whether it is serialized as `IRow`, as `Row`, as `object` or inside a `List<Row>` (see [Runtime types](#runtime-types)).

## Dependencies

- [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives/tree/4.1.0) — `String`, used for the cell values read from JSON
- [`Pure.RelationalSchema.Storage`](https://github.com/kudima03/Pure.RelationalSchema.Storage/tree/0.1.0-preview.9.0.0) — concrete implementations (`Cell`, `Row`, `StoredSchemaDataset`) and their interfaces (`ICell`, `IRow`, `IStoredTableDataSet`, `IStoredSchemaDataSet`)
- [`Pure.RelationalSchema.Storage.HashCodes`](https://github.com/kudima03/Pure.RelationalSchema.Storage.HashCodes/tree/0.1.0-preview.3.0.0) — hash code implementations used as dictionary keys for columns and tables during deserialization
- [`Pure.Collections.Generic`](https://github.com/kudima03/Pure.Collections.Generic/tree/0.1.0-preview.4.0.0) — generic dictionary with custom equality comparer support used when reconstructing rows and schema data sets

The converters in this package do **not** handle the types nested inside a row or schema data set: `ISchema`, `ITable`, `IColumn` and `IColumnType` (names and flags are `IString` and `IBool`). Those come from two further packages that you install and register yourself (see [Installation](#installation) and [Usage](#usage)):

- [`Pure.Primitives.Abstractions.Serialization.System`](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System/tree/0.1.0-preview.1.0.0) — `PrimitiveConverters` for `IString`, `IBool` and the other primitives
- [`Pure.RelationalSchema.Abstractions.Serialization.System`](https://github.com/kudima03/Pure.RelationalSchema.Abstractions.Serialization.System/tree/0.1.0-preview.2.0.0) — `RelationalSchemaConverters` for `ISchema`, `ITable`, `IColumn`, `IColumnType`, `IForeignKey` and `IIndex`

## Target Frameworks

- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```shell
dotnet add package Pure.RelationalSchema.Storage.Abstractions.Serialization.System
dotnet add package Pure.Primitives.Abstractions.Serialization.System --version 0.1.0-preview.1.0.0
dotnet add package Pure.RelationalSchema.Abstractions.Serialization.System --version 0.1.0-preview.2.0.0
```

Without those two packages the documented round trip does not work: every `IString` is written as an array of `{"CharValue":"x"}` objects, column types are written as nested objects, and reading the JSON back throws `NotSupportedException` at `$.Schema`.

## Usage

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.RelationalSchema.Abstractions.Serialization.System;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.Abstractions.Serialization.System;

JsonSerializerOptions options = new();

// Register all three converter sets: primitives (IString, IBool), schema
// (ISchema, ITable, IColumn, ...) and storage (ICell, IRow, ...).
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

// storedSchema is any IStoredSchemaDataSet

// Serialize
string json = JsonSerializer.Serialize(storedSchema, options);

// Deserialize
IStoredSchemaDataSet restored =
    JsonSerializer.Deserialize<IStoredSchemaDataSet>(json, options)!;
```

## Runtime types

ASP.NET Core writes an endpoint's result as its runtime type (`StoredSchemaDataset`, `Row`), not as the declared interface. The converters handle every implementation of their interface, so an endpoint can return the data directly. Register the three converter sets in the ASP.NET JSON options, `ConfigureHttpJsonOptions` for minimal APIs or `AddJsonOptions` for MVC:

```csharp
builder.Services.ConfigureHttpJsonOptions(x =>
{
    foreach (JsonConverter converter in new PrimitiveConverters())
    {
        x.SerializerOptions.Converters.Add(converter);
    }

    foreach (JsonConverter converter in new RelationalSchemaConverters())
    {
        x.SerializerOptions.Converters.Add(converter);
    }

    foreach (JsonConverter converter in new RelationalSchemaStorageConverters())
    {
        x.SerializerOptions.Converters.Add(converter);
    }
});

app.MapGet("/data", IStoredSchemaDataSet () => dataSet);
```

Reading works as the interface and as the type the converter creates: `ICell` or `Cell`, `IRow` or `Row`, `IStoredSchemaDataSet` or `StoredSchemaDataset`, and `IStoredTableDataSet`. Reading as any other implementation throws `NotSupportedException`.

The values read from JSON follow the family's rules: `Equals`, `GetHashCode` and `ToString` throw `NotSupportedException`. Compare them by their hashes from `Pure.RelationalSchema.Storage.HashCodes`.
