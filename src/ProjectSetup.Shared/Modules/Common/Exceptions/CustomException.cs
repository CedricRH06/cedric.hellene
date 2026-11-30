using System.Net;

namespace ProjectSetup.Shared.Modules.Common.Exceptions
{
    public class RepositoryException : Exception
    {
        public RepositoryException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class DuplicateEntryException : RepositoryException
    {
        public DuplicateEntryException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class CustomDbException : Exception
    {
        public CustomDbException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException() : base() { }

        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class CustomException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public CustomException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
