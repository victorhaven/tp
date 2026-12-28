using System;
using UnityEngine;

namespace UnityWorld.Logging
{
    public sealed class UnityLogger : Core.Logging.ILogger
    {
        public void LogWarning(string message)
        {
            Debug.LogWarning(message);
        }

        public void LogFatal(string message)
        {
            Debug.LogError(message);
        }

        public void LogFatal(string message, Exception exception)
        {
            Debug.LogError(message);
            if (exception != null)
            {
                Debug.LogException(exception);
            }
        }
    }
}
