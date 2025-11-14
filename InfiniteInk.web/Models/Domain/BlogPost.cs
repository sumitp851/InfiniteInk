using System.ComponentModel.DataAnnotations;

namespace InfiniteInk.web.Models.Domain
{
    public class BlogPost
    {
        [Required]
        public Guid Id { get; set; }

		[Required]
		public string Heading { get; set; }
		[Required]
		public string PageTitle { get; set; }
		[Required]
		public string Content { get; set; }
		[Required]
		public string ShortDescription { get; set; }
		[Required]
		public string FeaturedImageUrl  { get; set; }
		[Required]
		public string UrlHandle { get; set; }
		[Required]
		public DateTime PublishedDate { get; set; }
		[Required]
		public string Author { get; set; }
		[Required]
		public bool Visible { get; set; }

        public ICollection<Tag> Tags { get; set; }

        public ICollection<BlogPostLike> Likes { get; set; }
        public ICollection<BlogPostComment> Comments { get; set; }
    }
}
