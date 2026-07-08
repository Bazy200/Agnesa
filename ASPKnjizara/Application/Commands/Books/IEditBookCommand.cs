using Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.Books
{
    public interface IEditBookCommand : ICommand<EditBookDTO>
    {
    }
}
