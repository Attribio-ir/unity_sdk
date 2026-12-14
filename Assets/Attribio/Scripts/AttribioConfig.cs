using System;
using System.Collections.Generic;

namespace AttribioSdk
{
    public class AttribioConfig
    {
        public string AppId { get; private set; }
        public string DefaultTracker { get; set; }
        public string ExternalDeviceId { get; set; }
        public bool? IsCoppaComplianceEnabled { get; set; }
        public bool? IsSendingInBackgroundEnabled { get; set; }
        public bool? IsCostDataInAttributionEnabled { get; set; }
        public bool? IsDeviceIdsReadingOnceEnabled { get; set; }
        public bool? IsDeferredDeeplinkOpeningEnabled { get; set; }
        public bool? IsAppTrackingTransparencyUsageEnabled { get; set; }
        public bool? IsFirstSessionDelayEnabled { get; set; }
        public bool? AllowSuppressLogLevel { get; private set; }
        public bool? IsDataResidency { get; private set; }
        public bool? ShouldUseSubdomains { get; private set; }
        public bool? IsFbIdReadingEnabled { get; set; }
        public bool? IsDeviceIdsReadingEnabled { get; set; }
        public int? EventDeduplicationIdsMaxSize { get; set; }
        public List<string> UrlStrategyDomains { get; private set; }
        public AttribioLogLevel? LogLevel { get; set; }
        public AttribioEnvironment Environment { get; private set; }
        public AttribioStoreInfo StoreInfo { get; set; }
        public Action<AttribioAttribution> AttributionChangedDelegate { get; set; }
        public Action<AttribioEventSuccess> EventSuccessDelegate { get; set; }
        public Action<AttribioEventFailure> EventFailureDelegate { get; set; }
        public Action<AttribioSessionSuccess> SessionSuccessDelegate { get; set; }
        public Action<AttribioSessionFailure> SessionFailureDelegate { get; set; }
        public Action<string> DeferredDeeplinkDelegate { get; set; }
        public Action<AttribioRemoteTrigger> RemoteTriggerDelegate { get; set; }
        public Action<Dictionary<string, string>> SkanUpdatedDelegate { get; set; }
        public Action<AttribioThirdPartySharingResult> ThirdPartySharingSettingsChangedDelegate { get; set; }

        // iOS specific
        public bool? IsAdServicesEnabled { get; set; }
        public bool? IsIdfaReadingEnabled { get; set; }
        public bool? IsIdfvReadingEnabled { get; set; }
        public bool? IsSkanAttributionEnabled { get; set; }
        public bool? IsLinkMeEnabled { get; set; }
        public int? AttConsentWaitingInterval { get; set; }

        // Android specific
        public bool? IsPlayStoreKidsComplianceEnabled { get; set; }
        public bool? IsPreinstallTrackingEnabled { get; set; }
        public bool? IsAppSetIdReadingEnabled { get; set; }
        public string PreinstallFilePath { get; set; }
        public string FbAppId { get; set; }

        public AttribioConfig(string appId, AttribioEnvironment environment)
        {
            this.AppId = appId;
            this.Environment = environment;
        }

        public AttribioConfig(string appId, AttribioEnvironment environment, bool allowSuppressLogLevel)
        {
            this.AppId = appId;
            this.Environment = environment;
            this.AllowSuppressLogLevel = allowSuppressLogLevel;
        }

        public void SetUrlStrategy(
            List<string> urlStrategyDomains,
            bool shouldUseSubdomains,
            bool isDataResidency)
        {
            this.UrlStrategyDomains = urlStrategyDomains;
            this.ShouldUseSubdomains = shouldUseSubdomains;
            this.IsDataResidency = isDataResidency;
        }
    }
}
