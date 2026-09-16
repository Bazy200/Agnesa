using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class UnauthorizedUseCaseException : Exception
    {
        public UnauthorizedUseCaseException(string email, string useCaseName)
            : base($"User {email} has tried to execute {useCaseName}.")
        {

        }
    }
}
