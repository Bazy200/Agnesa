using Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.Categories
{
    public interface ICreateCategory : ICommand<CategoryDTO>
    {
    }
}
