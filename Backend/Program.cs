using System.Net;
using System.Text;
using Backend.Data;
using Backend.Domain.User;
using Backend.Domain.User.Auth;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session;
using Backend.Exceptions.HttpError;
using Backend.SetupHelpers;
using DotNetEnv;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<GameLibraryDbContext>(options =>
    options.UseNpgsql(ConnectionBuilder.GetConnectionString()));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://gamelibrary.local")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // Required for cookie auth
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Game Library API";
        return Task.CompletedTask;
    });
});

// START Identity

builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddEntityFrameworkStores<GameLibraryDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Env.GetString("JWT_ISSUER"),
            ValidAudience = Env.GetString("JWT_AUDIENCE"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Env.GetString("JWT_SECRET")))
        };
    });

builder.Services.AddAuthorization();

// END Identity

// START Register services

builder.Services.ConfigureServices();

// END Register services

// START EfCore config

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .SelectMany(kvp => kvp.Value!.Errors.Select(e => $"{kvp.Key}: {e.ErrorMessage}"))
            .ToList();

        var apiError = new ApiError
        {
            Status = HttpStatusCode.BadRequest,
            Error = ApiErrorType.ValidationError,
            Message = "One or more validation errors occurred.",
            Details = errors
        };

        return new BadRequestObjectResult(apiError);
    };
});

// END EfCore

// START Logging

builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.All;
    
    logging.MediaTypeOptions.AddText("application/json");
    
    // Request logging
    logging.RequestHeaders.Add("Authorization");
    logging.RequestBodyLogLimit = 4096;
    
    // Response logging
    logging.ResponseHeaders.Add("Content-Type");
    logging.ResponseBodyLogLimit = 4096;
});

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration);
});

// END Logging

var app = builder.Build();

// START Logging

app.UseHttpLogging();

// END Logging

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().CacheOutput();

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Game Library API")
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.Http);
    });
}

// START Middleware

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseWhen(context => context.Request.Path.StartsWithSegments("/refresh"), appBuilder =>
{
    appBuilder.UseMiddleware<CheckRefreshTokenInvalidatedMiddleware>();
});

// END Middleware

app.MapIdentityApi<ApplicationUser>();

app.UseHttpsRedirection();
app.MapControllers();


app.UseAuthentication();
app.UseAuthorization();


app.UseCors("FrontendPolicy");



app.Run();