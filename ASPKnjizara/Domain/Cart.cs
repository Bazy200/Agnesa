namespace Domain
{
    public class Cart : BaseEntity
    {
        public int BookId { get; set; }
        public int UserId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Book Book { get; set; }
        public virtual User User { get; set; }
    }
}
