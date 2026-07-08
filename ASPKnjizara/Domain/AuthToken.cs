using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class AuthToken : BaseEntity
    {
        public string TokenId { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime Expires_at { get; set; }
        public DateTime? Invalidated_at { get; set; }
        public int? BaseTokenId { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public virtual AuthToken JwtToken { get; set; }
        public virtual AuthToken RefreshToken { get; set; }

    }
}
