namespace Application.DTO
{
    public class RatingResponseDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int Value { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
