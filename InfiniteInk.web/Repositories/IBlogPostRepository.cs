using InfiniteInk.web.Models.Domain;

namespace InfiniteInk.web.Repositories
{
	public interface IBlogPostRepository
	{
		Task<IEnumerable<BlogPost>> GetAllAsync();

		Task<BlogPost?> GetAsync(Guid id);

		Task<BlogPost?> GetByUrlHandleAsync(string urlHandle);

		Task<BlogPost> AddAsync(BlogPost blogPost);

		Task<BlogPost?> UpdateAsync(BlogPost blogPost);

		Task<BlogPost?> DeleteAsync(Guid id);
	}
}
