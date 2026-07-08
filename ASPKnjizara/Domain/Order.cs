namespace Domain
{
    public class Order : BaseEntity
    {
        public DateTime Date { get; set; }
        public int StatusId { get; set; }
        public int UserId { get; set; }

        public virtual Status Status { get; set; }
        public virtual User User { get; set; }
        public virtual HashSet<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
    }
}
