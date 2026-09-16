using Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.Users
{
    public interface IRegisterUserCommand : ICommand<RegisterUserDTO>
    {
    }
}
