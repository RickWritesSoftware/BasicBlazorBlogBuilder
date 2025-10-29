using BlogEngine.Services;
using BlogEngine.Client.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BlogEngine.ClientEndpoints
{
    public static class TagEndpoints
    {
        public static Task MapTagApi(this WebApplication app)
        {
            // Public read endpoints
            app.MapGet("/api/Tags", async (IBlogDataService dataService) =>
            {
                return Results.Ok(await dataService.GetTagsAsync());
            }).RequireRateLimiting("api");

            app.MapGet("/api/Tags/{*id}", async (IBlogDataService dataService, string id) =>
            {
                return Results.Ok(await dataService.GetTagAsync(id));
            }).RequireRateLimiting("api");

            // Admin-only write endpoints
            app.MapDelete("/api/Tags/{*id}", async (IBlogDataService dataService, string id) =>
            {
                return Results.Ok(await dataService.DeleteTagAsync(id));
            })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

            app.MapPut("/api/Tags", async (IBlogDataService dataService, [FromBodyAttribute] Client.DTOs.Tag tag) =>
            {
                var validationResults = new List<ValidationResult>();
                var context = new ValidationContext(tag);
                if (!Validator.TryValidateObject(tag, context, validationResults, true))
                {
                    return Results.ValidationProblem(validationResults.ToDictionary(
                        v => v.MemberNames.FirstOrDefault() ?? "",
                        v => new[] { v.ErrorMessage ?? "" }
                    ));
                }
                return Results.Ok(await dataService.UpsertTagAsync(tag));
            })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

            return Task.CompletedTask;
        }
    }
}
