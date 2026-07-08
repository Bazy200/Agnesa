namespace Domain
{
    public class UseCase
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public virtual HashSet<RoleUseCase> RoleUseCases { get; set; } = new HashSet<RoleUseCase>();
    }
}
