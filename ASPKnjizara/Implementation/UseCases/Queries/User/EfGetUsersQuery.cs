using Application.DTO;
using Application.Queries.User;
using ASPKnjizara.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Queries.User
{
  public class EfGetUsersQuery : EfUseCase, IGetUsersQuery
  {
    public EfGetUsersQuery(ASPContext context)
      : base(context)
    {

    }

    public string Id => "get-users";

    public string Name => "Get users";

    public IEnumerable<UserDTO> Execute(KeywordSearchDTO request)
    {
      var query = _context.Users.AsQueryable();

      if(!string.IsNullOrEmpty(request.Keyword))
      {
          query = query.Where(x => x.FirstName.Contains(request.Keyword) || x.LastName.Contains(request.Keyword));
      }

      return query.Select(x => new UserDTO
      {
        Id = x.Id,
        FirstName = x.FirstName,
        LastName = x.LastName,
        Email = x.Email,
        Address = x.Address,
        City = x.City.Name,
        Phone = x.Phone,

      }).ToList();

    }
  }
}
