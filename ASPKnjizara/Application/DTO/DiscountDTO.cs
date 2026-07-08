using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class DiscountDTO
    {
        public int Id { get; set; }
        public int Percentage { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Book { get; set; }
        public string DiscountName { get; set; }
    }
}
