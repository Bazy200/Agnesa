namespace Domain
{
    public class Role : BaseEntity
    {
        public string Name { get; set; }
        public virtual HashSet<RoleUseCase> RoleUseCases { get; set; } = new HashSet<RoleUseCase>();
        public virtual HashSet<User> Users { get; set; } = new HashSet<User>();
    }
}
