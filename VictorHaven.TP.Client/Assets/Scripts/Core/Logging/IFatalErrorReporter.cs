using System;

namespace Core.Logging
{
    public interface IFatalErrorReporter
    {
        void ReportFatal(string message, Exception exception);
    }
}
