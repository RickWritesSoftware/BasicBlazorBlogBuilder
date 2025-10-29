using BlogEngine.Client.DTOs;
using BlogEngine.Domain.Models;


namespace BlogEngine.Utilities
{
    public static class BlogMappingExtensions
    {        
        public static Domain.Models.BlogPost ToDomainModel(this Client.DTOs.BlogPost dto)
        {
            var domainTags = dto.Tags?.Select(tag => tag.ToDomainModel()).ToList();

            return new Domain.Models.BlogPost
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Content = dto.Content,
                PublishDate = dto.PublishDate,
                Category = dto.Category?.ToDomainModel(),
                Tags = domainTags ?? new List<Domain.Models.Tag>()
            };
        }

        public static Domain.Models.Tag ToDomainModel(this Client.DTOs.Tag dto)
        {
            return new Domain.Models.Tag { Id = dto.Id, Name = dto.Name };
        }

        public static Domain.Models.Category ToDomainModel(this Client.DTOs.Category dto)
        {
            return new Domain.Models.Category { Id = dto.Id, Name = dto.Name };
        }

        public static Client.DTOs.BlogPost ToDto(this Domain.Models.BlogPost domainModel)
        {
            var domainTags = domainModel.Tags?.Select(tag => tag.ToDto()).ToList();

            return new Client.DTOs.BlogPost
            {
                Id = domainModel.Id,
                Title = domainModel.Title,
                Description = domainModel.Description,
                Content = domainModel.Content,
                CreatedDate = domainModel.CreatedDate,
                PublishDate = domainModel.PublishDate,
                Category = domainModel.Category?.ToDto(),
                Tags = domainTags ?? new List<Client.DTOs.Tag>()
            };
        }

        public static BlogPostListItem ToListItem(this Domain.Models.BlogPost domainModel)
        {
            var domainTags = domainModel.Tags?.Select(tag => tag.ToDto()).ToList();

            return new BlogPostListItem
            {
                Id = domainModel.Id,
                Title = domainModel.Title,
                Description = domainModel.Description,
                CreatedDate = domainModel.CreatedDate,
                PublishDate = domainModel.PublishDate,
                Category = domainModel.Category?.ToDto(),
                Tags = domainTags ?? new List<Client.DTOs.Tag>()
            };

        }

        public static Client.DTOs.Tag ToDto(this Domain.Models.Tag domainModel)
        {
            return new Client.DTOs.Tag { Id = domainModel.Id, Name = domainModel.Name };
        }

        public static Client.DTOs.Category ToDto(this Domain.Models.Category domainModel)
        {
            return new Client.DTOs.Category { Id = domainModel.Id, Name = domainModel.Name };
        }
    }
}
