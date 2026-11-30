using HRPayPro.Api.Data;
using HRPayPro.Api.DTOs;
using HRPayPro.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace HRPayPro.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    private readonly AppDbContext _context;

    private readonly IPasswordHasher<AppUser> _passwordHasher;

    public AuthController(
        IConfiguration configuration,
        AppDbContext context,
        IPasswordHasher<AppUser> passwordHasher)
    {
        _configuration = configuration;

        _context = context;

        _passwordHasher = passwordHasher;
    }

    [AllowAnonymous]
    [EnableRateLimiting("demo-login")]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToUpperInvariant();

        var emailExists = await _context.Users
            .AnyAsync(u => u.NormalizedEmail == normalizedEmail);

        if (emailExists)
        {
            return Conflict("Email is already registered.");
        }

        var user = new AppUser
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            dto.Password
        );

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            var employees =
                DemoDataSeeder.GenerateEmployees(user.Id);

            _context.Employees.AddRange(employees);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            await transaction.RollbackAsync();

            return Conflict("Email is already registered.");
        }

        return StatusCode(201, new
        {
            message = "Account created successfully.",

            userId = user.Id,

            name = user.Name,

            email = user.Email
        });
    }


    [AllowAnonymous]
    [EnableRateLimiting("demo-login")]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToUpperInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.NormalizedEmail == normalizedEmail
            );

        if (user == null)
        {
            return Unauthorized("Invalid email or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Invalid email or password.");
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                dto.Password
            );

            await _context.SaveChangesAsync();
        }

        var signingKey = _configuration["DemoAuth:SigningKey"]!;

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(signingKey)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
        new Claim(
            JwtRegisteredClaimNames.Sub,
            user.Id.ToString()
        ),

        new Claim(
            JwtRegisteredClaimNames.Jti,
            Guid.NewGuid().ToString()
        )
    };

        var token = new JwtSecurityToken(
            issuer: "HRPayPro.Api",
            audience: "HRPayPro.Frontend",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return Ok(new
        {
            token = new JwtSecurityTokenHandler()
                .WriteToken(token),

            userId = user.Id,

            name = user.Name,

            email = user.Email
        });
    }

    [AllowAnonymous]
    [EnableRateLimiting("demo-login")]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
    ForgotPasswordDto dto,
    [FromServices] IWebHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        var normalizedEmail = dto.Email.Trim().ToUpperInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.NormalizedEmail == normalizedEmail
            );

        if (user == null)
        {
            return NotFound("Account not found.");
        }

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            dto.NewPassword
        );

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Password reset successfully."
        });
    }
}