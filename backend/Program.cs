using Microsoft.EntityFrameworkCore;
using HRPayPro.Api.Data;
using HRPayPro.Api.Services.Interfaces;
using HRPayPro.Api.Services.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using HRPayPro.Api.Models;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();


// Database Configuration

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);


// CORS Configuration

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// Dependency Injection

builder.Services.AddScoped<
    IEmployeeService, EmployeeService>();

builder.Services.AddScoped<
    IPayrollService, PayrollService>();

builder.Services.AddScoped<
    IDashboardService, DashboardService>();

builder.Services.AddScoped<
    IPasswordHasher<AppUser>,
    PasswordHasher<AppUser>>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();


// JWT Configuration

var signingKey =
    builder.Configuration["DemoAuth:SigningKey"];

if (string.IsNullOrWhiteSpace(signingKey) ||
    Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    throw new InvalidOperationException(
        "JWT signing key is missing or invalid."
    );
}

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var subject = context.Principal?
                    .FindFirst("sub")?.Value;

                if (!int.TryParse(subject, out int id)
                    || id <= 0)
                {
                    context.Fail(
                        "Invalid user identity."
                    );
                }

                return Task.CompletedTask;
            }
        };

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = "HRPayPro.Api",

                ValidAudience = "HRPayPro.Frontend",

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(signingKey)
                    ),

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });


// Authorization

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
});


// Rate Limiting

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    // Login: 5 attempts per minute per IP

    options.AddPolicy("demo-login", context =>
        RateLimitPartition.GetFixedWindowLimiter(

            partitionKey:
                context.Connection.RemoteIpAddress?
                    .ToString() ?? "unknown",

            factory: _ =>
                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,

                    Window = TimeSpan.FromMinutes(1),

                    QueueLimit = 0,

                    AutoReplenishment = true
                }
        )
    );


    // Registration: 3 attempts per minute per IP

    options.AddPolicy("demo-register", context =>
        RateLimitPartition.GetFixedWindowLimiter(

            partitionKey:
                context.Connection.RemoteIpAddress?
                    .ToString() ?? "unknown",

            factory: _ =>
                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 3,

                    Window = TimeSpan.FromMinutes(1),

                    QueueLimit = 0,

                    AutoReplenishment = true
                }
        )
    );


    options.OnRejected = async (context, token) =>
    {
        await context.HttpContext.Response
            .WriteAsJsonAsync(
                new
                {
                    message =
                        "Too many requests. Please try again shortly."
                },
                cancellationToken: token
            );
    };
});


// Build Application

var app = builder.Build();


// Development Configuration

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "HRPay Pro API v1"
        );
    });
}


// Middleware Pipeline

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AngularPolicy");


// Handle Portfolio Usage Limits

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (EmployeeLimitException ex)
    {
        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.StatusCode =
            StatusCodes.Status409Conflict;

        await context.Response.WriteAsJsonAsync(
            new
            {
                message = ex.Message
            }
        );
    }
    catch (SqlException ex)
        when (ex.Number == 51001)
    {
        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.StatusCode =
            StatusCodes.Status503ServiceUnavailable;

        await context.Response.WriteAsJsonAsync(
            new
            {
                message =
                    "Server is busy. Please try again shortly."
            }
        );
    }
});


app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();