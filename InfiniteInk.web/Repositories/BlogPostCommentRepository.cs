using InfiniteInk.web.Data;
using InfiniteInk.web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InfiniteInk.web.Repositories
{
    public class BlogPostCommentRepository : IBlogPostCommentRepository
    {
        private readonly BloggieDbContext bloggieDbContext;

        public BlogPostCommentRepository(BloggieDbContext bloggieDbContext)
        {
            this.bloggieDbContext = bloggieDbContext;
        }
        public async Task<BlogPostComment> AddAsync(BlogPostComment blogPostComment)
        {
           await bloggieDbContext.AddAsync(blogPostComment);
        await bloggieDbContext.SaveChangesAsync();
            return blogPostComment;
        }

        public async Task<IEnumerable<BlogPostComment>> GetCommentsByBlogIdAsync(Guid blogPostId)
        {
            return await bloggieDbContext.BlogPostComment.Where(x=>x.BlogPostId == blogPostId).ToListAsync();
        }
    }
}
