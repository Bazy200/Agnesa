namespace Application.DTO
{
    public class BookInputDTO
    {
        public string Name { get; set; }
        public string ArticleCode { get; set; }
        public string Description { get; set; }
        public string Isbn { get; set; }
        public int NumberOfPages { get; set; }
        public int PublicationYear { get; set; }
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }
        public int AuthorId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? Image { get; set; }
    }
}
