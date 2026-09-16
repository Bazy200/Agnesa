using Application;
using Application.DTO;
using Application.Exceptions;
using Application.Queries.User;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.User
{
    public class EfGetCurrentUserQuery : EfUseCase, IGetCurrentUserQuery
    {
        private readonly IApplicationUser _user;

        public EfGetCurrentUserQuery(ASPContext context, IApplicationUser user)
            : base(context)
        {
            _user = user;
        }

        public string Id => "get-current-user";

        public string Name => "Get Current User";

        public UserDTO Execute(Empty _)
        {
           var user = _context.Users.Find(_user.Id);

            if(user == null)
            {
              throw new EntityNotFoundException("User", _user.Id);
            }

            return new UserDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                City = user.City.Name
            };
        }
    }
}
