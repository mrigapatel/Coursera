using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<UserService>();

var app = builder.Build();

// Middleware Order (IMPORTANT)

// 1. Error Handling FIRST
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication NEXT
app.UseMiddleware<AuthMiddleware>();

// 3. Logging LAST
app.UseMiddleware<LoggingMiddleware>();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();