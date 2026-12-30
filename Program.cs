using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TouchlineFpl.Data;
using TouchlineFpl.Repositories;
using TouchlineFpl.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC + Razor Views
builder.Services.AddControllersWithViews();

// 2. MySQL Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));

// 3. Stateless JWT Authentication (reads either Bearer header or 'token' cookie)
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret not found.");
var keyBytes = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };
        // Also allow reading JWT from the 'token' cookie for Razor MVC pages
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (string.IsNullOrEmpty(context.Token) &&
                    context.Request.Cookies.TryGetValue("token", out var cookieToken))
                {
                    context.Token = cookieToken;
                }
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                if (!context.Request.Path.StartsWithSegments("/api"))
                {
                    context.HandleResponse();
                    context.Response.Redirect("/login");
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// 4. Register Repositories & Services here (each team member adds their own line):
// Example:
// builder.Services.AddScoped<UserService>();
// builder.Services.AddScoped<PlayerService>();
// builder.Services.AddScoped<TeamService>();
// builder.Services.AddScoped<LeagueSettingsService>();
builder.Services.AddScoped<PlayerRepository>();
builder.Services.AddScoped<PlayerService>();
builder.Services.AddScoped<LeagueSettingsRepository>();
builder.Services.AddScoped<LeagueSettingsService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<FantasyTeamRepository>();
builder.Services.AddScoped<AdminUserService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TeamService>();
builder.Services.AddScoped<TeamService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
