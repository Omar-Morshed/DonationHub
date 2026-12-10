using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Asp.Versioning;
using DonationHub.API.Handlers;
using DonationHub.API.Services;
using DonationHub.Application;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Options;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenApiUi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true; // لو حد نادى من غير رقم إصدار يفترض 1.0
    options.ReportApiVersions = true; // يبعت Headers في الـ Response تقول إيه الإصدارات المدعومة
    options.ApiVersionReader = new UrlSegmentApiVersionReader(); // يقرأ الإصدار من الرابط /api/v1/...
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV"; // يفرمت الاسم في Scalar لـ v1, v2
    options.SubstituteApiVersionInUrl = true; // يبدّل {version:apiVersion} برقم الإصدار الحقيقي في Scalar بدل ما يسيبه قوسين
})
.AddOpenApi(); // يربط الإصدارات بـ OpenAPI في .NET 10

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

var rateLimitOptions = builder.Configuration
    .GetSection(RateLimitOptions.SectionName)
    .Get<RateLimitOptions>() ?? new RateLimitOptions();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // شكل الرد الموحد لما اليوزر يتخطى الحد
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = "60";

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Too Many Requests",
            Detail = "Rate limit exceeded. Please try again later.",
            Extensions = { ["code"] = "Common.RateLimited" }
        };

        await context.HttpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
    };

    // 1. Global (Per IP)
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.GlobalPermitLimit,
                Window = TimeSpan.FromMinutes(1)
            }));

    // 2. Auth (Per IP)
    options.AddPolicy("auth", ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.AuthPermitLimit,
                Window = TimeSpan.FromMinutes(1)
            }));

    // 3. Donations (Per Authenticated UserId)
    options.AddPolicy("donations", ctx =>
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? ctx.Connection.RemoteIpAddress?.ToString()
                     ?? "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: userId,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.DonationsPermitLimit,
                Window = TimeSpan.FromMinutes(1)
            });
    });
});

var corsOptions = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>() ?? new CorsOptions();

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsOptions.PolicyName, policy =>
    {
        policy.WithOrigins(corsOptions.AllowedOrigins)
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .WithHeaders("Authorization", "Content-Type", "Accept-Language");
    });
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "en", "ar" };
    options.SetDefaultCulture("en")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);
});

var app = builder.Build();

app.UseStatusCodePages();

/* // Configure the HTTP request pipeline.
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
} */
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();

    app.MapScalarApiReference(options =>
    {
        foreach (var description in app.DescribeApiVersions())
        {
            options.AddDocument(description.GroupName, description.GroupName.ToUpperInvariant());
        }
    });

    app.MapGet("/", () => Results.Redirect("/scalar"));
}

//* Seed the Roles when starting the application
await IdentitySeeder.SeedAsync(app.Services);


// 1. أول بوابة: يمسك أي Exception يحصل في أي Middleware تحته ويحوّله لـ ProblemDetails
app.UseExceptionHandler();

// 2. يحوّل أي طلب HTTP لـ HTTPS بدري قبل معالجة أي بيانات
app.UseHttpsRedirection();

// 3. لازم قبل Authentication لأن طلبات Preflight (OPTIONS) من المتصفح مبتكونش شايلة توكن JWT
app.UseCors(CorsOptions.PolicyName);

// 4. يقرأ هيدر Accept-Language بدري عشان أي رسالة خطأ أو Validation تطلع باللغة الصح
app.UseRequestLocalization();

// 5. يفك تشفير الـ JWT ويملى HttpContext.User ببيانات اليوزر (UserId & Roles)
app.UseAuthentication();

// 6. لازم بعد Authentication عشان سياسة "donations" تلاقي الـ UserId جاهز في HttpContext.User
app.UseRateLimiter();

// 7. يفحص الـ [Authorize] والـ Roles والـ Policies بناءً على اليوزر اللي اتعرّف في خطوة 5
app.UseAuthorization();

// 8. آخر خطوة: بعد ما الريكويست عدّى من كل البوابات بأمان، يدخل ينفذ الأكشن في الكنترولر
app.MapControllers();

app.Run();
