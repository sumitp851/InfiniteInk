using Azure;
using InfiniteInk.web.Data;
using InfiniteInk.web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InfiniteInk.web.Repositories
{
	public class BlogPostRepository : IBlogPostRepository
	{
		private readonly BloggieDbContext bloggieDbContext;

		public BlogPostRepository(BloggieDbContext bloggieDbContext)
        {
			this.bloggieDbContext = bloggieDbContext;
		}
        public async Task<BlogPost> AddAsync(BlogPost blogPost)
		{
			await bloggieDbContext.AddAsync(blogPost);
			await bloggieDbContext.SaveChangesAsync();
			return blogPost;
		}

		public async Task<BlogPost?> DeleteAsync(Guid id)
		{
			var existingBlog=await bloggieDbContext.BlogPosts.FindAsync(id);
			if (existingBlog != null)
			{
				bloggieDbContext.BlogPosts.Remove(existingBlog);
				bloggieDbContext.SaveChanges();
				return existingBlog;
			}
			return null;
		}

		public async Task<IEnumerable<BlogPost>> GetAllAsync()
		{
			return await bloggieDbContext.BlogPosts.Include(x=>x.Tags).ToListAsync();
		}

		public async Task<BlogPost?> GetAsync(Guid id)
		{
			return await bloggieDbContext.BlogPosts.Include(x=>x.Tags).FirstOrDefaultAsync(x => x.Id == id);
		}

        public async Task<BlogPost?> GetByUrlHandleAsync(string urlHandle)
        {
			return await bloggieDbContext.BlogPosts.Include(x=>x.Tags).FirstOrDefaultAsync(x=>x.UrlHandle == urlHandle);
        }

        public async Task<BlogPost?> UpdateAsync(BlogPost blogPost)
		{
			var existingBlogPost= await bloggieDbContext.BlogPosts.Include(x=>x.Tags).FirstOrDefaultAsync(x=>x.Id == blogPost.Id);
			if (existingBlogPost != null)
			{
				existingBlogPost.Id = blogPost.Id;
				existingBlogPost.Heading = blogPost.Heading;
				existingBlogPost.Content = blogPost.Content;
				existingBlogPost.Author = blogPost.Author;
				existingBlogPost.PublishedDate = blogPost.PublishedDate;
				existingBlogPost.FeaturedImageUrl = blogPost.FeaturedImageUrl;
				existingBlogPost.UrlHandle = blogPost.UrlHandle;
				existingBlogPost.PageTitle = blogPost.PageTitle;
				existingBlogPost.ShortDescription = blogPost.ShortDescription;
				existingBlogPost.Visible = blogPost.Visible;
				existingBlogPost.Tags = blogPost.Tags;

				await bloggieDbContext.SaveChangesAsync();

				return existingBlogPost;
			}
			return null;
		}
	}
}
