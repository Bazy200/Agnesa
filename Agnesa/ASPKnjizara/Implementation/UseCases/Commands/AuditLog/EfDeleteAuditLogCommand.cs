using Application.Commands.AuditLog;
using Application.Exceptions;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Commands.AuditLog
{
    public class EfDeleteAuditLogCommand : EfUseCase, IDeleteAuditLogCommand
    {
        public EfDeleteAuditLogCommand(ASPContext context) : base(context)
        {
        }

        public string Id => "delete-auditlog";

        public string Name => "Delete audit log";

        public void Execute(int data)
        {
            var entry = _context.AuditLogs.Find(data);

            if (entry == null)
            {
                throw new EntityNotFoundException("AuditLog", data);
            }

            _context.AuditLogs.Remove(entry);
            _context.SaveChanges();
        }
    }
}
