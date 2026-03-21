using System.Net;
using System.Text;
using API;
using ApiCommon;
using API.Data;
using API.Data.Converters.Configuration;
using API.Domain.User.ApplicationUser;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.Auth;
using API.Domain.User.Auth.Middleware;
using API.Exceptions.HttpError;
using Common;
using DbCommon;
using DotNetEnv;
using IGDB;
using IGDB.Database;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Filters;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.Configure<ImageStorageConfiguration>(builder.Configuration.GetSection("ImageStorage"));

builder.Services.AddDbContext<GameLibraryDbContext>(options =>
    options.UseNpgsql(ConnectionBuilder.GetConnectionString()));

builder.Services.AddDbContext<IgdbDbContext>(options =>
    options.UseNpgsql(ConnectionBuilder.GetConnectionString()));

builder.Services.AddControllers()
    .AddJsonOptions(options => { options.JsonSerializerOptions.PropertyNamingPolicy = null; });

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

        document.Components ??= new();
        document.Components.SecuritySchemes ??= new Dictionary<string,IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes.Add("AccessToken", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = "accessToken",
            In = ParameterLocation.Cookie,
        });
        
        return Task.CompletedTask;
    });
});

// START Identity

builder.Services.AddHttpClient();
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

builder.Services.RegisterAllServices(
    typeof(ProjectApiAssemblyMarker).Assembly,
    typeof(ProjectApiCommonAssemblyMarker).Assembly,
    typeof(ProjectCommonAssemblyMarker).Assembly,
    typeof(ProjectDbCommonAssemblyMarker).Assembly,
    typeof(ProjectIgdbAssemblyMarker).Assembly
);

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
    logging.ResponseHeaders.Add("Content-LibraryType");
    logging.ResponseBodyLogLimit = 4096;
});

var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Filter.ByExcluding(
        Matching.WithProperty<string>("RequestPath", v => v.Contains("/image/cover"))    
    )
    .CreateLogger();
Log.Logger = logger;

builder.Host.UseSerilog();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});


var app = builder.Build();

// START Logging

app.UseHttpLogging();

// END Logging

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseDeveloperExceptionPage();

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Game Library API")
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.Http);
    });
}

// START Middleware

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseWhen(context => context.Request.Path.StartsWithSegments("/refresh"),
    appBuilder => { appBuilder.UseMiddleware<CheckRefreshTokenInvalidatedMiddleware>(); });

// END Middleware

app.MapIdentityApi<ApplicationUser>();

app.UseHttpsRedirection();

app
    .MapGroup("/api")
    .RegisterAllEndpoints();

app.UseAuthentication();
app.UseAuthorization();


app.UseCors("FrontendPolicy");


await app.RunAsync();