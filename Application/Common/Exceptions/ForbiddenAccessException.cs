using System;

namespace Claro.Application.Common.Exceptions
{
    /// <summary>
    /// An exception that should be thrown if the user is trying to access data that he/she doesn't have permission for.
    /// </summary>
    public class ForbiddenAccessException : Exception { }
}
