namespace Application.DTO
{
    public class BookSearchDTO : PageSearch
    {
        public string? Keyword { get; set; }
        public string? Category { get; set; }
        public string? Publisher { get; set; }
        public double? Rating { get; set; } 
        public decimal? Price_from {  get; set; }
        public decimal? Price_to { get; set; }
        public bool? isDiscounted { get; set; }
        public string? SortBy { get; set; }

    }
}
