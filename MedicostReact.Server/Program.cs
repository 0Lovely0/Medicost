//using MedicostReact.Server.Data;
//using MedicostReact.Server.Helpers;
//using MedicostReact.Server.Middleware;
//using MedicostReact.Server.Repositories;
//using MedicostReact.Server.Services;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Http.Features;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using System.IdentityModel.Tokens.Jwt;
//using System.Text;

//JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
//JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

//var builder = WebApplication.CreateBuilder(args);

//// ✅ 1. Controllers
//builder.Services.AddControllers();

//// ✅ 2. CORS — appsettings se URLs lo
//var allowedOrigins = builder.Configuration
//    .GetSection("Cors:AllowedOrigins")
//    .Get<string[]>() ?? [];

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowReact", policy =>
//    {
//        policy
//            .WithOrigins(allowedOrigins)
//            .AllowAnyHeader()
//            .AllowAnyMethod()
//            .AllowCredentials();
//    });
//});

//// ✅ 3. File Upload Size Limit
//builder.Services.Configure<FormOptions>(options =>
//{
//    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
//});
//builder.WebHost.ConfigureKestrel(options =>
//{
//    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // 10 MB
//});

//// ✅ 4. DI — Singleton / Scoped
//builder.Services.AddSingleton<DbConnectionFactory>();
//builder.Services.AddScoped<JwtHelper>();
//builder.Services.AddScoped<FileUploadHelper>();
//builder.Services.AddScoped<PasswordHelper>();

//builder.Services.AddScoped<IAuthRepository, AuthRepository>();
//builder.Services.AddScoped<IAuthService, AuthService>();

//builder.Services.AddScoped<IRoleRepository, RoleRepository>();
//builder.Services.AddScoped<IRoleService, RoleService>();

//builder.Services.AddScoped<IClientRepository, ClientRepository>();
//builder.Services.AddScoped<IClientService, ClientService>();

//builder.Services.AddScoped<IHospitalRepository, HospitalRepository>();
//builder.Services.AddScoped<IHospitalService, HospitalService>();

//builder.Services.AddScoped<INotificationEventService, NotificationEventService>();

//// ✅ 5. JWT Authentication
//var jwtKey = builder.Configuration["Jwt:Key"]
//    ?? throw new InvalidOperationException("JWT Key is not configured.");

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    // ✅ Production mein true karo
//    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        ClockSkew = TimeSpan.FromMinutes(5),
//        ValidIssuer = builder.Configuration["Jwt:Issuer"],
//        ValidAudience = builder.Configuration["Jwt:Audience"],
//        IssuerSigningKey = new SymmetricSecurityKey(
//            Encoding.UTF8.GetBytes(jwtKey)
//        )
//    };
//});

//builder.Services.AddAuthorization();

//// ✅ 7. Health Check
//builder.Services.AddHealthChecks();

//// ────────────────────────────────────────────
//var app = builder.Build();
//// ────────────────────────────────────────────

//// ✅ 8. Global Exception Middleware — SABSE PEHLE
//app.UseMiddleware<GlobalExceptionMiddleware>();

//// ✅ 10. Correct Middleware Order
//app.UseHttpsRedirection();
//app.UseRouting();
//app.UseCors("AllowReact");
//app.UseAuthentication();
//app.UseAuthorization();

//// ✅ 11. Health Check Endpoint
//app.MapHealthChecks("/health");

//app.MapControllers();
//app.Run();



using MedicostReact.Server.Data;
using MedicostReact.Server.Helpers;
using MedicostReact.Server.Middleware;
using MedicostReact.Server.Repositories;
using MedicostReact.Server.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

var builder = WebApplication.CreateBuilder(args);

#region Controllers
builder.Services.AddControllers();
#endregion

#region Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Medicost API",
        Version = "v1"
    });

    // JWT Auth in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
#endregion

#region CORS
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
#endregion

#region File Upload Limits
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024;
});
#endregion

#region Dependency Injection
builder.Services.AddSingleton<DbConnectionFactory>();

builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<FileUploadHelper>();
builder.Services.AddScoped<PasswordHelper>();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();

builder.Services.AddScoped<IHospitalRepository, HospitalRepository>();
builder.Services.AddScoped<IHospitalService, HospitalService>();

builder.Services.AddScoped<INotificationEventService, NotificationEventService>();
#endregion

#region JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.FromMinutes(5),

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        )
    };
});

builder.Services.AddAuthorization();
#endregion

builder.Services.AddHealthChecks();

var app = builder.Build();

#region Global Exception Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();
#endregion

#region Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Medicost API V1");
        c.RoutePrefix = "swagger";
    });
}
#endregion

#region Pipeline Order
app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowReact");

app.UseAuthentication();

app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapControllers();

app.Run();
#endregion