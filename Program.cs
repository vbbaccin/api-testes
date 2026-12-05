using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using TodoApi.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer((operation, _, _) =>
    {
        if (operation.Parameters is null)
        {
            return Task.CompletedTask;
        }

        foreach (var parameter in operation.Parameters)
        {
            if (parameter is null ||
                parameter.In != ParameterLocation.Path ||
                parameter.Schema is not OpenApiSchema schema ||
                schema.Type is not { } schemaType ||
                !schemaType.HasFlag(JsonSchemaType.Integer))
            {
                continue;
            }

            schema.Type = JsonSchemaType.Integer;
            schema.Pattern = null;
        }

        return Task.CompletedTask;
    });
});
builder.Services.AddControllers();
builder.Services.AddDbContext<TodoContext>(opt =>
    opt.UseInMemoryDatabase("TodoList"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Minha API de testes v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
