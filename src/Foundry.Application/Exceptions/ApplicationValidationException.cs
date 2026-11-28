namespace Foundry.Application.Exceptions
{
    public sealed class ApplicationValidationException : ArgumentException
    {
        public ApplicationValidationException(string message) : base(message)
        {
        }

        public ApplicationValidationException(string message, string paramName) : base(message, paramName)
        {
        }
    }
}
