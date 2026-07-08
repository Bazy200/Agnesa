namespace Domain
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int CityId { get; set; }
        public string? ActivationCode { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public DateTime? ActivatedAt { get; set; }

        public int RoleId { get; set; }
        public virtual Role Role { get; set; }
        public virtual City City { get; set; }
        public virtual HashSet<Order> Orders { get; set; } = new HashSet<Order>();
        public virtual HashSet<UserUseCase> UserUseCases { get; set; } = new HashSet<UserUseCase>();
        public virtual HashSet<Rating> Ratings { get; set; } = new HashSet<Rating>();
        public virtual HashSet<Cart> Carts { get; set; } = new HashSet<Cart>();
    }
}
