using System;
using System.Collections.Generic;

namespace AttribioSdk
{
    public class AttribioEventSuccess
    {
        public string Adid { get; set; }
        public string Message { get; set; }
        public string Timestamp { get; set; }
        public string EventToken { get; set; }
        public string CallbackId { get; set; }
        public Dictionary<string, object> JsonResponse { get; set; }

        public AttribioEventSuccess() {}

        public AttribioEventSuccess(Dictionary<string, string> eventSuccessDataMap)
        {
            if (eventSuccessDataMap == null)
            {
                return;
            }

            this.Adid = AttribioUtils.TryGetValue(eventSuccessDataMap, AttribioUtils.KeyAdid);
            this.Message = AttribioUtils.TryGetValue(eventSuccessDataMap, AttribioUtils.KeyMessage);
            this.Timestamp = AttribioUtils.TryGetValue(eventSuccessDataMap, AttribioUtils.KeyTimestamp);
            this.EventToken = AttribioUtils.TryGetValue(eventSuccessDataMap, AttribioUtils.KeyEventToken);
            this.CallbackId = AttribioUtils.TryGetValue(eventSuccessDataMap, AttribioUtils.KeyCallbackId);

            string jsonResponseString = AttribioUtils.TryGetValue(eventSuccessDataMap, AttribioUtils.KeyJsonResponse);
            var jsonResponseNode = JSON.Parse(jsonResponseString);
            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
            {
                this.JsonResponse = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, JsonResponse);
            }
        }

        public AttribioEventSuccess(string jsonString)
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
