using BlogEngine.Services;
using BlogEngine.Client.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BlogEngine.ClientEndpoints
{
    public static class CategoryEndpoints
    {
        public static Task MapCategoryApi(this WebApplication app)
        {
            // Public read endpoints
            app.MapGet("/api/Categories",
                async (IBlogDataService dataService) =>
                {
                    return Results.Ok(await dataService.GetCategoriesAsync());
                }).RequireRateLimiting("api");

            app.MapGet("/api/Categories/{*id}", async (IBlogDataService dataService, string id) =>
            {
                return Results.Ok(await dataService.GetCategoryAsync(id));
            }).RequireRateLimiting("api");

            // Admin-only write endpoints
            app.MapPut("/api/Categories", async (IBlogDataService dataService, [FromBody] Client.DTOs.Category category) =>
            {
                var validationResults = new List<ValidationResult>();
                var context = new ValidationContext(category);
                if (!Validator.TryValidateObject(category, context, validationResults, true))
                {
                    return Results.ValidationProblem(validationResults.ToDictionary(
                        v => v.MemberNames.FirstOrDefault() ?? "",
                        v => new[] { v.ErrorMessage ?? "" }
                    ));
                }
                return Results.Ok(await dataService.UpsertCategoryAsync(category));
            })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

            app.MapDelete("/api/Categories/{*id}", async (IBlogDataService dataService, string id) =>
            {
                return Results.Ok(await dataService.DeleteCategoryAsync(id));
            })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

            return Task.CompletedTask;
        }
    }
}
