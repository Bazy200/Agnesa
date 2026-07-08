using ASPKnjizara.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases
{
    public abstract class EfUseCase
    {
        protected readonly ASPContext _context;

        protected EfUseCase(ASPContext context)
        {
                _context = context; 
        }


    }
}
