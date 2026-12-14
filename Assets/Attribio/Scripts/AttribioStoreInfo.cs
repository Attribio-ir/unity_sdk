using System;

namespace AttribioSdk
{
    public class AttribioStoreInfo
    {
        public string StoreName { get; private set; }
        public string StoreAppId { get; set; }

        public AttribioStoreInfo(string storeName)
        {
            this.StoreName = storeName;
        }
    }
}
