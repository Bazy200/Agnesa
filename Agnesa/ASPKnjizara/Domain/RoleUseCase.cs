namespace Domain
{
    public class RoleUseCase
    {
        public int RoleId { get; set; }
        public string UseCaseId { get; set; }
        public virtual Role Role { get; set; }
        public virtual UseCase UseCase { get; set; }
    }
}
