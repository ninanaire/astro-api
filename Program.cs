var builder = WebApplication.CreateBuilder(args);

// Add controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Disable HTTPS redirection locally
// app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

// Simple health endpoints
app.MapGet("/", () => "AstroApi is running");
app.MapGet("/healthz", () => "ok");

app.Run();

