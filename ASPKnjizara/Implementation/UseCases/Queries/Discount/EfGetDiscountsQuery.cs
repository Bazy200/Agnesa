using Application.DTO;
using Application.Queries.Discount;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Discount
{
  public class EfGetDiscountsQuery : EfUseCase, IGetDiscountsQuery
  {
    public EfGetDiscountsQuery(ASPContext context)
      : base(context)
    {

    }

    public string Id => "get-discounts";

    public string Name => "Get discounts";

    public PagedResponse<DiscountDTO> Execute(DiscountSearchDTO request)
    {
      var query = _context.Discounts.AsQueryable();

      return new PagedResponse<DiscountDTO>
      {
        CurrentPage = request.Page.Value,
        PerPage = request.PerPage.Value,
        Items = query.Select(x => new DiscountDTO
        {
          Id = x.Id,
          DateFrom = x.DateFrom,
          DateTo = x.DateTo,
          Percentage = x.Percentage,
          DiscountName = x.DiscountName.Name,
          Book = x.Book.Name
        }),
        TotalCount = query.Count(),
      };
    }
  }
}
