using BlogEngine.Client.DTOs;
using BlogEngine.Client.Enums;
using BlogEngine.Client.Interfaces;
using BlogEngine.Data;
using BlogEngine.Domain.Models;
using BlogEngine.Utilities;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BlogEngine.Services
{
    public class BlogDataServiceDbAccess(ApplicationDbContext context) : IBlogDataService
    {
        public async Task<bool> DeleteBlogPostAsync(string id)
        {
            try
            {
                var blogPost = await context.BlogPosts.SingleOrDefaultAsync(x => x.Id == id);
                if (blogPost != null)
                {
                    context.BlogPosts.Remove(blogPost);
                    await context.SaveChangesAsync();
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteCategoryAsync(string id)
        {
            try
            {
                var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
                if (category != null)
                {
                    context.Categories.Remove(category);
                    await context.SaveChangesAsync();
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteTagAsync(string id)
        {
            try
            {
                var tag = await context.Tags.FirstOrDefaultAsync(x => x.Id == id);
                if (tag != null)
                {
                    context.Tags.Remove(tag);
                    await context.SaveChangesAsync();
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Client.DTOs.BlogPost?> GetBlogPostAsync(string id)
        {
            var result = await context.BlogPosts
                .Include(bp => bp.Category)
                .Include(bp => bp.Tags)
                .FirstOrDefaultAsync(x => x.Id == id);
            return result?.ToDto() ?? null;
        }

        public async Task<int> GetBlogPostCountAsync(string? filterCategoryId = null, string? filterTagId = null)
        {
            IQueryable<Domain.Models.BlogPost> query = context.BlogPosts;

            if (filterCategoryId != null && filterCategoryId != string.Empty)
            {
                query = query.Where(bp => bp.Category != null && bp.Category.Id == filterCategoryId);
            }
            if (filterTagId != null && filterTagId != string.Empty)
            {
                query = query.Where(bp => bp.Tags.Any(t => t.Id == filterTagId));
            }

            return await query.CountAsync();
        }

        public async Task<List<BlogPostListItem>?> GetBlogPostListItemsAsync(int numberOfPosts, int startIndex, BlogPostSortFieldOption sortField, SortDirection sortDirection)
        {
            List<BlogPostListItem>? result;
            IQueryable<Domain.Models.BlogPost> query =
                context.BlogPosts
                .Include(bp => bp.Category)
                .Include(bp => bp.Tags);

            switch (sortField)
            {
                case BlogPostSortFieldOption.Title:
                    query = sortDirection == SortDirection.Ascending
                    ? query.OrderBy(bp => bp.Title)
                    : query.OrderByDescending(bp => bp.Title);
                    break;
                case BlogPostSortFieldOption.PublishDate:
                    query = sortDirection == SortDirection.Ascending
                     ? query.OrderBy(bp => bp.PublishDate)
                     : query.OrderByDescending(bp => bp.PublishDate);
                    break;
                case BlogPostSortFieldOption.Category:
                    query = sortDirection == SortDirection.Ascending
                    ? query.OrderBy(bp => bp.Category)
                    : query.OrderByDescending(bp => bp.Category);
                    break;
                case BlogPostSortFieldOption.CreatedDate:
                default:
                    query = sortDirection == SortDirection.Ascending
                    ? query.OrderBy(bp => bp.CreatedDate)
                    : query.OrderByDescending(bp => bp.CreatedDate);
                    break;
            }
            result = await query
                .Skip(startIndex)
                .Take(numberOfPosts)
                .Select(bp => bp.ToListItem())
                .ToListAsync();
            return result;
            
        }

        public async Task<List<Client.DTOs.BlogPost>?> GetBlogPostsAsync(int numberOfPosts, int startIndex, BlogPostSortFieldOption sortField = BlogPostSortFieldOption.PublishDate, SortDirection sortDirection = SortDirection.Descending, string? filterCategoryId = null, string? filterTagId = null)
        {
            IQueryable<Domain.Models.BlogPost> query = 
                context.BlogPosts
                .Include(bp => bp.Category)
                .Include(bp => bp.Tags);

            if (filterCategoryId != null && filterCategoryId != string.Empty) { query = query.Where(bp => bp.Category != null && bp.Category.Id == filterCategoryId); }
            if (filterTagId != null && filterTagId != string.Empty) { query = query.Where(bp => bp.Tags.Any(t => t.Id == filterTagId)); }

            switch (sortField)
            {
                case BlogPostSortFieldOption.Title:
                    query = sortDirection == SortDirection.Ascending
                    ? query.OrderBy(bp => bp.Title)
                    : query.OrderByDescending(bp => bp.Title);
                    break;
                case BlogPostSortFieldOption.PublishDate:
                    query = sortDirection == SortDirection.Ascending
                     ? query.OrderBy(bp => bp.PublishDate)
                     : query.OrderByDescending(bp => bp.PublishDate);
                    break;
                case BlogPostSortFieldOption.Category:
                    query = sortDirection == SortDirection.Ascending
                    ? query.OrderBy(bp => bp.Category)
                    : query.OrderByDescending(bp => bp.Category);
                    break;
                case BlogPostSortFieldOption.CreatedDate:
                default:
                    query = sortDirection == SortDirection.Ascending
                    ? query.OrderBy(bp => bp.CreatedDate)
                    : query.OrderByDescending(bp => bp.CreatedDate);
                    break;
            }

            var list = await query
                .Skip(startIndex)
                .Take(numberOfPosts)
                .Select(c => c.ToDto())
                .ToListAsync();
            return list;
        }

        public async Task<List<Client.DTOs.Category>?> GetCategoriesAsync()
        {
            return await context.Categories.Select(c => c.ToDto()).ToListAsync();            
        }

        public async Task<Client.DTOs.Category?> GetCategoryAsync(string id)
        {
            var result = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            return result?.ToDto() ?? null; 
        }

        public async Task<Client.DTOs.Tag?> GetTagAsync(string id)
        {
            var result = await context.Tags.FirstOrDefaultAsync(x => x.Id == id);
            return result?.ToDto() ?? null;
        }

        public async Task<List<Client.DTOs.Tag>?> GetTagsAsync()
        {
            return await context.Tags.Select(c => c.ToDto()).ToListAsync();            
        }

        public async Task<Client.DTOs.BlogPost?> UpsertBlogPostAsync(Client.DTOs.BlogPost item)
        {
            try
            {
                if (string.IsNullOrEmpty(item.Id))
                {
                    item.Id = Guid.NewGuid().ToString();
                    await context.BlogPosts.AddAsync(item.ToDomainModel());
                }
                else
                {
                    var existing = await context.BlogPosts
                        .Include(bp => bp.Category)
                        .Include(bp => bp.Tags)
                        .FirstOrDefaultAsync(x => x.Id == item.Id);

                    var categories = await context.Categories.ToListAsync();
                    var tags = await context.Tags.ToListAsync();

                    if (existing != null)
                    {
                        var domainItem = item.ToDomainModel();
                        // Update properties
                        existing.Title = domainItem.Title;
                        existing.Description = domainItem.Description;
                        existing.Content = domainItem.Content;
                        existing.PublishDate = domainItem.PublishDate;
                        existing.Category = categories.FirstOrDefault(c => c.Id == domainItem.Category?.Id);
                        existing.Tags = tags.Where(t => domainItem.Tags.Select(dt => dt.Id).Contains(t.Id)).ToList();

                    }
                    else
                    {
                        await context.BlogPosts.AddAsync(item.ToDomainModel());
                    }
                }
                await context.SaveChangesAsync();
                return item;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public async Task<Client.DTOs.Category?> UpsertCategoryAsync(Client.DTOs.Category item)
        {
            try
            {
                if (item.Id is null)
                {
                    var existing = await context.Categories.FirstOrDefaultAsync(c => c.Name == item.Name);
                    if(existing != null) { return item; }
                    item.Id = Guid.NewGuid().ToString();
                    context.Categories.Add(item.ToDomainModel());
                }
                else
                {
                    var existing = await context.Categories.FirstOrDefaultAsync(c => c.Id == item.Id);
                    if (existing != null)
                    {
                        existing.Name = item.Name;
                    }
                    else
                    {
                        context.Categories.Add(item.ToDomainModel());
                    }
                    
                }
                await context.SaveChangesAsync();
                return item;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Client.DTOs.Tag?> UpsertTagAsync(Client.DTOs.Tag item)
        {
            try
            {
                if (item.Id is null)
                {
                    item.Id = Guid.NewGuid().ToString();
                    await context.Tags.AddAsync(item.ToDomainModel());
                }
                else
                {
                    var existing = await context.Tags.FirstOrDefaultAsync(c => c.Id == item.Id);
                    if (existing != null)
                    {
                        existing.Name = item.Name;
                    }
                    else
                    {
                        context.Tags.Add(item.ToDomainModel());
                    }
                    await context.SaveChangesAsync();
                }
                return item;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
