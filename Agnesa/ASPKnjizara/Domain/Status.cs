namespace Domain
{
    public class Status : BaseEntity
    {
        public string Name { get; set; }

        public virtual HashSet<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
