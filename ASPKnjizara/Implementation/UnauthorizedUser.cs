using Application;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation
{
    public class UnauthorizedUser : IApplicationUser
    {
        public int Id => 0;

        public string Email => "guest@gmail.com";

        public IEnumerable<string> AllowedUseCases => new List<string>
        { "register-user","search-books", "get-book","get-discount-names", "get-discounts", "get-categories","get-authors","get-single-author", "get-statuses", "search-publishers", "account-activation", "get-book-ratings",
        };
    }
}
