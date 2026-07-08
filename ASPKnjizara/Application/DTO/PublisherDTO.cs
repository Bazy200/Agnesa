namespace Application.DTO
{
    public class PublisherDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<string> Books { get; set; }
    }

    public class CreatePublisherDTO
    {
        public string Name { get; set; }
    }
}
