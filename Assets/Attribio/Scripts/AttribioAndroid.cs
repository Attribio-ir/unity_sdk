using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Scripting;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace AttribioSdk
{
#if UNITY_ANDROID
#if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
#endif
    internal static class AttribioAndroid
    {
        private const string sdkPrefix = "unity1.0.0";
        private static bool isDeferredDeeplinkOpeningEnabled = true;
        private static AndroidJavaClass ajcAttribio = new AndroidJavaClass("com.attribio.sdk.Attribio");
        private static AndroidJavaObject ajoCurrentActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
        private static DeferredDeeplinkListener onDeferredDeeplinkListener;
        private static AttributionChangedListener onAttributionChangedListener;
        private static EventTrackingFailedListener onEventTrackingFailedListener;
        private static EventTrackingSucceededListener onEventTrackingSucceededListener;
        private static SessionTrackingFailedListener onSessionTrackingFailedListener;
        private static SessionTrackingSucceededListener onSessionTrackingSucceededListener;
        private static RemoteTriggerListener onRemoteTriggerListener;
        private static DeeplinkResolutionListener onDeeplinkResolvedListener;
        private static ThirdPartySharingSettingsChangedListener onThirdPartySharingSettingsChangedListener;

        public static void InitSdk(AttribioConfig attribioConfig)
        {
            string environment = attribioConfig.Environment == AttribioEnvironment.Production ? "production" : "sandbox";

            using (AndroidJavaObject ajoAttribioConfig = attribioConfig.AllowSuppressLogLevel != null ?
                new AndroidJavaObject("com.attribio.sdk.AttribioConfig", ajoCurrentActivity, attribioConfig.AppId, environment, attribioConfig.AllowSuppressLogLevel.Value) :
                new AndroidJavaObject("com.attribio.sdk.AttribioConfig", ajoCurrentActivity, attribioConfig.AppId, environment))
            {
                // check if deferred deeplink should be launched by the SDK
                if (attribioConfig.IsDeferredDeeplinkOpeningEnabled != null)
                {
                    isDeferredDeeplinkOpeningEnabled = (bool)attribioConfig.IsDeferredDeeplinkOpeningEnabled;
                }

                // check log level
                if (attribioConfig.LogLevel != null)
                {
                    AndroidJavaObject ajoLogLevel;
                    if (attribioConfig.LogLevel.Value.ToUppercaseString().Equals("SUPPRESS"))
                    {
                        ajoLogLevel = new AndroidJavaClass("com.attribio.sdk.LogLevel").GetStatic<AndroidJavaObject>("SUPPRESS");
                    }
                    else
                    {
                        ajoLogLevel = new AndroidJavaClass("com.attribio.sdk.LogLevel").GetStatic<AndroidJavaObject>(attribioConfig.LogLevel.Value.ToUppercaseString());
                    }

                    if (ajoLogLevel != null)
                    {
                        ajoAttribioConfig.Call("setLogLevel", ajoLogLevel);
                    }
                }

                // set Unity SDK prefix
                ajoAttribioConfig.Call("setSdkPrefix", sdkPrefix);

                // check read device IDs only once
                if (attribioConfig.IsDeviceIdsReadingOnceEnabled != null)
                {
                    if (attribioConfig.IsDeviceIdsReadingOnceEnabled == true)
                    {
                        ajoAttribioConfig.Call("enableDeviceIdsReadingOnce");
                    }
                }

                // check if COPPA compliance is enabled
                if (attribioConfig.IsCoppaComplianceEnabled != null)
                {
                    if (attribioConfig.IsCoppaComplianceEnabled == true)
                    {
                        ajoAttribioConfig.Call("enableCoppaCompliance");
                    }
                }

                // check if Play Store Kids compliance is enabled
                if (attribioConfig.IsPlayStoreKidsComplianceEnabled != null)
                {
                    if (attribioConfig.IsPlayStoreKidsComplianceEnabled == true)
                    {
                        ajoAttribioConfig.Call("enablePlayStoreKidsCompliance");
                    }
                }

                // check if user enabled sening in the background
                if (attribioConfig.IsSendingInBackgroundEnabled != null)
                {
                    if (attribioConfig.IsSendingInBackgroundEnabled == true)
                    {
                        ajoAttribioConfig.Call("enableSendingInBackground");
                    }
                }

                // check if user wants to get cost data in attribution callback
                if (attribioConfig.IsCostDataInAttributionEnabled != null)
                {
                    if (attribioConfig.IsCostDataInAttributionEnabled == true)
                    {
                        ajoAttribioConfig.Call("enableCostDataInAttribution");
                    }
                }

                // check if user wants to run preinstall campaigns
                if (attribioConfig.IsPreinstallTrackingEnabled != null)
                {
                    if (attribioConfig.IsPreinstallTrackingEnabled == true)
                    {
                        ajoAttribioConfig.Call("enablePreinstallTracking");
                    }
                }

                // check if first session delay has been enabled
                if (attribioConfig.IsFirstSessionDelayEnabled != null)
                {
                    if (attribioConfig.IsFirstSessionDelayEnabled == true)
                    {
                        ajoAttribioConfig.Call("enableFirstSessionDelay");
                    }
                }

                // check if user has set custom preinstall file path
                if (attribioConfig.PreinstallFilePath != null)
                {
                    ajoAttribioConfig.Call("setPreinstallFilePath", attribioConfig.PreinstallFilePath);
                }

                // check if FB app ID has been set
                if (attribioConfig.FbAppId != null)
                {
                    ajoAttribioConfig.Call("setFbAppId", attribioConfig.FbAppId);
                }

                // check if app set ID reading should be disabled
                if (attribioConfig.IsAppSetIdReadingEnabled != null)
                {
                    if (attribioConfig.IsAppSetIdReadingEnabled == false)
                    {
                        ajoAttribioConfig.Call("disableAppSetIdReading");
                    }
                }

                // check if FB ID reading should be disabled
                if (attribioConfig.IsFbIdReadingEnabled != null)
                {
                    if (attribioConfig.IsFbIdReadingEnabled == false)
                    {
                        ajoAttribioConfig.Call("disableFbIdReading");
                    }
                }

                // check if user has set default tracker token
                if (attribioConfig.DefaultTracker != null)
                {
                    ajoAttribioConfig.Call("setDefaultTracker", attribioConfig.DefaultTracker);
                }

                // check if user has set external device identifier
                if (attribioConfig.ExternalDeviceId != null)
                {
                    ajoAttribioConfig.Call("setExternalDeviceId", attribioConfig.ExternalDeviceId);
                }

                // check if user has set max number of event deduplication IDs
                if (attribioConfig.EventDeduplicationIdsMaxSize != null)
                {
                    using (AndroidJavaObject ajoEventDeduplicationIdsMaxSize = new AndroidJavaObject("java.lang.Integer", attribioConfig.EventDeduplicationIdsMaxSize.Value))
                    {
                        ajoAttribioConfig.Call("setEventDeduplicationIdsMaxSize", ajoEventDeduplicationIdsMaxSize);
                    }
                }

                // check if user has set custom URL strategy
                if (attribioConfig.UrlStrategyDomains != null &&
                    attribioConfig.ShouldUseSubdomains != null &&
                    attribioConfig.IsDataResidency != null)
                {
                    using (var ajoUrlStrategyDomains = new AndroidJavaObject("java.util.ArrayList"))
                    {
                        foreach (string domain in attribioConfig.UrlStrategyDomains)
                        {
                            ajoUrlStrategyDomains.Call<bool>("add", domain);
                        }
                        ajoAttribioConfig.Call("setUrlStrategy",
                            ajoUrlStrategyDomains,
                            attribioConfig.ShouldUseSubdomains.Value,
                            attribioConfig.IsDataResidency.Value);
                    }
                }

                // check if custom store info has been set
                if (attribioConfig.StoreInfo != null)
                {
                    if (attribioConfig.StoreInfo.StoreName != null)
                    {
                        using (AndroidJavaObject ajoAttribioStoreInfo =
                            new AndroidJavaObject("com.attribio.sdk.AttribioStoreInfo", attribioConfig.StoreInfo.StoreName))
                        {
                            if (attribioConfig.StoreInfo.StoreAppId != null)
                            {
                                ajoAttribioStoreInfo.Call("setStoreAppId", attribioConfig.StoreInfo.StoreAppId);
                            }
                            ajoAttribioConfig.Call("setStoreInfo", ajoAttribioStoreInfo);
                        }
                    }
                }

                // check attribution changed delagate
                if (attribioConfig.AttributionChangedDelegate != null)
                {
                    onAttributionChangedListener = new AttributionChangedListener(attribioConfig.AttributionChangedDelegate);
                    ajoAttribioConfig.Call("setOnAttributionChangedListener", onAttributionChangedListener);
                }

                // check event success delegate
                if (attribioConfig.EventSuccessDelegate != null)
                {
                    onEventTrackingSucceededListener = new EventTrackingSucceededListener(attribioConfig.EventSuccessDelegate);
                    ajoAttribioConfig.Call("setOnEventTrackingSucceededListener", onEventTrackingSucceededListener);
                }

                // check event failure delagate
                if (attribioConfig.EventFailureDelegate != null)
                {
                    onEventTrackingFailedListener = new EventTrackingFailedListener(attribioConfig.EventFailureDelegate);
                    ajoAttribioConfig.Call("setOnEventTrackingFailedListener", onEventTrackingFailedListener);
                }

                // check session success delegate
                if (attribioConfig.SessionSuccessDelegate != null)
                {
                    onSessionTrackingSucceededListener = new SessionTrackingSucceededListener(attribioConfig.SessionSuccessDelegate);
                    ajoAttribioConfig.Call("setOnSessionTrackingSucceededListener", onSessionTrackingSucceededListener);
                }

                // check session failure delegate
                if (attribioConfig.SessionFailureDelegate != null)
                {
                    onSessionTrackingFailedListener = new SessionTrackingFailedListener(attribioConfig.SessionFailureDelegate);
                    ajoAttribioConfig.Call("setOnSessionTrackingFailedListener", onSessionTrackingFailedListener);
                }

                // check deferred deeplink delegate
                if (attribioConfig.DeferredDeeplinkDelegate != null)
                {
                    onDeferredDeeplinkListener = new DeferredDeeplinkListener(attribioConfig.DeferredDeeplinkDelegate);
                    ajoAttribioConfig.Call("setOnDeferredDeeplinkResponseListener", onDeferredDeeplinkListener);
                }

                // check remote trigger delegate
                if (attribioConfig.RemoteTriggerDelegate != null)
                {
                    onRemoteTriggerListener = new RemoteTriggerListener(attribioConfig.RemoteTriggerDelegate);
                    ajoAttribioConfig.Call("setOnRemoteTriggerListener", onRemoteTriggerListener);
                }

                // check third party sharing settings changed delegate
                if (attribioConfig.ThirdPartySharingSettingsChangedDelegate != null)
                {
                    onThirdPartySharingSettingsChangedListener =
                        new ThirdPartySharingSettingsChangedListener(attribioConfig.ThirdPartySharingSettingsChangedDelegate);
                    ajoAttribioConfig.Call("setOnThirdPartySharingSettingsChangedListener", onThirdPartySharingSettingsChangedListener);
                }

                // initialise and start the SDK
                ajcAttribio.CallStatic("initSdk", ajoAttribioConfig);
            }
        }

        public static void TrackPageView(string pageName)
        {
            ajcAttribio.CallStatic("trackPageView", pageName);
        }

        public static void TrackCustomEvent(string eventId)
        {
            ajcAttribio.CallStatic("trackCustomEvent", eventId);
        }

        public static void TrackAnalyticsEvent(string tagId, Dictionary<string, string> fields)
        {
            using (var eventFields = new AndroidJavaObject("java.util.HashMap"))
            {
                if (fields != null)
                {
                    foreach (var field in fields)
                    {
                        using (var key = new AndroidJavaObject("java.lang.String", field.Key))
                        using (var value = field.Value == null ? null : new AndroidJavaObject("java.lang.String", field.Value))
                        using (eventFields.Call<AndroidJavaObject>("put", key, value))
                        {
                        }
                    }
                }

                ajcAttribio.CallStatic("trackAnalyticsEvent", tagId, eventFields);
            }
        }

        public static void ResolveLinkWithUrl(string url, string[] urlSuffixes, Action<string> callback)
        {
            using (var linkResolution = new AndroidJavaClass("com.attribio.sdk.AttribioLinkResolution"))
            {
                linkResolution.CallStatic("resolveLink", url, urlSuffixes, new LinkResolutionCallback(callback));
            }
        }

        [Preserve]
        private class LinkResolutionCallback : AndroidJavaProxy
        {
            private readonly Action<string> callback;

            public LinkResolutionCallback(Action<string> callback)
                : base("com.attribio.sdk.AttribioLinkResolution$AttribioLinkResolutionCallback")
            {
                this.callback = callback;
            }

            [Preserve]
            public void resolvedLinkCallback(AndroidJavaObject link)
            {
                using (link)
                {
                    string url = link?.Call<string>("toString");
                    AttribioThreadDispatcher.RunOnMainThread(() => callback?.Invoke(url));
                }
            }
        }

        public static void Enable()
        {
            ajcAttribio.CallStatic("enable");
        }

        public static void Disable()
        {
            ajcAttribio.CallStatic("disable");
        }

        public static void SwitchToOfflineMode()
        {
            ajcAttribio.CallStatic("switchToOfflineMode");
        }

        public static void SwitchBackToOnlineMode()
        {
            ajcAttribio.CallStatic("switchBackToOnlineMode");
        }

        public static void GdprForgetMe()
        {
            ajcAttribio.CallStatic("gdprForgetMe", ajoCurrentActivity);
        }

        public static void ProcessDeeplink(AttribioDeeplink deeplink)
        {
            using (AndroidJavaClass ajcUri = new AndroidJavaClass("android.net.Uri"))
            using (AndroidJavaObject ajoUri = ajcUri.CallStatic<AndroidJavaObject>("parse", deeplink.Deeplink))
            using (AndroidJavaObject ajoAttribioDeeplink = new AndroidJavaObject("com.attribio.sdk.AttribioDeeplink", ajoUri))
            {
                if (deeplink.Referrer != null)
                {
                    using (AndroidJavaObject ajoReferrer = ajcUri.CallStatic<AndroidJavaObject>("parse", deeplink.Referrer))
                    {
                        ajoAttribioDeeplink.Call("setReferrer", ajoReferrer);
                    }
                }

                ajcAttribio.CallStatic("processDeeplink", ajoAttribioDeeplink, ajoCurrentActivity);
            }
        }

        public static void IsEnabled(Action<bool> onIsEnabled)
        {
            IsEnabledListener isEnabledProxy = new IsEnabledListener(onIsEnabled);
            ajcAttribio.CallStatic("isEnabled", ajoCurrentActivity, isEnabledProxy);
        }

        public static void GetAdid(Action<string> onAdidRead)
        {
            AdidReadListener onAdidReadProxy = new AdidReadListener(onAdidRead);
            ajcAttribio.CallStatic("getAdid", onAdidReadProxy);
        }

        public static void GetAdidWithTimeout(int timeoutInMilliseconds, Action<string> onAdidRead)
        {
            AdidReadListener onAdidReadProxy = new AdidReadListener(onAdidRead);
            ajcAttribio.CallStatic("getAdidWithTimeout", ajoCurrentActivity, (long)timeoutInMilliseconds, onAdidReadProxy);
        }

        public static void GetAttribution(Action<AttribioAttribution> onAttributionRead)
        {
            AttributionReadListener onAttributionReadProxy = new AttributionReadListener(onAttributionRead);
            ajcAttribio.CallStatic("getAttribution", onAttributionReadProxy);
        }

        public static void GetAttributionWithTimeout(int timeoutInMilliseconds, Action<AttribioAttribution> onAttributionRead)
        {
            AttributionReadListener onAttributionReadProxy = new AttributionReadListener(onAttributionRead);
            ajcAttribio.CallStatic("getAttributionWithTimeout", ajoCurrentActivity, (long)timeoutInMilliseconds, onAttributionReadProxy);
        }

        public static void GetSdkVersion(Action<string> onSdkVersionRead)
        {
            SdkVersionReadListener onSdkVersionReadProxy = new SdkVersionReadListener(onSdkVersionRead, sdkPrefix);
            ajcAttribio.CallStatic("getSdkVersion", onSdkVersionReadProxy);
        }

        public static void GetLastDeeplink(Action<string> onLastDeeplinkRead)
        {
            LastDeeplinkListener onLastDeeplinkReadProxy = new LastDeeplinkListener(onLastDeeplinkRead);
            ajcAttribio.CallStatic("getLastDeeplink", ajoCurrentActivity, onLastDeeplinkReadProxy);
        }

        public static void GetThirdPartySharingSettingsWithTimeout(
            int timeoutInMilliseconds,
            Action<AttribioThirdPartySharingResult> onThirdPartySharingSettingsRead)
        {
            ThirdPartySharingSettingsReadListener onThirdPartySharingSettingsReadProxy =
                new ThirdPartySharingSettingsReadListener(onThirdPartySharingSettingsRead);
            ajcAttribio.CallStatic("getThirdPartySharingSettingsWithTimeout", ajoCurrentActivity, (long)timeoutInMilliseconds, onThirdPartySharingSettingsReadProxy);
        }

        public static void EndFirstSessionDelay()
        {
            ajcAttribio.CallStatic("endFirstSessionDelay");
        }

        public static void EnableCoppaComplianceInDelay()
        {
            ajcAttribio.CallStatic("enableCoppaComplianceInDelay");
        }

        public static void DisableCoppaComplianceInDelay()
        {
            ajcAttribio.CallStatic("disableCoppaComplianceInDelay");
        }

        public static void SetExternalDeviceIdInDelay(string externalDeviceId)
        {
            ajcAttribio.CallStatic("setExternalDeviceIdInDelay", externalDeviceId);
        }

        // android specific methods
        public static void GetGoogleAdId(Action<string> onDeviceIdsRead)
        {
            GoogleAdIdReadListener onDeviceIdsReadProxy = new GoogleAdIdReadListener(onDeviceIdsRead);
            ajcAttribio.CallStatic("getGoogleAdId", ajoCurrentActivity, onDeviceIdsReadProxy);
        }

        public static void GetAmazonAdId(Action<string> onAmazonAdIdRead)
        {
            AmazonAdIdReadListener onAmazonAdIdReadProxy = new AmazonAdIdReadListener(onAmazonAdIdRead);
            ajcAttribio.CallStatic("getAmazonAdId", ajoCurrentActivity, onAmazonAdIdReadProxy);
        }

        public static void ProcessAndResolveDeeplink(AttribioDeeplink deeplink, Action<string> resolvedLinkCallback)
        {
            onDeeplinkResolvedListener = new DeeplinkResolutionListener(resolvedLinkCallback);
            using (AndroidJavaClass ajcUri = new AndroidJavaClass("android.net.Uri"))
            using (AndroidJavaObject ajoUri = ajcUri.CallStatic<AndroidJavaObject>("parse", deeplink.Deeplink))
            using (AndroidJavaObject ajoAttribioDeeplink = new AndroidJavaObject("com.attribio.sdk.AttribioDeeplink", ajoUri))
            {
                if (deeplink.Referrer != null)
                {
                    using (AndroidJavaObject ajoReferrer = ajcUri.CallStatic<AndroidJavaObject>("parse", deeplink.Referrer))
                    {
                        ajoAttribioDeeplink.Call("setReferrer", ajoReferrer);
                    }
                }

                ajcAttribio.CallStatic(
                    "processAndResolveDeeplink",
                    ajoAttribioDeeplink,
                    ajoCurrentActivity,
                    onDeeplinkResolvedListener);
            }
        }

        public static void EnablePlayStoreKidsComplianceInDelay()
        {
            ajcAttribio.CallStatic("enablePlayStoreKidsComplianceInDelay");
        }

        public static void DisablePlayStoreKidsComplianceInDelay()
        {
            ajcAttribio.CallStatic("disablePlayStoreKidsComplianceInDelay");
        }

        // private & helper classes
        [Preserve]
        private class AttributionChangedListener : AndroidJavaProxy
        {
            private Action<AttribioAttribution> callback;

            public AttributionChangedListener(Action<AttribioAttribution> pCallback)
                : base("com.attribio.sdk.OnAttributionChangedListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onAttributionChanged(AttribioAttribution attribution);
            [Preserve]
            public void onAttributionChanged(AndroidJavaObject ajoAttribution)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        if (ajoAttribution == null)
                        {
                            if (callback != null)
                            {
                                callback.Invoke(null);
                            }
                            return;
                        }

                        AttribioAttribution attribioAttribution = new AttribioAttribution
                        {
                            TrackerName = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyTrackerName)),
                            TrackerToken = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyTrackerToken)),
                            Network = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyNetwork)),
                            Campaign = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCampaign)),
                            Adgroup = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyAdgroup)),
                            Creative = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCreative)),
                            ClickLabel = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyClickLabel)),
                            CostType = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCostType)),
                            CostCurrency = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCostCurrency)),
                            FbInstallReferrer = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyFbInstallReferrer))
                        };

                        using (AndroidJavaObject ajoCostAmount = ajoAttribution.Get<AndroidJavaObject>(AttribioUtils.KeyCostAmount))
                        {
                            attribioAttribution.CostAmount = ajoCostAmount != null ? ajoCostAmount.Call<double>("doubleValue") : (double?)null;
                        }

                        string jsonResponse = ajoAttribution.Get<string>(AttribioUtils.KeyJsonResponse);
                        if (jsonResponse != null) {
                            var jsonResponseNode = JSON.Parse(jsonResponse);
                            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
                            {
                                attribioAttribution.JsonResponse = new Dictionary<string, object>();
                                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, attribioAttribution.JsonResponse);
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(attribioAttribution);
                        }
                    }
                    catch (Exception)
                    {
                        // JSON response reading failed
                    }
                });
            }
        }

        [Preserve]
        private class DeferredDeeplinkListener : AndroidJavaProxy
        {
            private Action<string> callback;

            public DeferredDeeplinkListener(Action<string> pCallback)
                : base("com.attribio.sdk.OnDeferredDeeplinkResponseListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // boolean launchReceivedDeeplink(Uri deeplink);
            public bool launchReceivedDeeplink(AndroidJavaObject deeplink)
            {
                if (this.callback == null)
                {
                    return isDeferredDeeplinkOpeningEnabled;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    string strDeeplink = deeplink != null ? deeplink.Call<string>("toString") : null;
                    if (callback != null)
                    {
                        callback.Invoke(strDeeplink);
                    }
                });

                return isDeferredDeeplinkOpeningEnabled;
            }
        }

        [Preserve]
        private class EventTrackingSucceededListener : AndroidJavaProxy
        {
            private Action<AttribioEventSuccess> callback;

            public EventTrackingSucceededListener(Action<AttribioEventSuccess> pCallback) : base("com.attribio.sdk.OnEventTrackingSucceededListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onEventTrackingSucceeded(AttribioEventSuccess eventSuccessResponseData);
            [Preserve]
            public void onEventTrackingSucceeded(AndroidJavaObject eventSuccessData)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        AttribioEventSuccess attribioEventSuccess = new AttribioEventSuccess
                        {
                            Adid = AttribioUtils.GetValueOrEmptyToNull(eventSuccessData.Get<string>(AttribioUtils.KeyAdid)),
                            Message = AttribioUtils.GetValueOrEmptyToNull(eventSuccessData.Get<string>(AttribioUtils.KeyMessage)),
                            Timestamp = AttribioUtils.GetValueOrEmptyToNull(eventSuccessData.Get<string>(AttribioUtils.KeyTimestamp)),
                            EventToken = AttribioUtils.GetValueOrEmptyToNull(eventSuccessData.Get<string>(AttribioUtils.KeyEventToken)),
                            CallbackId = AttribioUtils.GetValueOrEmptyToNull(eventSuccessData.Get<string>(AttribioUtils.KeyCallbackId))
                        };

                        using (AndroidJavaObject ajoJsonResponse = eventSuccessData.Get<AndroidJavaObject>(AttribioUtils.KeyJsonResponse))
                        {
                            if (ajoJsonResponse != null)
                            {
                                string jsonResponseString = ajoJsonResponse.Call<string>("toString");
                                attribioEventSuccess.BuildJsonResponseFromString(jsonResponseString);
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(attribioEventSuccess);
                        }
                    }
                    catch (Exception)
                    {
                        // JSON response reading failed
                        // native Android SDK should send empty JSON object if none available as of v4.12.5
                        // native Android SDK added special logic to send Unity friendly values as of v4.15.0
                    }
                });
            }
        }

        [Preserve]
        private class RemoteTriggerListener : AndroidJavaProxy
        {
            private Action<AttribioRemoteTrigger> callback;

            public RemoteTriggerListener(Action<AttribioRemoteTrigger> pCallback)
                : base("com.attribio.sdk.OnRemoteTriggerListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onRemoteTrigger(AttribioRemoteTrigger remoteTrigger);
            [Preserve]
            public void onRemoteTrigger(AndroidJavaObject remoteTrigger)
            {
                if (this.callback == null || remoteTrigger == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        string label = remoteTrigger.Call<string>("getLabel");
                        string payload = "{}";

                        using (AndroidJavaObject ajoPayload = remoteTrigger.Call<AndroidJavaObject>("getPayload"))
                        {
                            if (ajoPayload != null)
                            {
                                payload = ajoPayload.Call<string>("toString");
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(new AttribioRemoteTrigger(label, payload));
                        }
                    }
                    catch (Exception)
                    {
                        // remote trigger parsing failed
                    }
                });
            }
        }

        [Preserve]
        private class EventTrackingFailedListener : AndroidJavaProxy
        {
            private Action<AttribioEventFailure> callback;

            public EventTrackingFailedListener(Action<AttribioEventFailure> pCallback) : base("com.attribio.sdk.OnEventTrackingFailedListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onEventTrackingFailed(AttribioEventFailure eventFailureResponseData);
            [Preserve]
            public void onEventTrackingFailed(AndroidJavaObject eventFailureData)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        AttribioEventFailure attribioEventFailure = new AttribioEventFailure
                        {
                            Adid = AttribioUtils.GetValueOrEmptyToNull(eventFailureData.Get<string>(AttribioUtils.KeyAdid)),
                            Message = AttribioUtils.GetValueOrEmptyToNull(eventFailureData.Get<string>(AttribioUtils.KeyMessage)),
                            Timestamp = AttribioUtils.GetValueOrEmptyToNull(eventFailureData.Get<string>(AttribioUtils.KeyTimestamp)),
                            EventToken = AttribioUtils.GetValueOrEmptyToNull(eventFailureData.Get<string>(AttribioUtils.KeyEventToken)),
                            CallbackId = AttribioUtils.GetValueOrEmptyToNull(eventFailureData.Get<string>(AttribioUtils.KeyCallbackId)),
                            WillRetry = eventFailureData.Get<bool>(AttribioUtils.KeyWillRetry)
                        };

                        using (AndroidJavaObject ajoJsonResponse = eventFailureData.Get<AndroidJavaObject>(AttribioUtils.KeyJsonResponse))
                        {
                            if (ajoJsonResponse != null)
                            {
                                string jsonResponseString = ajoJsonResponse.Call<string>("toString");
                                attribioEventFailure.BuildJsonResponseFromString(jsonResponseString);
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(attribioEventFailure);
                        }
                    }
                    catch (Exception)
                    {
                        // JSON response reading failed.
                        // native Android SDK should send empty JSON object if none available as of v4.12.5
                        // native Android SDK added special logic to send Unity friendly values as of v4.15.0
                    }
                });
            }
        }

        [Preserve]
        private class SessionTrackingSucceededListener : AndroidJavaProxy
        {
            private Action<AttribioSessionSuccess> callback;

            public SessionTrackingSucceededListener(Action<AttribioSessionSuccess> pCallback)
                : base("com.attribio.sdk.OnSessionTrackingSucceededListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onSessionTrackingSucceeded(AttribioSessionSuccess sessionSuccessResponseData);
            [Preserve]
            public void onSessionTrackingSucceeded(AndroidJavaObject sessionSuccessData)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        AttribioSessionSuccess attribioSessionSuccess = new AttribioSessionSuccess
                        {
                            Adid = AttribioUtils.GetValueOrEmptyToNull(sessionSuccessData.Get<string>(AttribioUtils.KeyAdid)),
                            Message = AttribioUtils.GetValueOrEmptyToNull(sessionSuccessData.Get<string>(AttribioUtils.KeyMessage)),
                            Timestamp = AttribioUtils.GetValueOrEmptyToNull(sessionSuccessData.Get<string>(AttribioUtils.KeyTimestamp))
                        };

                        using (AndroidJavaObject ajoJsonResponse = sessionSuccessData.Get<AndroidJavaObject>(AttribioUtils.KeyJsonResponse))
                        {
                            if (ajoJsonResponse != null)
                            {
                                string jsonResponseString = ajoJsonResponse.Call<string>("toString");
                                attribioSessionSuccess.BuildJsonResponseFromString(jsonResponseString);
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(attribioSessionSuccess);
                        }
                    }
                    catch (Exception)
                    {
                        // JSON response reading failed
                        // native Android SDK should send empty JSON object if none available as of v4.12.5
                        // native Android SDK added special logic to send Unity friendly values as of v4.15.0
                    }
                });
            }
        }

        [Preserve]
        private class SessionTrackingFailedListener : AndroidJavaProxy
        {
            private Action<AttribioSessionFailure> callback;

            public SessionTrackingFailedListener(Action<AttribioSessionFailure> pCallback)
                : base("com.attribio.sdk.OnSessionTrackingFailedListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onSessionTrackingFailed(AttribioSessionFailure failureResponseData);
            [Preserve]
            public void onSessionTrackingFailed(AndroidJavaObject sessionFailureData)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        AttribioSessionFailure attribioSessionFailure = new AttribioSessionFailure
                        {
                            Adid = AttribioUtils.GetValueOrEmptyToNull(sessionFailureData.Get<string>(AttribioUtils.KeyAdid)),
                            Message = AttribioUtils.GetValueOrEmptyToNull(sessionFailureData.Get<string>(AttribioUtils.KeyMessage)),
                            Timestamp = AttribioUtils.GetValueOrEmptyToNull(sessionFailureData.Get<string>(AttribioUtils.KeyTimestamp)),
                            WillRetry = sessionFailureData.Get<bool>(AttribioUtils.KeyWillRetry)
                        };

                        using (AndroidJavaObject ajoJsonResponse = sessionFailureData.Get<AndroidJavaObject>(AttribioUtils.KeyJsonResponse))
                        {
                            if (ajoJsonResponse != null)
                            {
                                string jsonResponseString = ajoJsonResponse.Call<string>("toString");
                                attribioSessionFailure.BuildJsonResponseFromString(jsonResponseString);
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(attribioSessionFailure);
                        }
                    }
                    catch (Exception)
                    {
                        // JSON response reading failed
                        // native Android SDK should send empty JSON object if none available as of v4.12.5
                        // native Android SDK added special logic to send Unity friendly values as of v4.15.0
                    }
                });
            }
        }

        [Preserve]
        private class GoogleAdIdReadListener : AndroidJavaProxy
        {
            private Action<string> callback;

            public GoogleAdIdReadListener(Action<string> pCallback)
                : base("com.attribio.sdk.OnGoogleAdIdReadListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onGoogleAdIdRead(String googleAdId);
            [Preserve]
            public void onGoogleAdIdRead(string adid)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(adid);
                    }
                });
            }
        }

        [Preserve]
        private class DeeplinkResolutionListener : AndroidJavaProxy
        {
            private Action<string> callback;

            public DeeplinkResolutionListener(Action<string> pCallback)
                : base("com.attribio.sdk.OnDeeplinkResolvedListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onDeeplinkResolved(String resolvedLink);
            [Preserve]
            public void onDeeplinkResolved(string resolvedLink)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(resolvedLink);
                    }
                });
            }
        }

        [Preserve]
        private class AdidReadListener : AndroidJavaProxy
        {
            private Action<string> callback;

            public AdidReadListener(Action<string> pCallback)
                : base("com.attribio.sdk.OnAdidReadListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onAdidRead(String adid);
            [Preserve]
            public void onAdidRead(string adid)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(adid);
                    }
                });
            }
        }

        [Preserve]
        private class AttributionReadListener : AndroidJavaProxy
        {
            private Action<AttribioAttribution> callback;

            public AttributionReadListener(Action<AttribioAttribution> pCallback)
                : base("com.attribio.sdk.OnAttributionReadListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onAttributionRead(AttribioAttribution attribution);
            [Preserve]
            public void onAttributionRead(AndroidJavaObject ajoAttribution)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        if (ajoAttribution == null)
                        {
                            if (callback != null)
                            {
                                callback.Invoke(null);
                            }
                            return;
                        }

                        AttribioAttribution attribioAttribution = new AttribioAttribution
                        {
                            TrackerName = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyTrackerName)),
                            TrackerToken = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyTrackerToken)),
                            Network = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyNetwork)),
                            Campaign = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCampaign)),
                            Adgroup = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyAdgroup)),
                            Creative = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCreative)),
                            ClickLabel = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyClickLabel)),
                            CostType = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCostType)),
                            CostCurrency = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyCostCurrency)),
                            FbInstallReferrer = AttribioUtils.GetValueOrEmptyToNull(ajoAttribution.Get<string>(AttribioUtils.KeyFbInstallReferrer))
                        };

                        using (AndroidJavaObject ajoCostAmount = ajoAttribution.Get<AndroidJavaObject>(AttribioUtils.KeyCostAmount))
                        {
                            attribioAttribution.CostAmount = ajoCostAmount != null ? ajoCostAmount.Call<double>("doubleValue") : (double?)null;
                        }

                        string jsonResponse = ajoAttribution.Get<string>(AttribioUtils.KeyJsonResponse);
                        if (jsonResponse != null) {
                            var jsonResponseNode = JSON.Parse(jsonResponse);
                            if (jsonResponseNode != null && jsonResponseNode.AsObject != null)
                            {
                                attribioAttribution.JsonResponse = new Dictionary<string, object>();
                                AttribioUtils.WriteJsonResponseDictionary(jsonResponseNode.AsObject, attribioAttribution.JsonResponse);
                            }
                        }

                        if (callback != null)
                        {
                            callback.Invoke(attribioAttribution);
                        }
                    }
                    catch (Exception)
                    {
                        // JSON response reading failed
                    }
                });
            }
        }

        [Preserve]
        private class AmazonAdIdReadListener : AndroidJavaProxy
        {
            private Action<string> callback;

            public AmazonAdIdReadListener(Action<string> pCallback)
                : base("com.attribio.sdk.OnAmazonAdIdReadListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onAmazonAdIdRead(String amazonAdId);
            [Preserve]
            public void onAmazonAdIdRead(string amazonAdId)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(amazonAdId);
                    }
                });
            }
        }

        [Preserve]
        private class SdkVersionReadListener : AndroidJavaProxy
        {
            private Action<string> callback;
            private string sdkPrefix;

            public SdkVersionReadListener(Action<string> pCallback, string sdkPrefix)
                : base("com.attribio.sdk.OnSdkVersionReadListener")
            {
                this.callback = pCallback;
                this.sdkPrefix = sdkPrefix;
            }

            // native method:
            // void onSdkVersionRead(String sdkVersion);
            [Preserve]
            public void onSdkVersionRead(string sdkVersion)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(this.sdkPrefix + "@" + sdkVersion);
                    }
                });
            }
        }

        [Preserve]
        private class IsEnabledListener : AndroidJavaProxy
        {
            private Action<bool> callback;

            public IsEnabledListener(Action<bool> pCallback)
                : base("com.attribio.sdk.OnIsEnabledListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onIsEnabledRead(boolean isEnabled);
            [Preserve]
            public void onIsEnabledRead(bool isEnabled)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(isEnabled);
                    }
                });
            }
        }

        [Preserve]
        private class LastDeeplinkListener : AndroidJavaProxy
        {
            private Action<string> callback;

            public LastDeeplinkListener(Action<string> pCallback)
                : base("com.attribio.sdk.OnLastDeeplinkReadListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onLastDeeplinkRead(Uri deeplink);
            [Preserve]
            public void onLastDeeplinkRead(AndroidJavaObject ajoLastDeeplink)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    string deeplink = ajoLastDeeplink != null ? ajoLastDeeplink.Call<string>("toString") : null;
                    if (callback != null)
                    {
                        callback.Invoke(deeplink);
                    }
                });
            }
        }

        [Preserve]
        private class ThirdPartySharingSettingsChangedListener : AndroidJavaProxy
        {
            private Action<AttribioThirdPartySharingResult> callback;

            public ThirdPartySharingSettingsChangedListener(Action<AttribioThirdPartySharingResult> pCallback)
                : base("com.attribio.sdk.OnThirdPartySharingSettingsChangedListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onThirdPartySharingSettingsChanged(AttribioThirdPartySharingResult attribioThirdPartySharingResult);
            [Preserve]
            public void onThirdPartySharingSettingsChanged(AndroidJavaObject ajoThirdPartySharingResult)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        if (ajoThirdPartySharingResult == null)
                        {
                            if (callback != null)
                            {
                                callback.Invoke(null);
                            }
                            return;
                        }

                        string thirdPartySharingSettingsJson =
                            ajoThirdPartySharingResult.Call<string>("getThirdPartySharingSettingsJson");

                        if (callback != null)
                        {
                            callback.Invoke(new AttribioThirdPartySharingResult(thirdPartySharingSettingsJson));
                        }
                    }
                    catch (Exception)
                    {
                        // third party sharing settings reading failed
                    }
                });
            }
        }

        [Preserve]
        private class ThirdPartySharingSettingsReadListener : AndroidJavaProxy
        {
            private Action<AttribioThirdPartySharingResult> callback;

            public ThirdPartySharingSettingsReadListener(Action<AttribioThirdPartySharingResult> pCallback)
                : base("com.attribio.sdk.OnThirdPartySharingSettingsReadListener")
            {
                this.callback = pCallback;
            }

            // native method:
            // void onThirdPartySharingSettingsRead(AttribioThirdPartySharingResult attribioThirdPartySharingResult);
            [Preserve]
            public void onThirdPartySharingSettingsRead(AndroidJavaObject ajoThirdPartySharingResult)
            {
                if (this.callback == null)
                {
                    return;
                }

                AttribioThreadDispatcher.RunOnMainThread(() =>
                {
                    try
                    {
                        if (ajoThirdPartySharingResult == null)
                        {
                            if (callback != null)
                            {
                                callback.Invoke(null);
                            }
                            return;
                        }

                        string thirdPartySharingSettingsJson =
                            ajoThirdPartySharingResult.Call<string>("getThirdPartySharingSettingsJson");

                        if (callback != null)
                        {
                            callback.Invoke(new AttribioThirdPartySharingResult(thirdPartySharingSettingsJson));
                        }
                    }
                    catch (Exception)
                    {
                        // third party sharing settings reading failed
                    }
                });
            }
        }
    }
#endif
}
