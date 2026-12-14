using System;

namespace AttribioSdk
{
    public class AttribioDeeplink
    {
        public string Deeplink { get; private set; }
        public string Referrer { get; set; }

        public AttribioDeeplink(string deeplink)
        {
            this.Deeplink = deeplink;
        }
    }
}
