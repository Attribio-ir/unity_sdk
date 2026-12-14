using System;
using System.Collections.Generic;

namespace AttribioSdk
{
    public class AttribioAttribution
    {
        public string TrackerToken { get; set; }
        public string TrackerName { get; set; }
        public string Network { get; set; }
        public string Campaign { get; set; }
        public string Adgroup { get; set; }
        public string Creative { get; set; }
        public string ClickLabel { get; set; }
        public string CostType { get; set; }
        public double? CostAmount { get; set; }
        public string CostCurrency { get; set; }
        public Dictionary<string, object> JsonResponse { get; set; }
        // Android only
        public string FbInstallReferrer { get; set; }

        public AttribioAttribution() {}

        public AttribioAttribution(string jsonString)
        {
            var jsonNode = JSON.Parse(jsonString);
            if (jsonNode == null)
            {
                return;
            }

            this.TrackerName = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyTrackerName);
            this.TrackerToken = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyTrackerToken);
            this.Network = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyNetwork);
            this.Campaign = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyCampaign);
            this.Adgroup = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyAdgroup);
            this.Creative = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyCreative);
            this.ClickLabel = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyClickLabel);
            this.CostType = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyCostType);
            try
            {
                this.CostAmount = double.Parse(
                    AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyCostAmount),
                    System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                // attribution response doesn't contain cost amount attached
                // value will default to null
            }
            this.CostCurrency = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyCostCurrency);
            this.FbInstallReferrer = AttribioUtils.GetJsonString(jsonNode, AttribioUtils.KeyFbInstallReferrer);

            var jsonResponseValue = jsonNode[AttribioUtils.KeyJsonResponse];
            if (jsonResponseValue == null)
            {
                return;
            }
            this.JsonResponse = AttribioUtils.GetAttributionJsonResponse(jsonResponseValue);
        }

        public AttribioAttribution(Dictionary<string, string> dicAttributionData)
        {
            if (dicAttributionData == null)
            {
                return;
            }

            this.TrackerName = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyTrackerName);
            this.TrackerToken = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyTrackerToken);
            this.Network = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyNetwork);
            this.Campaign = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyCampaign);
            this.Adgroup = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyAdgroup);
            this.Creative = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyCreative);
            this.ClickLabel = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyClickLabel);
            this.CostType = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyCostType);
            try
            {
                this.CostAmount = double.Parse(
                    AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyCostAmount),
                    System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                // attribution response doesn't contain cost amount attached
                // value will default to null
            }
            this.CostCurrency = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyCostCurrency);
            this.FbInstallReferrer = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyFbInstallReferrer);

            string jsonResponseString = AttribioUtils.TryGetValue(dicAttributionData, AttribioUtils.KeyJsonResponse);
            var jsonResponseNode = JSON.Parse(jsonResponseString);
            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
            {
                this.JsonResponse = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, this.JsonResponse);
            }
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
