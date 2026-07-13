var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// TODO wire up:
//   builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cfg.GetConnectionString("Sql")));
//   builder.Services.AddAuthentication().AddJwtBearer();   // Entra ID / OIDC
//   builder.Services.AddOpenTelemetry().WithTracing(...).WithMetrics(...);
//   builder.Services.AddHttpClient<MikroTikClient>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
