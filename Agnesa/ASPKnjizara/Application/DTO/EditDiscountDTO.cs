namespace Application.DTO
{
    public class EditDiscountDTO
    {
        public int Id { get; set; }
        public int Percentage { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int BookId { get; set; }
        public int DiscountNameId { get; set; }
    }
}
