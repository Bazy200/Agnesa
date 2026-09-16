namespace Domain
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public int? ParentId { get; set; }

        public virtual Category Parent { get; set; }
        public virtual HashSet<Category> Children { get; set; } = new HashSet<Category>();
        public virtual HashSet<Book> Books { get; set; } = new HashSet<Book>();
    }
}
