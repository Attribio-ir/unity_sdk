using System;
using System.Collections.Generic;

namespace AttribioSdk
{
    public class AttribioEventFailure
    {
        public string Adid { get; set; }
        public string Message { get; set; }
        public string Timestamp { get; set; }
        public string EventToken { get; set; }
        public string CallbackId { get; set; }
        public bool WillRetry { get; set; }
        public Dictionary<string, object> JsonResponse { get; set; }

        public AttribioEventFailure() {}

        public AttribioEventFailure(Dictionary<string, string> eventFailureDataMap)
        {
            if (eventFailureDataMap == null)
            {
                return;
            }

            this.Adid = AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyTimestamp);
            this.EventToken = AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyEventToken);
            this.CallbackId = AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyCallbackId);

            bool willRetry;
            if (bool.TryParse(AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyWillRetry), out willRetry))
            {
                this.WillRetry = willRetry;
            }

            string jsonResponseString = AttribioUtils.TryGetValue(eventFailureDataMap, AttribioUtils.KeyJsonResponse);
            var jsonResponseNode = JSON.Parse(jsonResponseString);
            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
            {
                this.JsonResponse = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, JsonResponse);
            }
        }

        public AttribioEventFailure(string jsonString)
        {
            var jsonNode = JSON.Parse(jsonString);
            if (jsonNode == null)
            {
                return;
            }

            this.Adid = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyTimestamp);
            this.EventToken = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyEventToken);
            this.CallbackId = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyCallbackId);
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
