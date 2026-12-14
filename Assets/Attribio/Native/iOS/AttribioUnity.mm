//
//  AttribioUnity.mm
//  Attribio SDK
//
//  Created by Pedro Silva (@nonelse) on 27th March 2014.
//

#import <AttribioSdk/AttribioSdk.h>
#import "AttribioUnity.h"
#import "AttribioUnityDelegate.h"
#import "AttribioUnityAppDelegate.h"

@implementation AttribioUnity

#pragma mark - Object lifecycle methods

+ (void)load {
    // swizzle AppDelegate on the load
    // it should be done as early as possible
    [AttribioUnityAppDelegate swizzleAppDelegateCallbacks];
}

@end

#pragma mark - Helper C methods

// method for converting JSON stirng parameters into NSArray object
NSArray* convertArrayParameters(const char* cStringJsonArrayParameters) {
    if (cStringJsonArrayParameters == NULL) {
        return nil;
    }

    NSError *error = nil;
    NSArray *arrayParameters = nil;
    NSString *stringJsonArrayParameters = [NSString stringWithUTF8String:cStringJsonArrayParameters];

    if (stringJsonArrayParameters != nil) {
        NSData *dataJson = [stringJsonArrayParameters dataUsingEncoding:NSUTF8StringEncoding];
        arrayParameters = [NSJSONSerialization JSONObjectWithData:dataJson options:0 error:&error];
    }
    if (error != nil) {
        NSString *errorMessage = @"Failed to parse json parameters!";
        NSLog(@"%@", errorMessage);
    }

    return arrayParameters;
}

BOOL isStringValid(const char* cString) {
    if (cString == NULL) {
        return false;
    }

    NSString *objcString = [NSString stringWithUTF8String:cString];
    if (objcString == nil) {
        return false;
    }
    if ([objcString isEqualToString:@"YKT_INVALID"]) {
        return false;
    }

    return true;
}

void addValueOrEmpty(NSMutableDictionary *dictionary, NSString *key, NSObject *value) {
    if (nil != value) {
        if ([value isKindOfClass:[NSString class]]) {
            [dictionary setObject:[NSString stringWithFormat:@"%@", value] forKey:key];
        } else if ([value isKindOfClass:[NSNumber class]]) {
            [dictionary setObject:[NSString stringWithFormat:@"%@", [((NSNumber *)value) stringValue]] forKey:key];
        } else {
            [dictionary setObject:@"" forKey:key];
        }
    } else {
        [dictionary setObject:@"" forKey:key];
    }
}

#pragma mark - Publicly available C methods

