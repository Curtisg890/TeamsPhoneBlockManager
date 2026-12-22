using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Only members of this Windows group may use the site. Refuse to start
// without it, so a missing setting can never leave the site open.
var adminGroup =
    builder.Configuration["Authorization:AdminGroup"];

if (string.IsNullOrWhiteSpace(adminGroup))
{
    throw new InvalidOperationException(
        "Authorization:AdminGroup is not configured. " +
        "Set it to a Windows group, for example DOMAIN\\GroupName.");
}

// Under IIS this uses IIS Windows Authentication.
builder.Services
    .AddAuthentication(NegotiateDefaults.AuthenticationScheme)
    .AddNegotiate();

// The fallback policy covers every request, including static files.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireRole(adminGroup)
            .Build();
});

// Add services to the container.
builder.Services.AddSingleton<
    TeamsBlockManager.Services.PowerShellService>();
builder.Services.AddSingleton<
    TeamsBlockManager.Services.BlocklistService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
