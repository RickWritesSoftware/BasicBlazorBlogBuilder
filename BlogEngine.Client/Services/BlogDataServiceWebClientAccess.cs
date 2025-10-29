using BlogEngine.Client.DTOs;
using BlogEngine.Client.Enums;
using BlogEngine.Client.Interfaces;
using MudBlazor;
using System.Net.Http.Json;
using System.Text.Json;

namespace BlogEngine.Client.Services
{
    public class BlogDataServiceWebClientAccess(IHttpClientFactory clientFactory) : IBlogDataService
    {
        public async Task<bool> DeleteBlogPostAsync(string id)
        {
            var api = clientFactory.CreateClient("Api");
            var result = await api.DeleteAsync($"/api/BlogPosts/{id}");
            return await result.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<bool> DeleteCategoryAsync(string id)
        {
            var api = clientFactory.CreateClient("Api");
            var result = await api.DeleteAsync($"/api/Categories/{id}");
            return await result.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<bool> DeleteTagAsync(string id)
        {
            var api = clientFactory.CreateClient("Api");
            var result = await api.DeleteAsync($"/api/Tags/{id}");
            return await result.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<BlogPost?> GetBlogPostAsync(string id)
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<DTOs.BlogPost>($"api/BlogPosts/{id}");
        }

        public async Task<int> GetBlogPostCountAsync(string? filterCategoryId = null, string? filterTagId = null)
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<int>($"/api/BlogPostCount?filterCategoryId={filterCategoryId}&filterTagId={filterTagId}");
        }

        public async Task<List<BlogPostListItem>?> GetBlogPostListItemsAsync(int numberOfPosts, int startIndex, BlogPostSortFieldOption sortField, SortDirection sortDirection)
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<List<BlogPostListItem>>($"/api/BlogPostListItems?numberOfPosts={numberOfPosts}&startIndex={startIndex}&sortField={sortField}&sortDirection={sortDirection}");
        }

        public async Task<List<BlogPost>?> GetBlogPostsAsync(int numberOfPosts, int startIndex, BlogPostSortFieldOption sortField = BlogPostSortFieldOption.PublishDate, SortDirection sortDirection = SortDirection.Descending, string? filterCategoryId = null, string? filterTagId = null)
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<List<BlogPost>>($"/api/BlogPosts?numberOfPosts={numberOfPosts}&startIndex={startIndex}&sortField={sortField}&sortDirection={sortDirection}&filterCategoryId={filterCategoryId}&filterTagId={filterTagId}");
        }

        public async Task<List<Category>?> GetCategoriesAsync()
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<List<Category>>("/api/Categories");
        }

        public async Task<Category?> GetCategoryAsync(string id)
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<Category>($"/api/Categories/{id}");
        }

        public async Task<Tag?> GetTagAsync(string id)
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<Tag>($"/api/Tags/{id}");
        }

        public async Task<List<Tag>?> GetTagsAsync()
        {
            var httpclient = clientFactory.CreateClient("Api");
            return await httpclient.GetFromJsonAsync<List<Tag>>("/api/Tags");
        }

        public async Task<BlogPost?> UpsertBlogPostAsync(BlogPost item)
        {
            var httpclient = clientFactory.CreateClient("Api");
            var response =  await httpclient.PutAsJsonAsync<BlogPost>("/api/BlogPosts",item);
            return JsonSerializer.Deserialize<BlogPost>(response.Content?.ToString() ?? "");
        }

        public async Task<Category?> UpsertCategoryAsync(Category item)
        {
            var httpclient = clientFactory.CreateClient("Api");
            var response = await httpclient.PutAsJsonAsync<Category>("/api/Categories", item);
            return JsonSerializer.Deserialize<Category>(response.Content?.ToString() ?? "");
        }

        public async Task<Tag?> UpsertTagAsync(Tag item)
        {
            var httpclient = clientFactory.CreateClient("Api");
            var response = await httpclient.PutAsJsonAsync<Tag>("/api/Tags", item);
            return JsonSerializer.Deserialize<Tag>(response.Content?.ToString() ?? "");
        }
    }
}
