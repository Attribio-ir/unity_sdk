//
//  AttribioUnity.h
//  Attribio SDK
//
//  Created by Pedro Silva (@nonelse) on 27th March 2014.
//

/**
 * @brief The main interface to Attribio Unity bridge.
 */
@interface AttribioUnity : NSObject

// app callbacks as method parameters
typedef void (*AttribioDelegateIsEnabledGetter)(bool isEnabled);
typedef void (*AttribioDelegateAttributionGetter)(const char* attribution);
typedef void (*AttribioDelegateAdidGetter)(const char* adid);
typedef void (*AttribioDelegateIdfaGetter)(const char* idfa);
typedef void (*AttribioDelegateIdfvGetter)(const char* idfv);
typedef void (*AttribioDelegateLastDeeplinkGetter)(const char* lastDeeplink);
typedef void (*AttribioDelegateSdkVersionGetter)(const char* sdkVersion);
typedef void (*AttribioDelegateAttCallback)(int status);
typedef void (*AttribioDelegateResolvedDeeplinkCallback)(const char* deeplink, int requestId);
typedef void (*AttribioDelegateSkanErrorCallback)(const char* error);
typedef void (*AttribioDelegateThirdPartySharingGetter)(const char* thirdPartySharingSettings);

// app callbacks as subscriptions
typedef void (*AttribioDelegateAttributionCallback)(const char* attribution);
typedef void (*AttribioDelegateSessionSuccessCallback)(const char* sessionSuccess);
typedef void (*AttribioDelegateSessionFailureCallback)(const char* sessionFailure);
typedef void (*AttribioDelegateEventSuccessCallback)(const char* eventSuccess);
typedef void (*AttribioDelegateEventFailureCallback)(const char* eventFailure);
typedef void (*AttribioDelegateDeferredDeeplinkCallback)(const char* deeplink);
typedef void (*AttribioDelegateRemoteTriggerCallback)(const char* remoteTrigger);
typedef void (*AttribioDelegateSkanUpdatedCallback)(const char* skanData);
typedef void (*AttribioDelegateThirdPartySharingSettingsChangedCallback)(const char* thirdPartySharingSettings);

@end
