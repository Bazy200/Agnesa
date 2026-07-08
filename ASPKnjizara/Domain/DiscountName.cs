namespace Domain
{
    public class DiscountName : BaseEntity
    {
        public string Name { get; set; }

        public virtual HashSet<Discount> Discounts { get; set; } = new HashSet<Discount>();
    }
}
