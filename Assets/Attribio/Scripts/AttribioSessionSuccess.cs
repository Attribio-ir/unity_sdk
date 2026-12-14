using System.Collections.Generic;

namespace AttribioSdk
{
    public class AttribioSessionSuccess
    {
        public string Adid { get; set; }
        public string Message { get; set; }
        public string Timestamp { get; set; }
        public Dictionary<string, object> JsonResponse { get; set; }

        public AttribioSessionSuccess() {}

        public AttribioSessionSuccess(Dictionary<string, string> sessionSuccessDataMap)
        {
            if (sessionSuccessDataMap == null)
            {
                return;
            }

            this.Adid = AttribioUtils.TryGetValue(sessionSuccessDataMap, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.TryGetValue(sessionSuccessDataMap, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.TryGetValue(sessionSuccessDataMap, AttribioUtils.KeyTimestamp);

            string jsonResponseString = AttribioUtils.TryGetValue(sessionSuccessDataMap, AttribioUtils.KeyJsonResponse);
            var jsonResponseNode = JSON.Parse(jsonResponseString);
            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
            {
                this.JsonResponse = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, JsonResponse);
            }
        }

        public AttribioSessionSuccess(string jsonString)
        {
            var jsonNode = JSON.Parse(jsonString);
            if (jsonNode == null)
			{
                return;
            }

            this.Adid = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyTimestamp);

            var jsonResponseNode = jsonNode[AttribioUtils.KeyJsonResponse];
            if (jsonResponseNode == null)
            {
                return;
            }
            if (jsonResponseNode.AsObject == null)
            {
                return;
            }

            this.JsonResponse = new Dictionary<string, object>();
            AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, JsonResponse);
        }

        public void BuildJsonResponseFromString(string jsonResponseString)
        {
            var jsonNode = JSON.Parse(jsonResponseString);
            if (jsonNode == null)
            {
                return;
            }

            this.JsonResponse = new Dictionary<string, object>();
            AttribioUtils.WriteJsonResponseDictionary(jsonNode.AsObject, JsonResponse);
        }

        public string GetJsonResponseAsString()
        {
            return AttribioUtils.GetJsonResponseCompact(JsonResponse);
        }
    }
}
