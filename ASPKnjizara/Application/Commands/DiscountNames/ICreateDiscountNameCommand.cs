using Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands.DiscountNames
{
    public interface ICreateDiscountNameCommand : ICommand<DiscountNameDTO>
    {
    }
}
