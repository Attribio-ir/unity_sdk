//
//  AttribioUnityDelegate.mm
//  Attribio SDK
//
//  Created by Uglješa Erceg (@uerceg) on 5th December 2016.
//

#import <objc/runtime.h>
#import "AttribioUnityDelegate.h"

static dispatch_once_t onceToken;
static AttribioUnityDelegate *defaultInstance = nil;

@implementation AttribioUnityDelegate

#pragma mark - Object lifecycle methods

- (id)init {
    self = [super init];
    if (nil == self) {
        return nil;
    }
    return self;
}

#pragma mark - Public methods

+ (id)getInstanceWithAttributionCallback:(AttribioDelegateAttributionCallback)attributionCallback
                    eventSuccessCallback:(AttribioDelegateEventSuccessCallback)eventSuccessCallback
                    eventFailureCallback:(AttribioDelegateEventFailureCallback)eventFailureCallback
                  sessionSuccessCallback:(AttribioDelegateSessionSuccessCallback)sessionSuccessCallback
                  sessionFailureCallback:(AttribioDelegateSessionFailureCallback)sessionFailureCallback
                deferredDeeplinkCallback:(AttribioDelegateDeferredDeeplinkCallback)deferredDeeplinkCallback
                   remoteTriggerCallback:(AttribioDelegateRemoteTriggerCallback)remoteTriggerCallback
                     skanUpdatedCallback:(AttribioDelegateSkanUpdatedCallback)skanUpdatedCallback
thirdPartySharingSettingsChangedCallback:(AttribioDelegateThirdPartySharingSettingsChangedCallback)thirdPartySharingSettingsChangedCallback
            shouldLaunchDeferredDeeplink:(BOOL)shouldLaunchDeferredDeeplink {
    dispatch_once(&onceToken, ^{
        defaultInstance = [[AttribioUnityDelegate alloc] init];

        // Do the swizzling where and if needed.
        if (attributionCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioAttributionChanged:)
                                        withSelector:@selector(attribioAttributionChangedWannabe:)];
        }
        if (eventSuccessCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioEventTrackingSucceeded:)
                                        withSelector:@selector(attribioEventTrackingSucceededWannabe:)];
        }
        if (eventFailureCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioEventTrackingFailed:)
                                        withSelector:@selector(attribioEventTrackingFailedWannabe:)];
        }
        if (sessionSuccessCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioSessionTrackingSucceeded:)
                                        withSelector:@selector(attribioSessionTrackingSucceededWannabe:)];
        }
        if (sessionFailureCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioSessionTrackingFailed:)
                                        withSelector:@selector(attribioSessionTrackingFailedWannabe:)];
        }
        if (deferredDeeplinkCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioDeferredDeeplinkReceived:)
                                        withSelector:@selector(attribioDeferredDeeplinkReceivedWannabe:)];
        }
        if (remoteTriggerCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioRemoteTriggerReceived:)
                                        withSelector:@selector(attribioRemoteTriggerReceivedWannabe:)];
        }
        if (skanUpdatedCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioSkanUpdatedWithConversionData:)
                                        withSelector:@selector(attribioSkanUpdatedWithConversionDataWannabe:)];
        }
        if (thirdPartySharingSettingsChangedCallback != nil) {
            [defaultInstance swizzleOriginalSelector:@selector(attribioThirdPartySharingSettingsChanged:)
                                        withSelector:@selector(attribioThirdPartySharingSettingsChangedWannabe:)];
        }

        [defaultInstance setAttributionCallback:attributionCallback];
        [defaultInstance setEventSuccessCallback:eventSuccessCallback];
        [defaultInstance setEventFailureCallback:eventFailureCallback];
        [defaultInstance setSessionSuccessCallback:sessionSuccessCallback];
        [defaultInstance setSessionFailureCallback:sessionFailureCallback];
        [defaultInstance setDeferredDeeplinkCallback:deferredDeeplinkCallback];
        [defaultInstance setRemoteTriggerCallback:remoteTriggerCallback];
        [defaultInstance setSkanUpdatedCallback:skanUpdatedCallback];
        [defaultInstance setThirdPartySharingSettingsChangedCallback:thirdPartySharingSettingsChangedCallback];
        [defaultInstance setShouldLaunchDeferredDeeplink:shouldLaunchDeferredDeeplink];
    });

    return defaultInstance;
}

