using AcademicAttendance.Shared.Controllers;
using AcademicAttendance.Shared.Extensions;
using AcademicAttendance.Shared.Services;
using WebAppApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase<AppDbContext>(builder.Configuration);
builder.Services.AddAppIdentity<AppDbContext>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers()
    .AddApplicationPart(typeof(AuthController).Assembly);
builder.Services.AddSwaggerConfiguration();
builder.Services.AddRouting(option => option.LowercaseUrls = true);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

await app.Services.SeedIdentityAsync();
await app.Services.SeedDataAsync();

app.UseExceptionHandler();
app.UseSwaggerConfiguration();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();