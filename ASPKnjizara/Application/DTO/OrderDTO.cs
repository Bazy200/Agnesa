using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
  public class OrderDTO
  {
    public int Id { get; set; }
    public DateTime Date {  get; set; }
    public string Status { get; set; }
    public string User {  get; set; }
    public decimal Price { get; set; }
    public int BookNumber { get; set; }
  }
}