#pragma mark - Private & helper methods

- (void)attribioAttributionChangedWannabe:(YKTAttribution *)attribution {
    if (attribution == nil || _attributionCallback == nil) {
        return;
    }

    NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
    [self addValueOrEmpty:attribution.trackerToken
                   forKey:@"trackerToken"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.trackerName
                   forKey:@"trackerName"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.network
                   forKey:@"network"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.campaign
                   forKey:@"campaign"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.creative
                   forKey:@"creative"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.adgroup
                   forKey:@"adgroup"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.clickLabel
                   forKey:@"clickLabel"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.costType
                   forKey:@"costType"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.costAmount
                   forKey:@"costAmount"
             toDictionary:dictionary];
    [self addValueOrEmpty:attribution.costCurrency
                   forKey:@"costCurrency"
             toDictionary:dictionary];

    if (attribution.jsonResponse != nil) {
        NSData *jsonData = [NSJSONSerialization dataWithJSONObject:attribution.jsonResponse
                                                           options:0
                                                             error:nil];
        NSString *strJsonResponse = [[NSString alloc] initWithData:jsonData encoding:NSUTF8StringEncoding];
        [self addValueOrEmpty:strJsonResponse
                       forKey:@"jsonResponse"
                 toDictionary:dictionary];
    }

    NSData *dataAttribution = [NSJSONSerialization dataWithJSONObject:dictionary
                                                              options:0
                                                                error:nil];
    NSString *stringAttribution = [[NSString alloc] initWithBytes:[dataAttribution bytes]
                                                           length:[dataAttribution length]
                                                         encoding:NSUTF8StringEncoding];
    const char* charArrayAttribution = [stringAttribution UTF8String];
    _attributionCallback(charArrayAttribution);
}

- (void)attribioEventTrackingSucceededWannabe:(YKTEventSuccess *)eventSuccessResponseData {
    if (nil == eventSuccessResponseData || _eventSuccessCallback == nil) {
        return;
    }

    NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
    [self addValueOrEmpty:eventSuccessResponseData.message
                   forKey:@"message"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventSuccessResponseData.timestamp
                   forKey:@"timestamp"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventSuccessResponseData.adid
                   forKey:@"adid"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventSuccessResponseData.eventToken
                   forKey:@"eventToken"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventSuccessResponseData.callbackId
                   forKey:@"callbackId"
             toDictionary:dictionary];
    if (eventSuccessResponseData.jsonResponse != nil) {
        [dictionary setObject:eventSuccessResponseData.jsonResponse
                       forKey:@"jsonResponse"];
    }

    NSData *dataEventSuccess = [NSJSONSerialization dataWithJSONObject:dictionary
                                                               options:0
                                                                 error:nil];
    NSString *stringEventSuccess = [[NSString alloc] initWithBytes:[dataEventSuccess bytes]
                                                            length:[dataEventSuccess length]
                                                          encoding:NSUTF8StringEncoding];
    const char* charArrayEventSuccess = [stringEventSuccess UTF8String];
    _eventSuccessCallback(charArrayEventSuccess);
}

- (void)attribioEventTrackingFailedWannabe:(YKTEventFailure *)eventFailureResponseData {
    if (nil == eventFailureResponseData || _eventFailureCallback == nil) {
        return;
    }

    NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
    [self addValueOrEmpty:eventFailureResponseData.message
                   forKey:@"message"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventFailureResponseData.timestamp
                   forKey:@"timestamp"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventFailureResponseData.adid
                   forKey:@"adid"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventFailureResponseData.eventToken
                   forKey:@"eventToken"
             toDictionary:dictionary];
    [self addValueOrEmpty:eventFailureResponseData.callbackId
                   forKey:@"callbackId"
             toDictionary:dictionary];
    [dictionary setObject:(eventFailureResponseData.willRetry ? @"true" : @"false")
                   forKey:@"willRetry"];
    if (eventFailureResponseData.jsonResponse != nil) {
        [dictionary setObject:eventFailureResponseData.jsonResponse
                       forKey:@"jsonResponse"];
    }

    NSData *dataEventFailure = [NSJSONSerialization dataWithJSONObject:dictionary
                                                               options:0
                                                                 error:nil];
    NSString *stringEventFailure = [[NSString alloc] initWithBytes:[dataEventFailure bytes]
                                                            length:[dataEventFailure length]
                                                          encoding:NSUTF8StringEncoding];
    const char* charArrayEventFailure = [stringEventFailure UTF8String];
    _eventFailureCallback(charArrayEventFailure);
}

