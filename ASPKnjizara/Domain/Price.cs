namespace Domain
{
    public class Price : BaseEntity
    {
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public int BookId { get; set; }

        public virtual Book Book { get; set; }
    }
}
