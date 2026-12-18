namespace yala.core.Models
{
    public class Book
    {
        public Guid Id { get; set; }
        public int CoverId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? CoverUrl { get; set; } = string.Empty;
        public required Genre Genre { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}
