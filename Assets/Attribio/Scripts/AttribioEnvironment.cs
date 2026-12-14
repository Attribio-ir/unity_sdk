namespace AttribioSdk
{
    [System.Serializable]
    public enum AttribioEnvironment
    {
        Sandbox,
        Production
    }

    public static class AttribioEnvironmentExtension
    {
        public static string ToLowercaseString(this AttribioEnvironment attribioEnvironment)
        {
            switch (attribioEnvironment)
            {
                case AttribioEnvironment.Sandbox:
                    return "sandbox";
                case AttribioEnvironment.Production:
                    return "production";
                default:
                    return "unknown";
            }
        }
    }
}
