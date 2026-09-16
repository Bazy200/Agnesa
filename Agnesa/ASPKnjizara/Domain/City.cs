namespace Domain
{
    public class City : BaseEntity
    {
        public string Name { get; set; }

        public virtual HashSet<User> Users { get; set; } = new HashSet<User>();
    }
}
