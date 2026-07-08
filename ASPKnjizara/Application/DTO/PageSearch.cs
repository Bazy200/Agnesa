using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class PageSearch
    {
        public int? PerPage { get; set; } = 10;
        public int? Page { get; set; } = 1;
    }

    public class PagedResponse<TDto>
        where TDto : class
    {
        public int TotalCount { get; set; }
        public int PagesCount => (int)Math.Ceiling((decimal)TotalCount / PerPage);
        public int CurrentPage { get; set; }
        public int PerPage { get; set; }
        public IEnumerable<TDto> Items { get; set; }
  }
}
