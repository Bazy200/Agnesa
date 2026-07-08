using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
  public class OrderSearchDTO : PageSearch
  {
    public string? keyword { get; set; }
  }
}
