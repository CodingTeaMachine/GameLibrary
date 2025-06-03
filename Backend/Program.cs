using System.Net;
using System.Text.Json.Serialization;
using Backend.Data;
using Backend.Domain.User;
using Backend.Exceptions.HttpError;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<GameLibraryDbContext>(
    options => options.UseNpgsql(ConnectionBuilder.GetConnectionString()));

builder.Services.AddControllers();


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Game Library API";
        return Task.CompletedTask;
    });
});

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<GameLibraryDbContext>()
    .AddDefaultTokenProviders();


// Register services
builder.Services.AddScoped<IAuthService, AuthService>();

// EfCore config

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

var app = builder.Build();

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

//Middleware

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapIdentityApi<IdentityUser>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();