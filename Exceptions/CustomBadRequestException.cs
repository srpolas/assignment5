using System;

namespace assignment5.Exceptions
{
    public class CustomBadRequestException : Exception
    {
        public CustomBadRequestException(string message) : base(message) { }
    }
}
