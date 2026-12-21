using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.Abstractions.Serialization.System.Tests;

// ASP.NET writes the runtime type of an endpoint's result, not its declared type.
public sealed record EndpointTests
{
    private static async Task AssertReturns(
        string path,
        Func<JsonSerializerOptions, string> expected
    )
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        _ = builder.Logging.ClearProviders();
        _ = builder.WebHost.UseSetting(
            WebHostDefaults.ServerUrlsKey,
            "http://127.0.0.1:0"
        );
        _ = builder.Services.ConfigureHttpJsonOptions(x =>
            SampleData.Options(x.SerializerOptions)
        );

        await using WebApplication app = builder.Build();

        _ = app.MapGet("/cell", ICell () => SampleData.Cell());
        _ = app.MapGet("/row", IRow () => SampleData.Row());
        _ = app.MapGet("/table", IStoredTableDataSet () => SampleData.TableDataSet());
        _ = app.MapGet("/schema", IStoredSchemaDataSet () => SampleData.SchemaDataSet());
        _ = app.MapGet("/implementation", StoredSchemaDataset () =>
            SampleData.SchemaDataSet()
        );
        _ = app.MapGet("/object", object () => SampleData.SchemaDataSet());
        _ = app.MapGet("/ok", () => Results.Ok(SampleData.SchemaDataSet()));
        _ = app.MapGet("/typed-ok", () =>
            TypedResults.Ok<IStoredSchemaDataSet>(SampleData.SchemaDataSet())
        );
        _ = app.MapGet("/task", async Task<IStoredSchemaDataSet> () =>
        {
            await Task.Yield();
            return SampleData.SchemaDataSet();
        });

        await app.StartAsync();

        using HttpClient client = new() { BaseAddress = new Uri(app.Urls.First()) };

        Assert.Equal(
            expected(
                app.Services.GetRequiredService<
                    IOptions<JsonOptions>
                >().Value.SerializerOptions
            ),
            await client.GetStringAsync(path)
        );
    }

    [Fact]
    public async Task ReturnsCell()
    {
        await AssertReturns("/cell", x =>
            JsonSerializer.Serialize<ICell>(SampleData.Cell(), x)
        );
    }

    [Fact]
    public async Task ReturnsRow()
    {
        await AssertReturns("/row", x =>
            JsonSerializer.Serialize<IRow>(SampleData.Row(), x)
        );
    }

    [Fact]
    public async Task ReturnsTableDataSet()
    {
        await AssertReturns("/table", x =>
            JsonSerializer.Serialize<IStoredTableDataSet>(SampleData.TableDataSet(), x)
        );
    }

    [Theory]
    [InlineData("/schema")]
    [InlineData("/implementation")]
    [InlineData("/object")]
    [InlineData("/ok")]
    [InlineData("/typed-ok")]
    [InlineData("/task")]
    public async Task ReturnsSchemaDataSet(string path)
    {
        await AssertReturns(path, x =>
            JsonSerializer.Serialize<IStoredSchemaDataSet>(SampleData.SchemaDataSet(), x)
        );
    }
}
