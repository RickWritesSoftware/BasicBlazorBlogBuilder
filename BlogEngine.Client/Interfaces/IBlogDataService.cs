using BlogEngine.Client.DTOs;
using BlogEngine.Client.Enums;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogEngine.Client.Interfaces
{
    public interface IBlogDataService
    {
        Task<int> GetBlogPostCountAsync(string? filterCategoryId = null, string? filterTagId = null);
        Task<List<BlogPost>?> GetBlogPostsAsync(int numberOfPosts, int startIndex, BlogPostSortFieldOption sortField = BlogPostSortFieldOption.PublishDate, SortDirection sortDirection = SortDirection.Descending, string? filterCategoryId = null, string? filterTagId = null);
        Task<List<BlogPostListItem>?> GetBlogPostListItemsAsync(int numberOfPosts, int startIndex, BlogPostSortFieldOption sortField, SortDirection sortDirection);
        Task<List<Category>?> GetCategoriesAsync();
        Task<List<Tag>?> GetTagsAsync();
        Task<BlogPost?> GetBlogPostAsync(string id);
        Task<Category?> GetCategoryAsync(string id);
        Task<Tag?> GetTagAsync(string id);
        Task<BlogPost?> UpsertBlogPostAsync(BlogPost item);
        Task<Category?> UpsertCategoryAsync(Category item);
        Task<Tag?> UpsertTagAsync(Tag item);
        Task<bool> DeleteBlogPostAsync(string id);
        Task<bool> DeleteCategoryAsync(string id);
        Task<bool> DeleteTagAsync(string id);
    }
}
