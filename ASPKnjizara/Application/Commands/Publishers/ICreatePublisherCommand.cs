using Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.Publishers
{
    public interface ICreatePublisherCommand : ICommand<CreatePublisherDTO>
    {
    }
}
