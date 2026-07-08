namespace Domain
{
    public class Book : BaseEntity
    {
        public string Name { get; set; }
        public string ArticleCode { get; set; }
        public string Description { get; set; }
        public string Isbn { get; set; }
        public int NumberOfPages { get; set; }
        public int PublicationYear { get; set; }
        public string? Image { get; set; }
        public int Quantity { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }
        public int AuthorId { get; set; }

        public virtual Category Category { get; set; }
        public virtual Publisher Publisher { get; set; }
        public virtual Autor Author { get; set; }

        public virtual HashSet<Price> Prices { get; set; } = new HashSet<Price>();
        public virtual HashSet<Discount> Discounts { get; set; } = new HashSet<Discount>();
        public virtual HashSet<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public virtual HashSet<Rating> Ratings { get; set; } = new HashSet<Rating>();
        public virtual HashSet<Cart> Carts { get; set; } = new HashSet<Cart>();
    }
}
