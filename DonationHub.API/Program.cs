using System.Diagnostics;
using System.Text;
using DonationHub.API.Handlers;
using DonationHub.API.Services;
using DonationHub.Application;
using DonationHub.Application.Interfaces;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OpenApiUi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureService(builder.Configuration);

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration.GetValue<string>("JWT:Issuer"),

                    ValidateAudience = true,
                    ValidAudience = builder.Configuration.GetValue<string>("JWT:Audience"),

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                        builder.Configuration.GetValue<string>("JWT:SecretKey")!
                    ))
                };
            });

builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
    {
        var extensions = context.ProblemDetails.Extensions;
        extensions.TryAdd("traceId", Activity.Current?.Id ?? context.HttpContext.TraceIdentifier);

        extensions.TryAdd("code", context.ProblemDetails.Status switch
        {
            StatusCodes.Status400BadRequest => "Validation.Failed",
            StatusCodes.Status401Unauthorized => "Auth.Unauthorized",
            StatusCodes.Status403Forbidden => "Auth.Forbidden",
            StatusCodes.Status404NotFound => "Common.NotFound",
            _ => "Server.Error"
        });
    });

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//! لسه مش فاهم السطر ده اوي !
builder.Services.AddSingleton(TimeProvider.System);

//* To get the Current User using the ICurrentUser interface & CurrentUser class
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseOpenApiUi(config =>
    {
        config.OpenApiSpecPath = "/openapi/v1.json";
    });
    app.MapScalarApiReference();
    // app.MapGet("/", () => Results.Redirect("/openapi-ui"));
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

//* Seed the Roles when starting the application
await IdentitySeeder.SeedAsync(app.Services);

app.MapControllers();

app.UseAuthentication();

app.UseAuthorization();

app.UseHttpsRedirection();

app.Run();
