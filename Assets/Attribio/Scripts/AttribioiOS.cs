using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace AttribioSdk
{
#if UNITY_IOS
#if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
#endif
    internal static class AttribioiOS
    {
        private const string sdkPrefix = "unity1.0.0";

        // app callbacks as method parameters
        private static List<Action<bool>> appIsEnabledGetterCallbacks;
        private static List<Action<AttribioAttribution>> appAttributionGetterCallbacks;
        private static List<Action<AttribioThirdPartySharingResult>> appThirdPartySharingGetterCallbacks;
        private static List<Action<string>> appAdidGetterCallbacks;
        private static List<Action<string>> appIdfaGetterCallbacks;
        private static List<Action<string>> appIdfvGetterCallbacks;
        private static List<Action<string>> appLastDeeplinkGetterCallbacks;
        private static List<Action<string>> appSdkVersionGetterCallbacks;
        private static List<Action<int>> appAttCallbacks;
        private static readonly Dictionary<int, Action<string>> deeplinkCallbacks = new Dictionary<int, Action<string>>();
        private static int nextDeeplinkRequestId;
        private static Action<string> appSkanErrorCallback;

        // app callbacks as subscriptions
        private static Action<AttribioAttribution> appAttributionCallback;
        private static Action<AttribioSessionSuccess> appSessionSuccessCallback;
        private static Action<AttribioSessionFailure> appSessionFailureCallback;
        private static Action<AttribioEventSuccess> appEventSuccessCallback;
        private static Action<AttribioEventFailure> appEventFailureCallback;
        private static Action<string> appDeferredDeeplinkCallback;
        private static Action<AttribioRemoteTrigger> appRemoteTriggerCallback;
        private static Action<Dictionary<string, string>> appSkanUpdatedCallback;
        private static Action<AttribioThirdPartySharingResult> appThirdPartySharingSettingsChangedCallback;

        // extenral C methods
        private delegate void AttribioDelegateAttributionCallback(string attribution);
        private delegate void AttribioDelegateSessionSuccessCallback(string sessionSuccess);
        private delegate void AttribioDelegateSessionFailureCallback(string sessionFailure);
        private delegate void AttribioDelegateEventSuccessCallback(string eventSuccess);
        private delegate void AttribioDelegateEventFailureCallback(string eventFailure);
        private delegate void AttribioDelegateDeferredDeeplinkCallback(string callback);
        private delegate void AttribioDelegateRemoteTriggerCallback(string callback);
        private delegate void AttribioDelegateSkanUpdatedCallback(string callback);
        private delegate void AttribioDelegateThirdPartySharingSettingsChangedCallback(string thirdPartySharingSettings);

        [DllImport("__Internal")]
        private static extern void _AttribioInitSdk(
            string appId,
            string environment,
            string sdkPrefix,
            string defaultTracker,
            string externalDeviceId,
            string jsonUrlStrategyDomains,
            string storeName,
            string storeAppId,
            int allowSuppressLogLevel,
            int logLevel,
            int attConsentWaitingInterval,
            int eventDeduplicationIdsMaxSize,
            int shouldUseSubdomains,
            int isCoppaComplianceEnabled,
            int isDataResidency,
            int isSendingInBackgroundEnabled,
            int isAdServicesEnabled,
            int isIdfaReadingEnabled,
            int isIdfvReadingEnabled,
            int isSkanAttributionEnabled,
            int isLinkMeEnabled,
            int isCostDataInAttributionEnabled,
            int isDeviceIdsReadingOnceEnabled,
            int isAppTrackingTransparencyUsageEnabled,
            int isFirstSessionDelayEnabled,
            int isDeferredDeeplinkOpeningEnabled,
            int isFbIdReadingEnabled,
            int isDeviceIdsReadingEnabled,
            AttribioDelegateAttributionCallback attributionCallback,
            AttribioDelegateEventSuccessCallback eventSuccessCallback,
            AttribioDelegateEventFailureCallback eventFailureCallback,
            AttribioDelegateSessionSuccessCallback sessionSuccessCallback,
            AttribioDelegateSessionFailureCallback sessionFailureCallback,
            AttribioDelegateDeferredDeeplinkCallback deferredDeeplinkCallback,
            AttribioDelegateRemoteTriggerCallback remoteTriggerCallback,
            AttribioDelegateSkanUpdatedCallback skanUpdatedCallback,
            AttribioDelegateThirdPartySharingSettingsChangedCallback thirdPartySharingSettingsChangedCallback);

        [DllImport("__Internal")]
        private static extern void _AttribioEnable();

        [DllImport("__Internal")]
        private static extern void _AttribioDisable();

        [DllImport("__Internal")]
        private static extern void _AttribioSwitchToOfflineMode();

        [DllImport("__Internal")]
        private static extern void _AttribioSwitchBackToOnlineMode();

        [DllImport("__Internal")]
        private static extern void _AttribioProcessDeeplink(string deeplink, string referrer);

        private delegate void AttribioDelegateResolvedDeeplinkCallback(string deeplink, int requestId);

        [DllImport("__Internal")]
        private static extern void _AttribioTrackPageView(string pageName);

        [DllImport("__Internal")]
        private static extern void _AttribioTrackCustomEvent(string eventId);

        [DllImport("__Internal")]
        private static extern void _AttribioResolveLinkWithUrl(
            string url,
            string jsonUrlSuffixes,
            int requestId,
            AttribioDelegateResolvedDeeplinkCallback callback);
        [DllImport("__Internal")]
        private static extern void _AttribioProcessAndResolveDeeplink(
            string deeplink,
            string referrer,
            int requestId,
            AttribioDelegateResolvedDeeplinkCallback callback);

        private delegate void AttribioDelegateIsEnabledGetter(bool isEnabed);
        [DllImport("__Internal")]
        private static extern void _AttribioIsEnabled(AttribioDelegateIsEnabledGetter callback);

        private delegate void AttribioDelegateAttributionGetter(string attribution);
        [DllImport("__Internal")]
        private static extern void _AttribioGetAttribution(AttribioDelegateAttributionGetter callback);

        private delegate void AttribioDelegateAttributionGetterWithTimeout(string attribution);
        [DllImport("__Internal")]
        private static extern void _AttribioGetAttributionWithTimeout(int timeoutInMilliseconds, AttribioDelegateAttributionGetterWithTimeout callback);

        private delegate void AttribioDelegateAdidGetter(string adid);
        [DllImport("__Internal")]
        private static extern void _AttribioGetAdid(AttribioDelegateAdidGetter callback);

        private delegate void AttribioDelegateAdidGetterWithTimeout(string adid);
        [DllImport("__Internal")]
        private static extern void _AttribioGetAdidWithTimeout(int timeoutInMilliseconds, AttribioDelegateAdidGetterWithTimeout callback);

        private delegate void AttribioDelegateIdfaGetter(string idfa);
        [DllImport("__Internal")]
        private static extern void _AttribioGetIdfa(AttribioDelegateIdfaGetter callback);

        private delegate void AttribioDelegateIdfvGetter(string idfv);
        [DllImport("__Internal")]
        private static extern void _AttribioGetIdfv(AttribioDelegateIdfvGetter callback);

        private delegate void AttribioDelegateLastDeeplinkGetter(string lastDeeplink);
        [DllImport("__Internal")]
        private static extern void _AttribioGetLastDeeplink(AttribioDelegateLastDeeplinkGetter callback);

        private delegate void AttribioDelegateSdkVersionGetter(string sdkVersion);
        [DllImport("__Internal")]
        private static extern void _AttribioGetSdkVersion(AttribioDelegateSdkVersionGetter callback);

        private delegate void AttribioDelegateThirdPartySharingGetter(string thirdPartySharingSettings);
        [DllImport("__Internal")]
        private static extern void _AttribioGetThirdPartySharingSettingsWithTimeout(int timeoutInMilliseconds, AttribioDelegateThirdPartySharingGetter callback);

        [DllImport("__Internal")]
        private static extern void _AttribioGdprForgetMe();

        private delegate void AttribioDelegateAttCallback(int status);
        [DllImport("__Internal")]
        private static extern void _AttribioRequestAppTrackingAuthorization(AttribioDelegateAttCallback callback);

        private delegate void AttribioDelegateSkanErrorCallback(string error);
        [DllImport("__Internal")]
        private static extern void _AttribioUpdateSkanConversionValue(
            int conversionValue,
            string coarseValue,
            int lockWindow,
            AttribioDelegateSkanErrorCallback callback);

        [DllImport("__Internal")]
        private static extern int _AttribioGetAppTrackingAuthorizationStatus();

        [DllImport("__Internal")]
        private static extern void _AttribioEndFirstSessionDelay();

        [DllImport("__Internal")]
        private static extern void _AttribioEnableCoppaComplianceInDelay();

        [DllImport("__Internal")]
        private static extern void _AttribioDisableCoppaComplianceInDelay();

        [DllImport("__Internal")]
        private static extern void _AttribioSetExternalDeviceIdInDelay(string externalDeviceId);

        // public API
        public AttribioiOS() {}

        public static void InitSdk(AttribioConfig attribioConfig)
        {
            string appId = attribioConfig.AppId != null ? attribioConfig.AppId : "YKT_INVALID";
            string environment = attribioConfig.Environment.ToLowercaseString();
            string defaultTracker = attribioConfig.DefaultTracker != null ? attribioConfig.DefaultTracker : "YKT_INVALID";
            string externalDeviceId = attribioConfig.ExternalDeviceId != null ? attribioConfig.ExternalDeviceId : "YKT_INVALID";
            string stringJsonUrlStrategyDomains = AttribioUtils.ConvertReadOnlyCollectionToJson(
                attribioConfig.UrlStrategyDomains != null ? attribioConfig.UrlStrategyDomains.AsReadOnly() : null);
            string storeName = "YKT_INVALID";
            string storeAppId = "YKT_INVALID";
            if (attribioConfig.StoreInfo != null)
            {
                storeName = attribioConfig.StoreInfo.StoreName != null ? attribioConfig.StoreInfo.StoreName : "YKT_INVALID";
                storeAppId = attribioConfig.StoreInfo.StoreAppId != null ? attribioConfig.StoreInfo.StoreAppId : "YKT_INVALID";
            }
            int attConsentWaitingInterval = AttribioUtils.ConvertInt(attribioConfig.AttConsentWaitingInterval);
            int eventDeduplicationIdsMaxSize = AttribioUtils.ConvertInt(attribioConfig.EventDeduplicationIdsMaxSize);
            int logLevel = AttribioUtils.ConvertLogLevel(attribioConfig.LogLevel);
            int isCoppaComplianceEnabled = AttribioUtils.ConvertBool(attribioConfig.IsCoppaComplianceEnabled);
            int isSendingInBackgroundEnabled = AttribioUtils.ConvertBool(attribioConfig.IsSendingInBackgroundEnabled);
            int isAdServicesEnabled = AttribioUtils.ConvertBool(attribioConfig.IsAdServicesEnabled);
            int isIdfaReadingEnabled = AttribioUtils.ConvertBool(attribioConfig.IsIdfaReadingEnabled);
            int isIdfvReadingEnabled = AttribioUtils.ConvertBool(attribioConfig.IsIdfvReadingEnabled);
            int isFbIdReadingEnabled = AttribioUtils.ConvertBool(attribioConfig.IsFbIdReadingEnabled);
            int isDeviceIdsReadingEnabled = AttribioUtils.ConvertBool(attribioConfig.IsDeviceIdsReadingEnabled);
            int allowSuppressLogLevel = AttribioUtils.ConvertBool(attribioConfig.AllowSuppressLogLevel);
            int isDeferredDeeplinkOpeningEnabled = AttribioUtils.ConvertBool(attribioConfig.IsDeferredDeeplinkOpeningEnabled);
            int isSkanAttributionEnabled = AttribioUtils.ConvertBool(attribioConfig.IsSkanAttributionEnabled);
            int isLinkMeEnabled = AttribioUtils.ConvertBool(attribioConfig.IsLinkMeEnabled);
            int isCostDataInAttributionEnabled = AttribioUtils.ConvertBool(attribioConfig.IsCostDataInAttributionEnabled);
            int isDeviceIdsReadingOnceEnabled = AttribioUtils.ConvertBool(attribioConfig.IsDeviceIdsReadingOnceEnabled);
            int isAppTrackingTransparencyUsageEnabled = AttribioUtils.ConvertBool(attribioConfig.IsAppTrackingTransparencyUsageEnabled);
            int isFirstSessionDelayEnabled = AttribioUtils.ConvertBool(attribioConfig.IsFirstSessionDelayEnabled);
            int shouldUseSubdomains = AttribioUtils.ConvertBool(attribioConfig.ShouldUseSubdomains);
            int isDataResidency = AttribioUtils.ConvertBool(attribioConfig.IsDataResidency);
            appAttributionCallback = attribioConfig.AttributionChangedDelegate;
            appThirdPartySharingSettingsChangedCallback = attribioConfig.ThirdPartySharingSettingsChangedDelegate;
            appEventSuccessCallback = attribioConfig.EventSuccessDelegate;
            appEventFailureCallback = attribioConfig.EventFailureDelegate;
            appSessionSuccessCallback = attribioConfig.SessionSuccessDelegate;
            appSessionFailureCallback = attribioConfig.SessionFailureDelegate;
            appDeferredDeeplinkCallback = attribioConfig.DeferredDeeplinkDelegate;
            appRemoteTriggerCallback = attribioConfig.RemoteTriggerDelegate;
            appSkanUpdatedCallback = attribioConfig.SkanUpdatedDelegate;

            _AttribioInitSdk(
                appId,
                environment,
                sdkPrefix,
                defaultTracker,
                externalDeviceId,
                stringJsonUrlStrategyDomains,
                storeName,
                storeAppId,
                allowSuppressLogLevel,
                logLevel,
                attConsentWaitingInterval,
                eventDeduplicationIdsMaxSize,
                shouldUseSubdomains,
                isCoppaComplianceEnabled,
                isDataResidency,
                isSendingInBackgroundEnabled,
                isAdServicesEnabled,
                isIdfaReadingEnabled,
                isIdfvReadingEnabled,
                isSkanAttributionEnabled,
                isLinkMeEnabled,
                isCostDataInAttributionEnabled,
                isDeviceIdsReadingOnceEnabled,
                isAppTrackingTransparencyUsageEnabled,
                isFirstSessionDelayEnabled,
                isDeferredDeeplinkOpeningEnabled,
                isFbIdReadingEnabled,
                isDeviceIdsReadingEnabled,
                AttributionCallbackMonoPInvoke,
                EventSuccessCallbackMonoPInvoke,
                EventFailureCallbackMonoPInvoke,
                SessionSuccessCallbackMonoPInvoke,
                SessionFailureCallbackMonoPInvoke,
                DeferredDeeplinkCallbackMonoPInvoke,
                RemoteTriggerCallbackMonoPInvoke,
                SkanUpdatedCallbackMonoPInvoke,
                ThirdPartySharingSettingsChangedCallbackMonoPInvoke);
        }

        public static void Enable()
        {
            _AttribioEnable();
        }

        public static void Disable()
        {
            _AttribioDisable();
        }

        public static void SwitchToOfflineMode()
        {
            _AttribioSwitchToOfflineMode();
        }

        public static void SwitchBackToOnlineMode()
        {
            _AttribioSwitchBackToOnlineMode();
        }

        public static void ProcessDeeplink(AttribioDeeplink attribioDeeplink)
        {
            _AttribioProcessDeeplink(attribioDeeplink.Deeplink, attribioDeeplink.Referrer);
        }

        public static void RequestAppTrackingAuthorization(Action<int> callback)
        {
            if (appAttCallbacks == null)
            {
                appAttCallbacks = new List<Action<int>>();
            }
            appAttCallbacks.Add(callback);
            _AttribioRequestAppTrackingAuthorization(AttCallbackMonoPInvoke);
        }

        public static void UpdateSkanConversionValue(
            int conversionValue,
            string coarseValue,
            bool lockedWindow,
            Action<string> callback)
        {
            appSkanErrorCallback = callback;
            _AttribioUpdateSkanConversionValue(
                conversionValue,
                coarseValue,
                AttribioUtils.ConvertBool(lockedWindow),
                SkanErrorCallbackMonoPInvoke);
        }

        // TODO: consider making async
        public static int GetAppTrackingAuthorizationStatus()
        {
            return _AttribioGetAppTrackingAuthorizationStatus();
        }

        public static void IsEnabled(Action<bool> callback)
        {
            if (appIsEnabledGetterCallbacks == null)
            {
                appIsEnabledGetterCallbacks = new List<Action<bool>>();
            }
            appIsEnabledGetterCallbacks.Add(callback);
            _AttribioIsEnabled(IsEnabledGetterMonoPInvoke);
        }

        public static void GetAttribution(Action<AttribioAttribution> callback)
        {
            if (appAttributionGetterCallbacks == null)
            {
                appAttributionGetterCallbacks = new List<Action<AttribioAttribution>>();
            }
            appAttributionGetterCallbacks.Add(callback);
            _AttribioGetAttribution(AttributionGetterMonoPInvoke);
        }

        public static void GetAttributionWithTimeout(int timeoutInMilliseconds, Action<AttribioAttribution> callback)
        {
            if (appAttributionGetterCallbacks == null)
            {
                appAttributionGetterCallbacks = new List<Action<AttribioAttribution>>();
            }
            appAttributionGetterCallbacks.Add(callback);
            _AttribioGetAttributionWithTimeout(timeoutInMilliseconds, AttributionGetterWithTimeoutMonoPInvoke);
        }

        public static void GetAdid(Action<string> callback)
        {
            if (appAdidGetterCallbacks == null)
            {
                appAdidGetterCallbacks = new List<Action<string>>();
            }
            appAdidGetterCallbacks.Add(callback);
            _AttribioGetAdid(AdidGetterMonoPInvoke);
        }

        public static void GetAdidWithTimeout(int timeoutInMilliseconds, Action<string> callback)
        {
            if (appAdidGetterCallbacks == null)
            {
                appAdidGetterCallbacks = new List<Action<string>>();
            }
            appAdidGetterCallbacks.Add(callback);
            _AttribioGetAdidWithTimeout(timeoutInMilliseconds, AdidGetterWithTimeoutMonoPInvoke);
        }

        public static void GetIdfa(Action<string> callback)
        {
            if (appIdfaGetterCallbacks == null)
            {
                appIdfaGetterCallbacks = new List<Action<string>>();
            }
            appIdfaGetterCallbacks.Add(callback);
            _AttribioGetIdfa(IdfaGetterMonoPInvoke);
        }

        public static void GetIdfv(Action<string> callback)
        {
            if (appIdfvGetterCallbacks == null)
            {
                appIdfvGetterCallbacks = new List<Action<string>>();
            }
            appIdfvGetterCallbacks.Add(callback);
            _AttribioGetIdfv(IdfvGetterMonoPInvoke);
        }

        public static void GetLastDeeplink(Action<string> callback)
        {
            if (appLastDeeplinkGetterCallbacks == null)
            {
                appLastDeeplinkGetterCallbacks = new List<Action<string>>();
            }
            appLastDeeplinkGetterCallbacks.Add(callback);
            _AttribioGetLastDeeplink(LastDeeplinkGetterMonoPInvoke);
        }

        public static void GetSdkVersion(Action<string> callback)
        {
            if (appSdkVersionGetterCallbacks == null)
            {
                appSdkVersionGetterCallbacks = new List<Action<string>>();
            }
            appSdkVersionGetterCallbacks.Add(callback);
            _AttribioGetSdkVersion(SdkVersionGetterMonoPInvoke);
        }

        public static void GetThirdPartySharingSettingsWithTimeout(
            int timeoutInMilliseconds,
            Action<AttribioThirdPartySharingResult> callback)
        {
            if (appThirdPartySharingGetterCallbacks == null)
            {
                appThirdPartySharingGetterCallbacks = new List<Action<AttribioThirdPartySharingResult>>();
            }
            appThirdPartySharingGetterCallbacks.Add(callback);
            _AttribioGetThirdPartySharingSettingsWithTimeout(timeoutInMilliseconds, ThirdPartySharingGetterMonoPInvoke);
        }

        public static void GdprForgetMe()
        {
            _AttribioGdprForgetMe();
        }

        public static void ProcessAndResolveDeeplink(AttribioDeeplink attribioDeeplink, Action<string> callback)
        {
            int requestId = RegisterDeeplinkCallback(callback);
            _AttribioProcessAndResolveDeeplink(
                attribioDeeplink.Deeplink, attribioDeeplink.Referrer, requestId, ResolvedDeeplinkCallbackMonoPInvoke);
        }

        public static void TrackPageView(string pageName)
        {
            _AttribioTrackPageView(pageName);
        }

        public static void TrackCustomEvent(string eventId)
        {
            _AttribioTrackCustomEvent(eventId);
        }

        public static void ResolveLinkWithUrl(string url, string[] urlSuffixes, Action<string> callback)
        {
            string jsonUrlSuffixes = urlSuffixes == null
                ? null
                : AttribioUtils.ConvertReadOnlyCollectionToJson(Array.AsReadOnly(urlSuffixes));
            int requestId = RegisterDeeplinkCallback(callback);
            _AttribioResolveLinkWithUrl(url, jsonUrlSuffixes, requestId, ResolvedDeeplinkCallbackMonoPInvoke);
        }

        private static int RegisterDeeplinkCallback(Action<string> callback)
        {
            int requestId = ++nextDeeplinkRequestId;
            deeplinkCallbacks.Add(requestId, callback);
            return requestId;
        }

        public static void EndFirstSessionDelay()
        {
            _AttribioEndFirstSessionDelay();
        }

        public static void EnableCoppaComplianceInDelay()
        {
            _AttribioEnableCoppaComplianceInDelay();
        }

        public static void DisableCoppaComplianceInDelay()
        {
            _AttribioDisableCoppaComplianceInDelay();
        }

        public static void SetExternalDeviceIdInDelay(string externalDeviceId)
        {
            _AttribioSetExternalDeviceIdInDelay(externalDeviceId);
        }

        // used for testing only (don't use this in your app)
        // MonoPInvokeCallback methods as method parameters
        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateIsEnabledGetter))]
        private static void IsEnabledGetterMonoPInvoke(bool isEnabled)
        {
            if (appIsEnabledGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<bool> callback in appIsEnabledGetterCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(isEnabled);
                    }
                }
                appIsEnabledGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateAttributionGetter))]
        private static void AttributionGetterMonoPInvoke(string attribution)
        {
            if (appAttributionGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<AttribioAttribution> callback in appAttributionGetterCallbacks)
                {
                    if (callback != null)
                    {
                        // regular getter never returns null, so attribution should always be valid
                        callback.Invoke(new AttribioAttribution(attribution));
                    }
                }
                appAttributionGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateAttributionGetterWithTimeout))]
        private static void AttributionGetterWithTimeoutMonoPInvoke(string attribution)
        {
            if (appAttributionGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<AttribioAttribution> callback in appAttributionGetterCallbacks)
                {
                    if (callback != null)
                    {
                        // timeout version can return null, so handle it properly
                        AttribioAttribution attribioAttribution = null;
                        if (attribution != null)
                        {
                            attribioAttribution = new AttribioAttribution(attribution);
                        }
                        callback.Invoke(attribioAttribution);
                    }
                }
                appAttributionGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateThirdPartySharingGetter))]
        private static void ThirdPartySharingGetterMonoPInvoke(string thirdPartySharingSettings)
        {
            if (appThirdPartySharingGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<AttribioThirdPartySharingResult> callback in appThirdPartySharingGetterCallbacks)
                {
                    if (callback != null)
                    {
                        // timeout version can return null, so handle it properly
                        AttribioThirdPartySharingResult attribioThirdPartySharingResult = null;
                        if (thirdPartySharingSettings != null)
                        {
                            attribioThirdPartySharingResult = new AttribioThirdPartySharingResult(thirdPartySharingSettings);
                        }
                        callback.Invoke(attribioThirdPartySharingResult);
                    }
                }
                appThirdPartySharingGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateAdidGetter))]
        private static void AdidGetterMonoPInvoke(string adid)
        {
            if (appAdidGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<string> callback in appAdidGetterCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(adid);
                    }
                }
                appAdidGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateAdidGetterWithTimeout))]
        private static void AdidGetterWithTimeoutMonoPInvoke(string adid)
        {
            if (appAdidGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<string> callback in appAdidGetterCallbacks)
                {
                    if (callback != null)
                    {
                        // timeout version can return null, so pass it through as-is
                        callback.Invoke(adid);
                    }
                }
                appAdidGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateIdfaGetter))]
        private static void IdfaGetterMonoPInvoke(string idfa)
        {
            if (appIdfaGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<string> callback in appIdfaGetterCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(idfa);
                    }
                }
                appIdfaGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateIdfvGetter))]
        private static void IdfvGetterMonoPInvoke(string idfv)
        {
            if (appIdfvGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<string> callback in appIdfvGetterCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(idfv);
                    }
                }
                appIdfvGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateLastDeeplinkGetter))]
        private static void LastDeeplinkGetterMonoPInvoke(string lastDeeplink)
        {
            if (appLastDeeplinkGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<string> callback in appLastDeeplinkGetterCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(lastDeeplink);
                    }
                }
                appLastDeeplinkGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateSdkVersionGetter))]
        private static void SdkVersionGetterMonoPInvoke(string sdkVersion)
        {
            if (appSdkVersionGetterCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<string> callback in appSdkVersionGetterCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(sdkPrefix + "@" + sdkVersion);
                    }
                }
                appSdkVersionGetterCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateAttCallback))]
        private static void AttCallbackMonoPInvoke(int status)
        {
            if (appAttCallbacks == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                foreach (Action<int> callback in appAttCallbacks)
                {
                    if (callback != null)
                    {
                        callback.Invoke(status);
                    }
                }
                appAttCallbacks.Clear();
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateResolvedDeeplinkCallback))]
        private static void ResolvedDeeplinkCallbackMonoPInvoke(string deeplink, int requestId)
        {
            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                if (deeplinkCallbacks.TryGetValue(requestId, out Action<string> callback))
                {
                    deeplinkCallbacks.Remove(requestId);
                    callback?.Invoke(deeplink);
                }
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateSkanErrorCallback))]
        private static void SkanErrorCallbackMonoPInvoke(string error)
        {
            if (appSkanErrorCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                if (appSkanErrorCallback != null)
                {
                    appSkanErrorCallback.Invoke(error);
                    appSkanErrorCallback = null;
                }
            });
        }

        // MonoPInvokeCallback methods as subscriptions
        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateAttributionCallback))]
        private static void AttributionCallbackMonoPInvoke(string attribution)
        {
            if (appAttributionCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                appAttributionCallback(new AttribioAttribution(attribution));
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateSessionSuccessCallback))]
        private static void SessionSuccessCallbackMonoPInvoke(string sessionSuccess)
        {
            if (appSessionSuccessCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                appSessionSuccessCallback(new AttribioSessionSuccess(sessionSuccess));
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateSessionFailureCallback))]
        private static void SessionFailureCallbackMonoPInvoke(string sessionFailure)
        {
            if (appSessionFailureCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                appSessionFailureCallback(new AttribioSessionFailure(sessionFailure));
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateEventSuccessCallback))]
        private static void EventSuccessCallbackMonoPInvoke(string eventSuccess)
        {
            if (appEventSuccessCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                appEventSuccessCallback(new AttribioEventSuccess(eventSuccess));
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateEventFailureCallback))]
        private static void EventFailureCallbackMonoPInvoke(string eventFailure)
        {
            if (appEventFailureCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                appEventFailureCallback(new AttribioEventFailure(eventFailure));
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateDeferredDeeplinkCallback))]
        private static void DeferredDeeplinkCallbackMonoPInvoke(string deeplink)
        {
            if (appDeferredDeeplinkCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                appDeferredDeeplinkCallback(deeplink);
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateRemoteTriggerCallback))]
        private static void RemoteTriggerCallbackMonoPInvoke(string remoteTrigger)
        {
            if (appRemoteTriggerCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                if (appRemoteTriggerCallback != null)
                {
                    appRemoteTriggerCallback(new AttribioRemoteTrigger(remoteTrigger));
                }
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateSkanUpdatedCallback))]
        private static void SkanUpdatedCallbackMonoPInvoke(string skanData)
        {
            if (appSkanUpdatedCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                if (appSkanUpdatedCallback != null)
                {
                    appSkanUpdatedCallback.Invoke(AttribioUtils.GetSkanUpdateDataDictionary(skanData));
                }
            });
        }

        [AOT.MonoPInvokeCallback(typeof(AttribioDelegateThirdPartySharingSettingsChangedCallback))]
        private static void ThirdPartySharingSettingsChangedCallbackMonoPInvoke(string thirdPartySharingSettings)
        {
            if (appThirdPartySharingSettingsChangedCallback == null)
            {
                return;
            }

            AttribioThreadDispatcher.RunOnMainThread(() =>
            {
                if (appThirdPartySharingSettingsChangedCallback != null)
                {
                    // native SDK can deliver null result, so handle it properly
                    AttribioThirdPartySharingResult attribioThirdPartySharingResult = null;
                    if (thirdPartySharingSettings != null)
                    {
                        attribioThirdPartySharingResult = new AttribioThirdPartySharingResult(thirdPartySharingSettings);
                    }
                    appThirdPartySharingSettingsChangedCallback(attribioThirdPartySharingResult);
                }
            });
        }
    }
#endif
}
