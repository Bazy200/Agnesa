namespace Application.DTO
{
    public class CreateDiscountDTO
    {
        public int Percentage { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int BookId { get; set; }
        public int DiscountNameId { get; set; }
    }
}
