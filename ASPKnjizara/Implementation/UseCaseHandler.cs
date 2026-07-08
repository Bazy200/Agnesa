using Application;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using Domain;

namespace Implementation
{
    public class UseCaseHandler
    {
        private readonly IApplicationUser _user;
        private readonly ASPContext _context;

        public UseCaseHandler(IApplicationUser user, ASPContext context)
        {
            _user = user;
            _context = context;
        }

        public void Authorization(IUseCase useCase)
        {
            if (!_user.AllowedUseCases.Contains(useCase.Id))
                throw new UnauthorizedUseCaseException(_user.Email, useCase.Name);
        }

        public void ExecuteCommand<TRequest>(ICommand<TRequest> command, TRequest request)
        {
            var log = CreateLog(command);
            try
            {
                Authorization(command);
                log.IsAuthorized = true;
                command.Execute(request);
                log.IsSuccessful = true;
                _context.AuditLogs.Add(log);
                _context.SaveChanges();
            }
            catch (UnauthorizedUseCaseException ex)
            {
                log.IsAuthorized = false;
                log.IsSuccessful = false;
                log.ExceptionType = nameof(UnauthorizedUseCaseException);
                log.ExceptionMessage = ex.Message;
                _context.AuditLogs.Add(log);
                _context.SaveChanges();
                throw;
            }
            catch (Exception ex)
            {
                log.IsAuthorized = true;
                log.IsSuccessful = false;
                log.ExceptionType = ex.GetType().Name;
                log.ExceptionMessage = ex.Message;
                _context.AuditLogs.Add(log);
                _context.SaveChanges();
                throw;
            }
        }

        public TResult ExecuteQuery<TParam, TResult>(IQuery<TParam, TResult> query, TParam param)
            where TResult : class
        {
            var log = CreateLog(query);
            try
            {
                Authorization(query);
                log.IsAuthorized = true;
                return query.Execute(param);
             }
            catch (UnauthorizedUseCaseException ex)
            {
                log.IsAuthorized = false;
                log.IsSuccessful = false;
                log.ExceptionType = nameof(UnauthorizedUseCaseException);
                log.ExceptionMessage = ex.Message;
                _context.AuditLogs.Add(log);
                _context.SaveChanges();
                throw;
            }
            catch (Exception ex)
            {
                log.IsAuthorized = true;
                log.IsSuccessful = false;
                log.ExceptionType = ex.GetType().Name;
                log.ExceptionMessage = ex.Message;
                _context.AuditLogs.Add(log);
                _context.SaveChanges();
                throw;
            }

            

    }

        private AuditLog CreateLog(IUseCase useCase) => new AuditLog
        {
            UserId = _user.Id,
            UserEmail = _user.Email,
            UseCaseId = useCase.Id,
            UseCaseName = useCase.Name,
            ExecutedAt = DateTime.UtcNow
        };
    }
}
