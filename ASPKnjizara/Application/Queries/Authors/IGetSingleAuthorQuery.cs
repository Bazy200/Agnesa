using Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Queries.Author
{
    public interface IGetSingleAuthorQuery : IQuery<int,AuthorDTO>
    {
    }
}
