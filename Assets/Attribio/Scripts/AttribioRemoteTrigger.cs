namespace AttribioSdk
{
    public class AttribioRemoteTrigger
    {
        public string Label { get; set; }
        public string Payload { get; set; }

        public AttribioRemoteTrigger()
        {
            this.Payload = "{}";
        }

        public AttribioRemoteTrigger(string jsonString)
            : this()
        {
            if (string.IsNullOrEmpty(jsonString))
            {
                return;
            }

            var jsonNode = JSON.Parse(jsonString);
            if (jsonNode == null)
            {
                return;
            }

            this.Label = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyLabel);

            string payload = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyPayload);
            if (payload != null)
            {
                this.Payload = payload;
                return;
            }

            var payloadNode = jsonNode[AttribioUtils.KeyPayload];
            if (payloadNode != null)
            {
                this.Payload = payloadNode.ToString();
            }
        }

        public AttribioRemoteTrigger(string label, string payload)
            : this()
        {
            this.Label = label;
            this.Payload = string.IsNullOrEmpty(payload) ? "{}" : payload;
        }
    }
}
