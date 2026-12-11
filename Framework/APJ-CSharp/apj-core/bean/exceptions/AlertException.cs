using System;

namespace bean.exceptions
{
    public class AlertException : Exception
    {
        public AlertException(string message) : base(message)
        {
        }
    }
}
