namespace Domain
{
    public class Publisher : BaseEntity
    {
        public string Name { get; set; }

        public virtual HashSet<Book> Books { get; set; } = new HashSet<Book>();
    }
}
