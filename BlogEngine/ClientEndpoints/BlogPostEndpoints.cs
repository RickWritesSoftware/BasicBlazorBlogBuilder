using BlogEngine.Client.DTOs;
using BlogEngine.Services;
using BlogEngine.Client.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using BlogEngine.Client.Enums;
using MudBlazor;

namespace BlogEngine.ClientEndpoints
{
    public static class BlogPostEndpoints
    {
        public static Task MapBlogPostApi(this WebApplication app)
        {            
            app.MapGet("/api/BlogPosts",
                async (IBlogDataService dataService, [FromQuery] int numberOfPosts, [FromQuery] int startIndex, [FromQuery] BlogPostSortFieldOption sortField, [FromQuery] SortDirection sortDirection, [FromQuery] string? filterCategoryId, [FromQuery] string? filterTagId) =>
                {
                    return Results.Ok(await dataService.GetBlogPostsAsync(numberOfPosts, startIndex, sortField, sortDirection, filterCategoryId, filterTagId));
                })
                .RequireRateLimiting("api"); 

         
            app.MapGet("/api/BlogPostCount",
                async (IBlogDataService dataService, [FromQuery] string? filterCategoryId, [FromQuery] string? filterTagId) =>
                {
                    return Results.Ok(await dataService.GetBlogPostCountAsync(filterCategoryId, filterTagId));
                }).RequireRateLimiting("api");

            
            app.MapGet("/api/BlogPosts/{*id}", async (IBlogDataService dataService, string Id) =>
            {
                return Results.Ok(await dataService.GetBlogPostAsync(Id));
            }).RequireRateLimiting("api");

                        
            app.MapPut("/api/BlogPosts", async (IBlogDataService dataService, [FromBody] Client.DTOs.BlogPost item) =>
            {
                var validationResults = new List<ValidationResult>();
                var context = new ValidationContext(item);
                if (!Validator.TryValidateObject(item, context, validationResults, true))
                {
                    return Results.ValidationProblem(validationResults.ToDictionary(
                        v => v.MemberNames.FirstOrDefault() ?? "",
                        v => new[] { v.ErrorMessage ?? "" }
                    ));
                }
                return Results.Ok(await dataService.UpsertBlogPostAsync(item));
            })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

            
            app.MapDelete("/api/BlogPosts/{*id}", async (IBlogDataService dataService, string id) =>
            {
                await dataService.DeleteBlogPostAsync(id);
                return Results.Ok(true);
            })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

                        
            app.MapGet("/api/BlogPostListItems",
                async (IBlogDataService dataService, [FromQuery] int numberOfPosts, [FromQuery] int startIndex, [FromQuery] BlogPostSortFieldOption sortField, [FromQuery] SortDirection sortDirection) =>
                {
                    return Results.Ok(await dataService.GetBlogPostListItemsAsync(numberOfPosts, startIndex, sortField, sortDirection));
                })
            .RequireAuthorization(policy => policy.RequireRole("Admin")).RequireRateLimiting("api");

            return Task.CompletedTask;
        }
    }
}