- (void)attribioSessionTrackingSucceededWannabe:(YKTSessionSuccess *)sessionSuccessResponseData {
    if (nil == sessionSuccessResponseData || _sessionSuccessCallback == nil) {
        return;
    }

    NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
    [self addValueOrEmpty:sessionSuccessResponseData.message
                   forKey:@"message"
             toDictionary:dictionary];
    [self addValueOrEmpty:sessionSuccessResponseData.timestamp
                   forKey:@"timestamp"
             toDictionary:dictionary];
    [self addValueOrEmpty:sessionSuccessResponseData.adid
                   forKey:@"adid"
             toDictionary:dictionary];
    if (sessionSuccessResponseData.jsonResponse != nil) {
        [dictionary setObject:sessionSuccessResponseData.jsonResponse
                       forKey:@"jsonResponse"];
    }

    NSData *dataSessionSuccess = [NSJSONSerialization dataWithJSONObject:dictionary
                                                                 options:0
                                                                   error:nil];
    NSString *stringSessionSuccess = [[NSString alloc] initWithBytes:[dataSessionSuccess bytes]
                                                              length:[dataSessionSuccess length]
                                                            encoding:NSUTF8StringEncoding];
    const char* charArraySessionSuccess = [stringSessionSuccess UTF8String];
    _sessionSuccessCallback(charArraySessionSuccess);
}

- (void)attribioSessionTrackingFailedWannabe:(YKTSessionFailure *)sessionFailureResponseData {
    if (nil == sessionFailureResponseData || _sessionFailureCallback == nil) {
        return;
    }

    NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
    [self addValueOrEmpty:sessionFailureResponseData.message
                   forKey:@"message"
             toDictionary:dictionary];
    [self addValueOrEmpty:sessionFailureResponseData.timestamp
                   forKey:@"timestamp"
             toDictionary:dictionary];
    [self addValueOrEmpty:sessionFailureResponseData.adid
                   forKey:@"adid"
             toDictionary:dictionary];
    [dictionary setObject:(sessionFailureResponseData.willRetry ? @"true" : @"false")
                   forKey:@"willRetry"];
    if (sessionFailureResponseData.jsonResponse != nil) {
        [dictionary setObject:sessionFailureResponseData.jsonResponse
                       forKey:@"jsonResponse"];
    }

    NSData *dataSessionFailure = [NSJSONSerialization dataWithJSONObject:dictionary
                                                                 options:0
                                                                   error:nil];
    NSString *stringSessionFailure = [[NSString alloc] initWithBytes:[dataSessionFailure bytes]
                                                              length:[dataSessionFailure length]
                                                            encoding:NSUTF8StringEncoding];
    const char* charArraySessionFailure = [stringSessionFailure UTF8String];
    _sessionFailureCallback(charArraySessionFailure);
}

- (BOOL)attribioDeferredDeeplinkReceivedWannabe:(NSURL *)deeplink {
    if (_deferredDeeplinkCallback != nil) {
        NSString *stringDeeplink = [deeplink absoluteString];
        const char* charDeeplink = [stringDeeplink UTF8String];
        _deferredDeeplinkCallback(charDeeplink);
    }
    return _shouldLaunchDeferredDeeplink;
}

