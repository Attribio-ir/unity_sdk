using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace AttribioSdk
{
    public class AttribioUtils
    {
        public const string KeyAdid = "adid";
        public const string KeyMessage = "message";
        public const string KeyNetwork = "network";
        public const string KeyAdgroup = "adgroup";
        public const string KeyCampaign = "campaign";
        public const string KeyCreative = "creative";
        public const string KeyWillRetry = "willRetry";
        public const string KeyTimestamp = "timestamp";
        public const string KeyCallbackId = "callbackId";
        public const string KeyEventToken = "eventToken";
        public const string KeyClickLabel = "clickLabel";
        public const string KeyLabel = "label";
        public const string KeyPayload = "payload";
        public const string KeyTrackerName = "trackerName";
        public const string KeyTrackerToken = "trackerToken";
        public const string KeyJsonResponse = "jsonResponse";
        public const string KeyCostType = "costType";
        public const string KeyCostAmount = "costAmount";
        public const string KeyCostCurrency = "costCurrency";
        public const string KeyFbInstallReferrer = "fbInstallReferrer";
        public const string KeySkanConversionValue = "fineValue";
        public const string KeySkanCoarseValue = "coarseValue";
        public const string KeySkanLockWindow = "lockWindow";
        public const string KeyCode = "code";

        // For testing purposes.

        public static int ConvertLogLevel(AttribioLogLevel? logLevel)
        {
            if (logLevel == null)
            {
                return -1;
            }

            return (int)logLevel;
        }

        public static int ConvertBool(bool? value)
        {
            if (value == null)
            {
                return -1;
            }
            if (value.Value)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public static double ConvertDouble(double? value)
        {
            if (value == null)
            {
                return -1;
            }

            return (double)value;
        }

        public static int ConvertInt(int? value)
        {
            if (value == null)
            {
                return -1;
            }

            return (int)value;
        }

        public static long ConvertLong(long? value)
        {
            if (value == null)
            {
                return -1;
            }

            return (long)value;
        }

        public static string ConvertReadOnlyCollectionToJson(ReadOnlyCollection<string> list)
        {
            if (list == null)
            {
                return null;
            }

            List<string> processedList = new List<string>();
            for (int i = 0; i < list.Count; i += 1)
            {
                string item = list[i];

                if (item == null)
                {
                    continue;
                }

                processedList.Add(item);
            }

            // create JSON array
            var jsonArray = new JSONArray();
            foreach (var listItem in processedList)
            {
                jsonArray.Add(new JSONData(listItem));
            }

            return jsonArray.ToString();
        }

        public static string GetJsonResponseCompact(Dictionary<string, object> dictionary)
        {
            string logJsonResponse = "";

            if (dictionary == null)
            {
                return logJsonResponse;
            }
            else
            {
                int preLoopCounter = 0;
                logJsonResponse += "{";

                foreach (KeyValuePair<string, object> pair in dictionary)
                {
                    string valueString = pair.Value as string;

                    if (valueString != null)
                    {
                        if (++preLoopCounter > 1)
                        {
                            logJsonResponse += ",";
                        }

                        // if the value is another JSON/complex-structure
                        if (valueString.StartsWith("{") && valueString.EndsWith("}"))
                        {
                            logJsonResponse += "\"" + pair.Key + "\"" + ":" + valueString;
                        }
                        else
                        {
                            logJsonResponse += "\"" + pair.Key + "\"" + ":" + "\"" + valueString + "\"";
                        }

                        continue;
                    }

                    Dictionary<string, object> valueDictionary = pair.Value as Dictionary<string, object>;

                    if (++preLoopCounter > 1)
                    {
                        logJsonResponse += ",";
                    }

                    logJsonResponse += "\"" + pair.Key + "\"" + ":";
                    logJsonResponse += GetJsonResponseCompact(valueDictionary);
                }

                logJsonResponse += "}";
            }

            return logJsonResponse;
        }

        public static string GetJsonString(JSONNode node, string key)
        {
            if (node == null)
            {
                return null;
            }

            // Access value object and cast it to JSONData.
            var nodeValue = node[key] as JSONData;

            if (nodeValue == null)
            {
                return null;
            }

            if (nodeValue == "")
            {
                return null;
            }

            return nodeValue.Value;
        }

        public static void WriteJsonResponseDictionary(JSONClass jsonObject, Dictionary<string, object> output)
        {
            foreach (KeyValuePair<string, JSONNode> pair in jsonObject)
            {
                // Try to cast value as a complex object.
                var subNode = pair.Value.AsObject;
                var key = pair.Key;

                // Value is not a complex object.
                if (subNode == null)
                {
                    var value = pair.Value.Value;
                    output.Add(key, value);
                    continue;
                }

                // Create new dictionary for complex type.
                var newSubDictionary = new Dictionary<string, object>();

                // Save it in the current dictionary.
                output.Add(key, newSubDictionary);

                // Recursive call to fill new dictionary.
                WriteJsonResponseDictionary(subNode, newSubDictionary);
            }
        }

        public static string TryGetValue(Dictionary<string, string> dictionary, string key)
        {
            string value;
            if (dictionary.TryGetValue(key, out value))
            {
                if (value == "")
                {
                    return null;
                }
                return value;
            }
            return null;
        }

        public static Dictionary<string, string> GetSkanUpdateDataDictionary(string skanUpdateData)
        {
            Dictionary<string, string> skanUpdateDataDictionary = new Dictionary<string, string>();
            var skanUpdateDataNode = JSON.Parse(skanUpdateData);
            if (skanUpdateDataNode != null && skanUpdateDataNode.AsObject != null)
            {
                Dictionary<string, object> temp = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(skanUpdateDataNode.AsObject, temp);
                foreach (KeyValuePair<string, object> entry in temp)
                {
                    skanUpdateDataDictionary.Add(entry.Key, entry.Value.ToString());
                }
            }
            return skanUpdateDataDictionary;
        }

        public static Dictionary<string, object> GetAttributionJsonResponse(string attributionJsonResponse)
        {
            Dictionary<string, object> attributionJsonResponseDictionary = new Dictionary<string, object>();
            var attributionJsonResponseNode = JSON.Parse(attributionJsonResponse);
            if (attributionJsonResponseNode != null && attributionJsonResponseNode.AsObject != null)
            {
                Dictionary<string, object> temp = new Dictionary<string, object>();
                AttribioUtils.WriteJsonResponseDictionary(attributionJsonResponseNode.AsObject, temp);
                foreach (KeyValuePair<string, object> entry in temp)
                {
                    attributionJsonResponseDictionary.Add(entry.Key, entry.Value);
                }
            }
            return attributionJsonResponseDictionary;
        }

        public static string GetValueOrEmptyToNull(string value)
        {
            return string.IsNullOrEmpty(value) ? null : value;
        }

#if UNITY_ANDROID
#endif
    }
}
