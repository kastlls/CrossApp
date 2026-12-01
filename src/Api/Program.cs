using Api.Contracts;
using Api.Endpoints;
using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer((schema, context, _) =>
    {
        if (context.JsonTypeInfo.Type == typeof(SaveBookRequest))
        {
            schema.Examples =
            [
                new System.Text.Json.Nodes.JsonObject
                {
                    ["isbn"] = "978-966-01-1234-5",
                    ["title"] = "Кобзар",
                    ["author"] = "Тарас Шевченко",
                    ["year"] = 2020,
                    ["copies"] = 5
                }
            ];
        }
        return Task.CompletedTask;
    });
});

builder.Services.AddProblemDetails();

builder.Services.AddSingleton<IBookStore>(_ =>
{
    var store = new CachingBookStore(new InMemoryBookStore());
    var seeder = new LendingService(store);
    SampleData.Initialize(seeder);
    return store;
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapBooks();

app.Run();