- (void)attribioSkanUpdatedWithConversionDataWannabe:(NSDictionary<NSString *,NSString *> *)data {
    if (data == nil || _skanUpdatedCallback == nil) {
        return;
    }

    NSData *dataSkanUpdatedData = [NSJSONSerialization dataWithJSONObject:data
                                                                  options:0
                                                                    error:nil];
    NSString *strSkanUpdatedData = [[NSString alloc] initWithBytes:[dataSkanUpdatedData bytes]
                                                            length:[dataSkanUpdatedData length]
                                                          encoding:NSUTF8StringEncoding];
    const char* charSkanUpdatedData = [strSkanUpdatedData UTF8String];
    _skanUpdatedCallback(charSkanUpdatedData);
}

- (void)attribioRemoteTriggerReceivedWannabe:(YKTRemoteTrigger *)remoteTrigger {
    if (remoteTrigger == nil || _remoteTriggerCallback == nil) {
        return;
    }

    NSString *payloadString = @"{}";
    if (remoteTrigger.payload != nil) {
        NSData *payloadData = [NSJSONSerialization dataWithJSONObject:remoteTrigger.payload
                                                              options:0
                                                                error:nil];
        if (payloadData != nil) {
            payloadString = [[NSString alloc] initWithData:payloadData
                                                  encoding:NSUTF8StringEncoding];
        }
    }

    NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
    [self addValueOrEmpty:remoteTrigger.label
                   forKey:@"label"
             toDictionary:dictionary];
    [self addValueOrEmpty:payloadString
                   forKey:@"payload"
             toDictionary:dictionary];

    NSData *dataRemoteTrigger = [NSJSONSerialization dataWithJSONObject:dictionary
                                                                options:0
                                                                  error:nil];
    NSString *stringRemoteTrigger = [[NSString alloc] initWithBytes:[dataRemoteTrigger bytes]
                                                             length:[dataRemoteTrigger length]
                                                           encoding:NSUTF8StringEncoding];
    const char* charArrayRemoteTrigger = [stringRemoteTrigger UTF8String];
    _remoteTriggerCallback(charArrayRemoteTrigger);
}

- (void)attribioThirdPartySharingSettingsChangedWannabe:(YKTThirdPartySharingResult *)thirdPartySharingResult {
    if (_thirdPartySharingSettingsChangedCallback == nil) {
        return;
    }

    if (thirdPartySharingResult == nil || thirdPartySharingResult.thirdPartySharingSettingsJson == nil) {
        // pass NULL when third party sharing settings are not available - C# callback will handle it
        _thirdPartySharingSettingsChangedCallback(NULL);
        return;
    }

    const char* charArrayThirdPartySharingSettings =
        [thirdPartySharingResult.thirdPartySharingSettingsJson UTF8String];
    _thirdPartySharingSettingsChangedCallback(charArrayThirdPartySharingSettings);
}

- (void)swizzleOriginalSelector:(SEL)originalSelector
                   withSelector:(SEL)swizzledSelector {
    Class className = [self class];
    Method originalMethod = class_getInstanceMethod(className, originalSelector);
    Method swizzledMethod = class_getInstanceMethod(className, swizzledSelector);

    BOOL didAddMethod = class_addMethod(className,
                                        originalSelector,
                                        method_getImplementation(swizzledMethod),
                                        method_getTypeEncoding(swizzledMethod));
    if (didAddMethod) {
        class_replaceMethod(className,
                            swizzledSelector,
                            method_getImplementation(originalMethod),
                            method_getTypeEncoding(originalMethod));
    } else {
        method_exchangeImplementations(originalMethod, swizzledMethod);
    }
}

- (void)addValueOrEmpty:(NSObject *)value
                 forKey:(NSString *)key
           toDictionary:(NSMutableDictionary *)dictionary {
    if (nil != value) {
        if ([value isKindOfClass:[NSString class]]) {
            [dictionary setObject:[NSString stringWithFormat:@"%@", value]
                           forKey:key];
        } else if ([value isKindOfClass:[NSNumber class]]) {
            [dictionary setObject:[NSString stringWithFormat:@"%@", [((NSNumber *)value) stringValue]]
                           forKey:key];
        } else {
            [dictionary setObject:@"" forKey:key];
        }
    } else {
        [dictionary setObject:@"" forKey:key];
    }
}

@end
