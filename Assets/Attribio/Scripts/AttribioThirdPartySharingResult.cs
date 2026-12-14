namespace AttribioSdk
{
    public class AttribioThirdPartySharingResult
    {
        public string ThirdPartySharingSettingsJson { get; set; }

        public AttribioThirdPartySharingResult() {}

        public AttribioThirdPartySharingResult(string thirdPartySharingSettingsJson)
        {
            this.ThirdPartySharingSettingsJson = thirdPartySharingSettingsJson;
        }
    }
}
