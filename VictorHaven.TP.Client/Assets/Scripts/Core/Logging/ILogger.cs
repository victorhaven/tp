using System;

namespace Core.Logging
{
    public interface ILogger
    {
        void LogWarning(string message);
        void LogFatal(string message);
        void LogFatal(string message, Exception exception);
    }
}
