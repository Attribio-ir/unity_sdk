using System;
using System.Collections.Generic;

namespace AttribioSdk
{
    public class AttribioSessionFailure
    {
        public string Adid { get; set; }
        public string Message { get; set; }
        public string Timestamp { get; set; }
        public bool WillRetry { get; set; }
        public Dictionary<string, object> JsonResponse { get; set; }

        public AttribioSessionFailure() {}

        public AttribioSessionFailure(Dictionary<string, string> sessionFailureDataMap)
        {
            if (sessionFailureDataMap == null)
            {
                return;
            }

            this.Adid = AttribioUtils.TryGetValue(sessionFailureDataMap, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.TryGetValue(sessionFailureDataMap, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.TryGetValue(sessionFailureDataMap, AttribioUtils.KeyTimestamp);

            bool willRetry;
            if (bool.TryParse(AttribioUtils.TryGetValue(sessionFailureDataMap, AttribioUtils.KeyWillRetry), out willRetry))
            {
                this.WillRetry = willRetry;
            }

            string jsonResponseString = AttribioUtils.TryGetValue(sessionFailureDataMap, AttribioUtils.KeyJsonResponse);
            var jsonResponseNode = JSON.Parse(jsonResponseString);
            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
            {
                this.JsonResponse = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, JsonResponse);
            }
        }

        public AttribioSessionFailure(string jsonString)
        {
            var jsonNode = JSON.Parse(jsonString);
            if (jsonNode == null)
			{
                return;
            }

            this.Adid = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyTimestamp);
            this.WillRetry = Convert.ToBoolean(AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyWillRetry));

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
