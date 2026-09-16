namespace Application.DTO
{
    public class BookDetailDTO : BookDTO
    {
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }
        public int Quantity { get; set; }
        public bool UserBoughtBook { get; set; }
        public bool UserHasRated { get; set; }
    }
}
