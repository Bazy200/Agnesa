namespace Domain
{
    public class Discount : BaseEntity
    {
        public int Percentage { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int BookId { get; set; }
        public int DiscountNameId { get; set; }

        public virtual Book Book { get; set; }
        public virtual DiscountName DiscountName { get; set; }
    }
}
