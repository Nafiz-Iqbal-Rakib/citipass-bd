
using citipassBD.BLL;
using citipassBD.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Register Business Logic Layer
builder.Services.AddBusinessLogic(
    builder.Configuration.GetConnectionString("DefaultConnection")!
);

var app = builder.Build();

// Global Exception Handling Middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Configure HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "citipassBD API v1"
        );
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map Controller Endpoints
app.MapControllers();

app.Run();
