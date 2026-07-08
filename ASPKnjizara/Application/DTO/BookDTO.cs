using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class BookDTO
    {
        public int Id {  get; set; }
        public string BookName { get; set; }
        public string ArticleCode { get; set; }
        public string Description { get; set; }
        public string Isbn { get; set; }
        public int NumberOfPages { get; set; }
        public int PublicationYear { get; set; }
        public string Category { get; set; }
        public string Publisher { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public double? Rating { get; set; }
        public double? Discount { get; set; }
        public string? DiscountName { get; set; }
        public DateTime? DiscountDateTo { get; set; }
    }
}
