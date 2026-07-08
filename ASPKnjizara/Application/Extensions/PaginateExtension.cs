using Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Application.Extensions
{
  public static class PaginateExtension
  {
    public static PagedResponse<TDto> Paginate<TEntity, TDto>(this IQueryable<TEntity> query, PageSearch request, Expression<Func<TEntity, TDto>> transform)
            where TDto : class
    {
      if (request.PerPage < 5)
      {
        request.PerPage = 10;
      }

      if (request.Page < 1)
      {
        request.Page = 1;
      }

      var skip = (request.Page - 1) * request.PerPage;

      var totalCount = query.Count();

      query = query.Skip(skip.Value).Take(request.PerPage.Value);

      return new PagedResponse<TDto>
      {
        PerPage = request.PerPage.Value,
        CurrentPage = request.Page.Value, 
        TotalCount = totalCount,
        Items = query.Select(transform),
      };
    }
  }
}