extern "C"
{
    void _AttribioInitSdk(
        const char* appId,
        const char* environment,
        const char* sdkPrefix,
        const char* defaultTracker,
        const char* externalDeviceId,
        const char* jsonUrlStrategyDomains,
        const char* storeName,
        const char* storeAppId,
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
        AttribioDelegateThirdPartySharingSettingsChangedCallback thirdPartySharingSettingsChangedCallback) {
        NSString *strAppId = isStringValid(appId) == true ? [NSString stringWithUTF8String:appId] : nil;
        NSString *strEnvironment = isStringValid(environment) == true ? [NSString stringWithUTF8String:environment] : nil;
        NSString *strSdkPrefix = isStringValid(sdkPrefix) == true ? [NSString stringWithUTF8String:sdkPrefix] : nil;
        NSString *strDefaultTracker = isStringValid(defaultTracker) == true ? [NSString stringWithUTF8String:defaultTracker] : nil;
        NSString *strExternalDeviceId = isStringValid(externalDeviceId) == true ? [NSString stringWithUTF8String:externalDeviceId] : nil;
        NSString *strStoreName = isStringValid(storeName) == true ? [NSString stringWithUTF8String:storeName] : nil;
        NSString *strStoreAppId = isStringValid(storeAppId) == true ? [NSString stringWithUTF8String:storeAppId] : nil;

        YKTConfig *attribioConfig = [[YKTConfig alloc] initWithAppId:strAppId
                                                       environment:strEnvironment
                                                  suppressLogLevel:allowSuppressLogLevel == 1];

        // set SDK prefix
        [attribioConfig setSdkPrefix:strSdkPrefix];

        // check if user has selected to implement any of the callbacks
        if (attributionCallback != nil ||
            sessionSuccessCallback != nil ||
            sessionFailureCallback != nil ||
            eventSuccessCallback != nil ||
            eventFailureCallback != nil ||
            deferredDeeplinkCallback != nil ||
            remoteTriggerCallback != nil ||
            skanUpdatedCallback != nil ||
            thirdPartySharingSettingsChangedCallback != nil) {
            [attribioConfig setDelegate:
                [AttribioUnityDelegate getInstanceWithAttributionCallback:attributionCallback
                                                   eventSuccessCallback:eventSuccessCallback
                                                   eventFailureCallback:eventFailureCallback
                                                 sessionSuccessCallback:sessionSuccessCallback
                                                 sessionFailureCallback:sessionFailureCallback
                                               deferredDeeplinkCallback:deferredDeeplinkCallback
                                                  remoteTriggerCallback:remoteTriggerCallback
                                                    skanUpdatedCallback:skanUpdatedCallback
                               thirdPartySharingSettingsChangedCallback:thirdPartySharingSettingsChangedCallback
                                           shouldLaunchDeferredDeeplink:isDeferredDeeplinkOpeningEnabled]];
        }

        // log level
        if (logLevel != -1) {
            [attribioConfig setLogLevel:(YKTLogLevel)logLevel];
        }

        // COPPA compliance.
        if (isCoppaComplianceEnabled != -1) {
            if ((BOOL)isCoppaComplianceEnabled == YES) {
                [attribioConfig enableCoppaCompliance];
            }
        }

        // Send in background.
        if (isSendingInBackgroundEnabled != -1) {
            if ((BOOL)isSendingInBackgroundEnabled == YES) {
                [attribioConfig enableSendingInBackground];
            }
        }

        // AdServices.framework handling
        if (isAdServicesEnabled != -1) {
            if ((BOOL)isAdServicesEnabled == NO) {
                [attribioConfig disableAdServices];
            }
        }

        // SKAN attribution
        if (isSkanAttributionEnabled != -1) {
            if ((BOOL)isSkanAttributionEnabled == NO) {
                [attribioConfig disableSkanAttribution];
            }
        }

        // IDFA reading
        if (isIdfaReadingEnabled != -1) {
            if ((BOOL)isIdfaReadingEnabled == NO) {
                [attribioConfig disableIdfaReading];
            }
        }

        // IDFV reading
        if (isIdfvReadingEnabled != -1) {
            if ((BOOL)isIdfvReadingEnabled == NO) {
                [attribioConfig disableIdfvReading];
            }
        }

        // FB ID reading
        if (isFbIdReadingEnabled != -1) {
            if ((BOOL)isFbIdReadingEnabled == NO) {
                [attribioConfig disableFbIdReading];
            }
        }

        // reading of all the device IDs
        if (isDeviceIdsReadingEnabled != -1) {
            if ((BOOL)isDeviceIdsReadingEnabled == NO) {
                [attribioConfig disableDeviceIdsReading];
            }
        }

        // LinkMe
        if (isLinkMeEnabled != -1) {
            if ((BOOL)isLinkMeEnabled == YES) {
                [attribioConfig enableLinkMe];
            }
        }

        // ATT dialog delay
        if (attConsentWaitingInterval != -1) {
            [attribioConfig setAttConsentWaitingInterval:attConsentWaitingInterval];
        }

        // disable AppTrackingTransparency.framework interaction
        if (isAppTrackingTransparencyUsageEnabled != -1) {
            if ((BOOL)isAppTrackingTransparencyUsageEnabled == NO) {
                [attribioConfig disableAppTrackingTransparencyUsage];
            }
        }

        // first session delay
        if (isFirstSessionDelayEnabled != -1) {
            if ((BOOL)isFirstSessionDelayEnabled == YES) {
                [attribioConfig enableFirstSessionDelay];
            }
        }

        // deduplication IDs max number
        if (eventDeduplicationIdsMaxSize != -1) {
            [attribioConfig setEventDeduplicationIdsMaxSize:eventDeduplicationIdsMaxSize];
        }

        // cost data in attribution callback
        if (isCostDataInAttributionEnabled != -1) {
            if ((BOOL)isCostDataInAttributionEnabled == YES) {
                [attribioConfig enableCostDataInAttribution];
            }
        }

        // read device info only once
        if (isDeviceIdsReadingOnceEnabled != -1) {
            if ((BOOL)isDeviceIdsReadingOnceEnabled == YES) {
                [attribioConfig enableDeviceIdsReadingOnce];
            }
        }

        // default tracker
        if (strDefaultTracker != nil) {
            [attribioConfig setDefaultTracker:strDefaultTracker];
        }

        // external device identifier
        if (strExternalDeviceId != nil) {
            [attribioConfig setExternalDeviceId:strExternalDeviceId];
        }

        // URL strategy
        if (shouldUseSubdomains != -1 && isDataResidency != -1) {
            NSArray *urlStrategyDomains = convertArrayParameters(jsonUrlStrategyDomains);
            if (urlStrategyDomains != nil) {
                [attribioConfig setUrlStrategy:urlStrategyDomains
                               useSubdomains:(BOOL)shouldUseSubdomains
                             isDataResidency:(BOOL)isDataResidency];
            }
        }

        // custom store
        if (strStoreName != nil) {
            YKTStoreInfo *storeInfo = [[YKTStoreInfo alloc] initWithStoreName:strStoreName];
            if (strStoreAppId != nil) {
                [storeInfo setStoreAppId:strStoreAppId];
            }
            [attribioConfig setStoreInfo:storeInfo];
        }

        // initialize the SDK
        [Attribio initSdk:attribioConfig];
    }

    void _AttribioTrackPageView(const char* pageName) {
        if (isStringValid(pageName)) {
            [Attribio trackPageView:[NSString stringWithUTF8String:pageName]];
        }
    }

    void _AttribioTrackCustomEvent(const char* eventId) {
        if (isStringValid(eventId)) {
            [Attribio trackCustomEvent:[NSString stringWithUTF8String:eventId]];
        }
    }

    void _AttribioEnable() {
        [Attribio enable];
    }

    void _AttribioDisable() {
        [Attribio disable];
    }

    void _AttribioSwitchToOfflineMode() {
        [Attribio switchToOfflineMode];
    }

    void _AttribioSwitchBackToOnlineMode() {
        [Attribio switchBackToOnlineMode];
    }

    void _AttribioProcessDeeplink(const char* deeplink, const char* referrer) {
        if (deeplink != NULL) {
            NSString *strDeeplink = [NSString stringWithUTF8String:deeplink];
            NSURL *urlDeeplink = [NSURL URLWithString:strDeeplink];
            YKTDeeplink *attribioDeeplink = [[YKTDeeplink alloc] initWithDeeplink:urlDeeplink];

            if (referrer != NULL) {
                NSString *strReferrer = [NSString stringWithUTF8String:referrer];
                NSURL *urlReferrer = [NSURL URLWithString:strReferrer];
                [attribioDeeplink setReferrer:urlReferrer];
            }
            [Attribio processDeeplink:attribioDeeplink];
        }
    }

    void _AttribioIsEnabled(AttribioDelegateIsEnabledGetter callback) {
        [Attribio isEnabledWithCompletionHandler:^(BOOL isEnabled) {
            callback(isEnabled);
        }];
    }

    void _AttribioGetAttribution(AttribioDelegateAttributionGetter callback) {
        [Attribio attributionWithCompletionHandler:^(YKTAttribution * _Nullable attribution) {
            // TODO: nil checks
            NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
            addValueOrEmpty(dictionary, @"trackerToken", attribution.trackerToken);
            addValueOrEmpty(dictionary, @"trackerName", attribution.trackerName);
            addValueOrEmpty(dictionary, @"network", attribution.network);
            addValueOrEmpty(dictionary, @"campaign", attribution.campaign);
            addValueOrEmpty(dictionary, @"creative", attribution.creative);
            addValueOrEmpty(dictionary, @"adgroup", attribution.adgroup);
            addValueOrEmpty(dictionary, @"clickLabel", attribution.clickLabel);
            addValueOrEmpty(dictionary, @"costType", attribution.costType);
            addValueOrEmpty(dictionary, @"costAmount", attribution.costAmount);
            addValueOrEmpty(dictionary, @"costCurrency", attribution.costCurrency);
            if (attribution.jsonResponse != nil) {
                NSData *jsonData = [NSJSONSerialization dataWithJSONObject:attribution.jsonResponse
                                                                   options:0
                                                                     error:nil];
                NSString *strJsonResponse = [[NSString alloc] initWithData:jsonData encoding:NSUTF8StringEncoding];
                addValueOrEmpty(dictionary, @"jsonResponse", strJsonResponse);
            }

            NSData *dataAttribution = [NSJSONSerialization dataWithJSONObject:dictionary
                                                                      options:0
                                                                        error:nil];
            NSString *stringAttribution = [[NSString alloc] initWithBytes:[dataAttribution bytes]
                                                                   length:[dataAttribution length]
                                                                 encoding:NSUTF8StringEncoding];
            const char* attributionCString = [stringAttribution UTF8String];
            callback(attributionCString);
        }];
    }

    void _AttribioGetAttributionWithTimeout(int timeoutInMilliseconds, AttribioDelegateAttributionGetter callback) {
        [Attribio attributionWithTimeout:timeoutInMilliseconds completionHandler:^(YKTAttribution * _Nullable attribution) {
            if (attribution != nil) {
                NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
                addValueOrEmpty(dictionary, @"trackerToken", attribution.trackerToken);
                addValueOrEmpty(dictionary, @"trackerName", attribution.trackerName);
                addValueOrEmpty(dictionary, @"network", attribution.network);
                addValueOrEmpty(dictionary, @"campaign", attribution.campaign);
                addValueOrEmpty(dictionary, @"creative", attribution.creative);
                addValueOrEmpty(dictionary, @"adgroup", attribution.adgroup);
                addValueOrEmpty(dictionary, @"clickLabel", attribution.clickLabel);
                addValueOrEmpty(dictionary, @"costType", attribution.costType);
                addValueOrEmpty(dictionary, @"costAmount", attribution.costAmount);
                addValueOrEmpty(dictionary, @"costCurrency", attribution.costCurrency);
                if (attribution.jsonResponse != nil) {
                    NSData *jsonData = [NSJSONSerialization dataWithJSONObject:attribution.jsonResponse
                                                                       options:0
                                                                         error:nil];
                    NSString *strJsonResponse = [[NSString alloc] initWithData:jsonData encoding:NSUTF8StringEncoding];
                    addValueOrEmpty(dictionary, @"jsonResponse", strJsonResponse);
                }

                NSData *dataAttribution = [NSJSONSerialization dataWithJSONObject:dictionary
                                                                          options:0
                                                                            error:nil];
                NSString *stringAttribution = [[NSString alloc] initWithBytes:[dataAttribution bytes]
                                                                       length:[dataAttribution length]
                                                                     encoding:NSUTF8StringEncoding];
                const char* attributionCString = [stringAttribution UTF8String];
                callback(attributionCString);
            } else {
                // pass NULL when attribution is nil - C# callback will handle it
                callback(NULL);
            }
        }];
    }

    void _AttribioGetAdid(AttribioDelegateAdidGetter callback) {
        [Attribio adidWithCompletionHandler:^(NSString * _Nullable adid) {
            // TODO: nil checks
            callback([adid UTF8String]);
        }];
    }

    void _AttribioGetAdidWithTimeout(int timeoutInMilliseconds, AttribioDelegateAdidGetter callback) {
        [Attribio adidWithTimeout:timeoutInMilliseconds completionHandler:^(NSString * _Nullable adid) {
            if (adid != nil) {
                callback([adid UTF8String]);
            } else {
                callback(NULL);
            }
        }];
    }

    void _AttribioGetIdfa(AttribioDelegateIdfaGetter callback) {
        [Attribio idfaWithCompletionHandler:^(NSString * _Nullable idfa) {
            // TODO: nil checks
            callback([idfa UTF8String]);
        }];
    }

    void _AttribioGetIdfv(AttribioDelegateIdfvGetter callback) {
        [Attribio idfvWithCompletionHandler:^(NSString * _Nullable idfv) {
            // TODO: nil checks
            callback([idfv UTF8String]);
        }];
    }

    void _AttribioGetLastDeeplink(AttribioDelegateLastDeeplinkGetter callback) {
        [Attribio lastDeeplinkWithCompletionHandler:^(NSURL * _Nullable lastDeeplink) {
            // TODO: nil checks
            NSString *strLastDeeplink = [lastDeeplink absoluteString];
            callback([strLastDeeplink UTF8String]);
        }];
    }

    void _AttribioGetSdkVersion(AttribioDelegateSdkVersionGetter callback) {
        [Attribio sdkVersionWithCompletionHandler:^(NSString * _Nullable sdkVersion) {
            // TODO: nil checks
            callback([sdkVersion UTF8String]);
        }];
    }

    void _AttribioGetThirdPartySharingSettingsWithTimeout(int timeoutInMilliseconds,
                                                        AttribioDelegateThirdPartySharingGetter callback) {
        [Attribio thirdPartySharingSettingsWithTimeout:timeoutInMilliseconds
                                   completionHandler:^(YKTThirdPartySharingResult * _Nullable thirdPartySharingResult) {
            if (thirdPartySharingResult != nil && thirdPartySharingResult.thirdPartySharingSettingsJson != nil) {
                callback([thirdPartySharingResult.thirdPartySharingSettingsJson UTF8String]);
            } else {
                // pass NULL when third party sharing settings are not available - C# callback will handle it
                callback(NULL);
            }
        }];
    }

    void _AttribioGdprForgetMe() {
        [Attribio gdprForgetMe];
    }

    // TODO: consider non-string types for some fields?
    void _AttribioRequestAppTrackingAuthorization(AttribioDelegateAttCallback callback) {
        [Attribio requestAppTrackingAuthorizationWithCompletionHandler:^(NSUInteger status) {
            // NSUIntegerMax represents error in native world
            int mappedStatus = (status == NSUIntegerMax) ? -1 : (int)status;
            callback(mappedStatus);
        }];
    }

    void _AttribioUpdateSkanConversionValue(int conversionValue,
                                          const char* coarseValue,
                                          int lockWindow,
                                          AttribioDelegateSkanErrorCallback callback) {
        if (coarseValue != NULL) {
            NSString *strCoarseValue = [NSString stringWithUTF8String:coarseValue];
            BOOL bLockWindow = (BOOL)lockWindow;
            [Attribio updateSkanConversionValue:conversionValue
                                  coarseValue:strCoarseValue
                                   lockWindow:[NSNumber numberWithBool:bLockWindow]
                        withCompletionHandler:^(NSError * _Nullable error) {
                // TODO: nil checks
                NSString *errorString = [error localizedDescription];
                const char* errorChar = [errorString UTF8String];
                callback(errorChar);
            }];
        }
    }

    int _AttribioGetAppTrackingAuthorizationStatus() {
        return [Attribio appTrackingAuthorizationStatus];
    }

    void _AttribioProcessAndResolveDeeplink(const char* deeplink, const char* referrer, int requestId,
                                            AttribioDelegateResolvedDeeplinkCallback callback) {
        NSURL *url = deeplink == NULL ? nil : [NSURL URLWithString:[NSString stringWithUTF8String:deeplink]];
        if (url == nil) {
            callback(NULL, requestId);
            return;
        }

        YKTDeeplink *attribioDeeplink = [[YKTDeeplink alloc] initWithDeeplink:url];
        if (isStringValid(referrer)) {
            [attribioDeeplink setReferrer:[NSURL URLWithString:[NSString stringWithUTF8String:referrer]]];
        }
        [Attribio processAndResolveDeeplink:attribioDeeplink withCompletionHandler:^(NSString *resolvedLink) {
            callback(resolvedLink.UTF8String, requestId);
        }];
    }

    void _AttribioResolveLinkWithUrl(const char* url, const char* jsonUrlSuffixes, int requestId,
                                     AttribioDelegateResolvedDeeplinkCallback callback) {
        NSURL *link = [NSURL URLWithString:[NSString stringWithUTF8String:url]];
        if (link == nil) {
            callback(NULL, requestId);
            return;
        }

        [YKTLinkResolution resolveLinkWithUrl:link resolveUrlSuffixArray:convertArrayParameters(jsonUrlSuffixes)
                                     callback:^(NSURL *resolvedLink) {
            callback(resolvedLink.absoluteString.UTF8String, requestId);
        }];
    }

    void _AttribioEndFirstSessionDelay() {
        [Attribio endFirstSessionDelay];
    }

    void _AttribioEnableCoppaComplianceInDelay() {
        [Attribio enableCoppaComplianceInDelay];
    }

    void _AttribioDisableCoppaComplianceInDelay() {
        [Attribio disableCoppaComplianceInDelay];
    }

    void _AttribioSetExternalDeviceIdInDelay(const char* externalDeviceId) {
        if (externalDeviceId != NULL) {
            NSString *strExternalDeviceId = [NSString stringWithUTF8String:externalDeviceId];
            [Attribio setExternalDeviceIdInDelay:strExternalDeviceId];
        }
    }

}
