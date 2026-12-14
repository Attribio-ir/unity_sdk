namespace AttribioSdk
{
    [System.Serializable]
    public enum AttribioLogLevel
    {
        Verbose = 1,
        Debug,
        Info,
        Warn,
        Error,
        Assert,
        Suppress
    }

    public static class AttribioLogLevelExtension
    {
        public static string ToLowercaseString(this AttribioLogLevel AttribioLogLevel)
        {
            switch (AttribioLogLevel)
            {
                case AttribioLogLevel.Verbose:
                    return "verbose";
                case AttribioLogLevel.Debug:
                    return "debug";
                case AttribioLogLevel.Info:
                    return "info";
                case AttribioLogLevel.Warn:
                    return "warn";
                case AttribioLogLevel.Error:
                    return "error";
                case AttribioLogLevel.Assert:
                    return "assert";
                case AttribioLogLevel.Suppress:
                    return "suppress";
                default:
                    return "unknown";
            }
        }

        public static string ToUppercaseString(this AttribioLogLevel AttribioLogLevel)
        {
            switch (AttribioLogLevel)
            {
                case AttribioLogLevel.Verbose:
                    return "VERBOSE";
                case AttribioLogLevel.Debug:
                    return "DEBUG";
                case AttribioLogLevel.Info:
                    return "INFO";
                case AttribioLogLevel.Warn:
                    return "WARN";
                case AttribioLogLevel.Error:
                    return "ERROR";
                case AttribioLogLevel.Assert:
                    return "ASSERT";
                case AttribioLogLevel.Suppress:
                    return "SUPPRESS";
                default:
                    return "UNKNOWN";
            }
        }
    }
}
