using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Domain.Exceptions
{
    public sealed class InvalidApplicationStateException : DomainException
    {
        public InvalidApplicationStateException(string currentState, string attemptedAction)
            : base($"Cannot {attemptedAction} an application in '{currentState}' state.")
        {
        }
    }
}
