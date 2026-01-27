namespace Claro.Domain.Exceptions
{
    public class AmbiguousMatchException : DomainException
    {
        public AmbiguousMatchException(string message) : base(message) { }
    }
}
