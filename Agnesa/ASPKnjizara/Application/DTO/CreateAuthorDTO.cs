namespace Application.DTO
{
    public class CreateAuthorDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Biography { get; set; }
        public int BirthYear { get; set; }
        public int? DeathYear { get; set; }
        public string Nationality { get; set; }
        public string? Image { get; set; }
    }
}
