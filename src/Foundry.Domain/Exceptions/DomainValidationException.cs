namespace Foundry.Domain.Exceptions
{
    public sealed class DomainValidationException : ArgumentException
    {
        public DomainValidationException(string message)
            : base(message)
        {
        }

        public DomainValidationException(string message, string paramName)
            : base(message, paramName)
        {
        }
    }
}
