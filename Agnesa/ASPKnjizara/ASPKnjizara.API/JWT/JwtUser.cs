using Application;

namespace ASPKnjizara.API.JWT
{
    public class JwtUser : IApplicationUser
    {
        public int Id {  get; set; }

        public string Email {  get; set; }

        public IEnumerable<string> AllowedUseCases { get; set; } = Enumerable.Empty<string>();
    }
}
