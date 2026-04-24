var builder = WebApplication.CreateBuilder(args);

// ✅ Add controller support
builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

// ✅ Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
});

// ✅ Map controllers
app.MapControllers();

app.Run();