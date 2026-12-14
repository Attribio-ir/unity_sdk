using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AttribioSdk
{
    public class Attribio : MonoBehaviour
    {
        private const string errorMsgEditor = "[Attribio]: SDK can not be used in Editor.";
        private const string errorMsgPlatform = "[Attribio]: SDK can only be used in Android and iOS apps.";

        public bool startManually = true;
        public string appId;
        public AttribioEnvironment environment = AttribioEnvironment.Sandbox;
        public AttribioLogLevel logLevel = AttribioLogLevel.Info;
        public bool coppaCompliance = false;
        public bool sendInBackground = false;
        public bool launchDeferredDeeplink = true;
        public bool costDataInAttribution = false;
        public bool linkMe = false;
        public bool deviceIdsReadingOnce = false;
        public int eventDeduplicationIdsMaxSize = 0;
        public bool firstSessionDelay = false;
        public string defaultTracker;
        public string storeName;
        public string storeAppId;
        public List<string> urlStrategyDomains = new List<string>();
        public bool shouldUseSubdomains = false;
        public bool isDataResidency = false;

        public bool preinstallTracking = false;
        public string preinstallFilePath;
        public string fbAppId;

        public bool adServices = true;
        public bool idfaReading = true;
        public bool idfvReading = true;
        public bool skanAttribution = true;
        public bool appTrackingTransparencyUsage = true;
        public int attConsentWaitingInterval = 0;

        void Awake()
        {
            if (IsEditor())
            {
                return;
            }

            DontDestroyOnLoad(transform.gameObject);

#if UNITY_ANDROID
            Application.deepLinkActivated += OnDeepLinkActivated;
#endif

            if (!this.startManually)
            {
                AttribioConfig attribioConfig = new AttribioConfig(
                    this.appId,
                    this.environment,
                    (this.logLevel == AttribioLogLevel.Suppress));
                attribioConfig.LogLevel = this.logLevel;
                attribioConfig.IsSendingInBackgroundEnabled = this.sendInBackground;
                attribioConfig.IsDeferredDeeplinkOpeningEnabled = this.launchDeferredDeeplink;
                attribioConfig.DefaultTracker = this.defaultTracker;
                attribioConfig.IsCoppaComplianceEnabled = this.coppaCompliance;
                attribioConfig.IsCostDataInAttributionEnabled = this.costDataInAttribution;
                attribioConfig.IsDeviceIdsReadingOnceEnabled = this.deviceIdsReadingOnce;
                if (this.eventDeduplicationIdsMaxSize > 0)
                {
                    attribioConfig.EventDeduplicationIdsMaxSize = this.eventDeduplicationIdsMaxSize;
                }
                attribioConfig.IsFirstSessionDelayEnabled = this.firstSessionDelay;
                if (!string.IsNullOrEmpty(this.storeName))
                {
                    AttribioStoreInfo storeInfo = new AttribioStoreInfo(this.storeName);
                    if (!string.IsNullOrEmpty(this.storeAppId))
                    {
                        storeInfo.StoreAppId = this.storeAppId;
                    }
                    attribioConfig.StoreInfo = storeInfo;
                }
                if (this.urlStrategyDomains != null && this.urlStrategyDomains.Count > 0)
                {
                    // Filter out empty strings
                    List<string> validDomains = this.urlStrategyDomains.Where(domain => !string.IsNullOrEmpty(domain)).ToList();
                    if (validDomains.Count > 0)
                    {
                        attribioConfig.SetUrlStrategy(validDomains, this.shouldUseSubdomains, this.isDataResidency);
                    }
                }
                attribioConfig.IsPreinstallTrackingEnabled = this.preinstallTracking;
                attribioConfig.PreinstallFilePath = this.preinstallFilePath;
                attribioConfig.FbAppId = this.fbAppId;
                attribioConfig.IsAdServicesEnabled = this.adServices;
                attribioConfig.IsIdfaReadingEnabled = this.idfaReading;
                attribioConfig.IsIdfvReadingEnabled = this.idfvReading;
                attribioConfig.IsLinkMeEnabled = this.linkMe;
                attribioConfig.IsSkanAttributionEnabled = this.skanAttribution;
                attribioConfig.IsAppTrackingTransparencyUsageEnabled = this.appTrackingTransparencyUsage;
                if (this.attConsentWaitingInterval > 0)
                {
                    attribioConfig.AttConsentWaitingInterval = this.attConsentWaitingInterval;
                }
                Attribio.InitSdk(attribioConfig);
            }
        }

        public static void InitSdk(AttribioConfig attribioConfig)
        {
            if (IsEditor())
            {
                return;
            }

            if (attribioConfig == null || string.IsNullOrEmpty(attribioConfig.AppId))
            {
                Debug.Log("[Attribio]: Set an app ID before initializing the SDK.");
                return;
            }

#if UNITY_IOS
            AttribioiOS.InitSdk(attribioConfig);
#elif UNITY_ANDROID
            AttribioAndroid.InitSdk(attribioConfig);
            if (!string.IsNullOrEmpty(Application.absoluteURL))
            {
                OnDeepLinkActivated(Application.absoluteURL);
            }
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

#if UNITY_ANDROID
        private static void OnDeepLinkActivated(string deeplink)
        {
            ProcessDeeplink(new AttribioDeeplink(deeplink));
        }

        private void OnDestroy()
        {
            Application.deepLinkActivated -= OnDeepLinkActivated;
        }
#endif

        public static void TrackPageView(string pageName)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.TrackPageView(pageName);
#elif UNITY_ANDROID
            AttribioAndroid.TrackPageView(pageName);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void TrackCustomEvent(string eventId)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.TrackCustomEvent(eventId);
#elif UNITY_ANDROID
            AttribioAndroid.TrackCustomEvent(eventId);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void TrackAnalyticsEvent(string tagId, Dictionary<string, string> fields = null)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_ANDROID
            AttribioAndroid.TrackAnalyticsEvent(tagId, fields);
#elif !UNITY_IOS
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void ResolveLinkWithUrl(string url, string[] urlSuffixes, Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

            if (string.IsNullOrEmpty(url))
            {
                callback?.Invoke(null);
                return;
            }

#if UNITY_IOS
            AttribioiOS.ResolveLinkWithUrl(url, urlSuffixes, callback);
#elif UNITY_ANDROID
            AttribioAndroid.ResolveLinkWithUrl(url, urlSuffixes, callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void Enable()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.Enable();
#elif UNITY_ANDROID
            AttribioAndroid.Enable();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void Disable()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.Disable();
#elif UNITY_ANDROID
            AttribioAndroid.Disable();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void IsEnabled(Action<bool> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.IsEnabled(callback);
#elif UNITY_ANDROID
            AttribioAndroid.IsEnabled(callback);
#else
            Debug.Log(errorMsgPlatform);
            return;
#endif
        }

        public static void SwitchToOfflineMode()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.SwitchToOfflineMode();
#elif UNITY_ANDROID
            AttribioAndroid.SwitchToOfflineMode();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void SwitchBackToOnlineMode()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.SwitchBackToOnlineMode();
#elif UNITY_ANDROID
            AttribioAndroid.SwitchBackToOnlineMode();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GdprForgetMe()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GdprForgetMe();
#elif UNITY_ANDROID
            AttribioAndroid.GdprForgetMe();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void ProcessDeeplink(AttribioDeeplink deeplink)
        {
            if (IsEditor())
            {
                return;
            }

            if (deeplink == null || string.IsNullOrEmpty(deeplink.Deeplink))
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.ProcessDeeplink(deeplink);
#elif UNITY_ANDROID
            AttribioAndroid.ProcessDeeplink(deeplink);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void RequestAppTrackingAuthorization(Action<int> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.RequestAppTrackingAuthorization(callback);
#elif UNITY_ANDROID
            Debug.Log("[Attribio]: Requesting tracking authorization is only supported for iOS platform.");
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void UpdateSkanConversionValue(
            int conversionValue,
            string coarseValue,
            bool lockWindow,
            Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.UpdateSkanConversionValue(conversionValue, coarseValue, lockWindow, callback);
#elif UNITY_ANDROID
            Debug.Log("[Attribio]: Updating SKAdNetwork conversion value is only supported for iOS platform.");
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static int GetAppTrackingAuthorizationStatus()
        {
            if (IsEditor())
            {
                return -1;
            }

#if UNITY_IOS
            return AttribioiOS.GetAppTrackingAuthorizationStatus();
#elif UNITY_ANDROID
            Debug.Log("[Attribio]: Error! App tracking authorization status is only supported for iOS platform.");
            return -1;
#else
            Debug.Log(errorMsgPlatform);
            return -1;
#endif
        }

        public static void GetAdid(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetAdid(callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetAdid(callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetAdidWithTimeout(int timeoutInMilliseconds, Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetAdidWithTimeout(timeoutInMilliseconds, callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetAdidWithTimeout(timeoutInMilliseconds, callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetAttribution(Action<AttribioAttribution> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetAttribution(callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetAttribution(callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetAttributionWithTimeout(int timeoutInMilliseconds, Action<AttribioAttribution> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetAttributionWithTimeout(timeoutInMilliseconds, callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetAttributionWithTimeout(timeoutInMilliseconds, callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetIdfa(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetIdfa(callback);
#elif UNITY_ANDROID
            Debug.Log("[Attribio]: Error! IDFA is not available on Android platform.");
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetIdfv(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetIdfv(callback);
#elif UNITY_ANDROID
            Debug.Log("[Attribio]: Error! IDFV is not available on Android platform.");
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetGoogleAdId(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            Debug.Log("[Attribio]: Error! Google Advertising ID is not available on iOS platform.");
#elif UNITY_ANDROID
            AttribioAndroid.GetGoogleAdId(callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetAmazonAdId(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            Debug.Log("[Attribio]: Error! Amazon Fire Advertising ID is not available on iOS platform.");
#elif UNITY_ANDROID
            AttribioAndroid.GetAmazonAdId(callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetSdkVersion(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetSdkVersion(callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetSdkVersion(callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetLastDeeplink(Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetLastDeeplink(callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetLastDeeplink(callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void GetThirdPartySharingSettingsWithTimeout(
            int timeoutInMilliseconds,
            Action<AttribioThirdPartySharingResult> callback)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.GetThirdPartySharingSettingsWithTimeout(timeoutInMilliseconds, callback);
#elif UNITY_ANDROID
            AttribioAndroid.GetThirdPartySharingSettingsWithTimeout(timeoutInMilliseconds, callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void ProcessAndResolveDeeplink(AttribioDeeplink deeplink, Action<string> callback)
        {
            if (IsEditor())
            {
                return;
            }

            if (deeplink == null || string.IsNullOrEmpty(deeplink.Deeplink))
            {
                callback?.Invoke(null);
                return;
            }

#if UNITY_IOS
            AttribioiOS.ProcessAndResolveDeeplink(deeplink, callback);
#elif UNITY_ANDROID
            AttribioAndroid.ProcessAndResolveDeeplink(deeplink, callback);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void EndFirstSessionDelay()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.EndFirstSessionDelay();
#elif UNITY_ANDROID
            AttribioAndroid.EndFirstSessionDelay();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void EnableCoppaComplianceInDelay()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.EnableCoppaComplianceInDelay();
#elif UNITY_ANDROID
            AttribioAndroid.EnableCoppaComplianceInDelay();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void DisableCoppaComplianceInDelay()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.DisableCoppaComplianceInDelay();
#elif UNITY_ANDROID
            AttribioAndroid.DisableCoppaComplianceInDelay();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void EnablePlayStoreKidsComplianceInDelay()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            Debug.Log("[Attribio]: Play Store kids feature is only supported for Android platform.");
#elif UNITY_ANDROID
            AttribioAndroid.EnablePlayStoreKidsComplianceInDelay();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void DisablePlayStoreKidsComplianceInDelay()
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            Debug.Log("[Attribio]: Play Store kids feature is only supported for Android platform.");
#elif UNITY_ANDROID
            AttribioAndroid.DisablePlayStoreKidsComplianceInDelay();
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        public static void SetExternalDeviceIdInDelay(string externalDeviceId)
        {
            if (IsEditor())
            {
                return;
            }

#if UNITY_IOS
            AttribioiOS.SetExternalDeviceIdInDelay(externalDeviceId);
#elif UNITY_ANDROID
            AttribioAndroid.SetExternalDeviceIdInDelay(externalDeviceId);
#else
            Debug.Log(errorMsgPlatform);
#endif
        }

        private static bool IsEditor()
        {
#if UNITY_EDITOR
            Debug.Log(errorMsgEditor);
            return true;
#else
            return false;
#endif
        }

    }
}
