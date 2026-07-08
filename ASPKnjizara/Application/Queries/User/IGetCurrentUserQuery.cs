using Application.DTO;

namespace Application.Queries.User
{
    public interface IGetCurrentUserQuery : IQuery<Empty, UserDTO> { }
}
