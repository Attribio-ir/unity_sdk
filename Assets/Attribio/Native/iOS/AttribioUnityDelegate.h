//
//  AttribioUnityDelegate.h
//  Attribio SDK
//
//  Created by Uglješa Erceg (@uerceg) on 5th December 2016.
//

#import <AttribioSdk/AttribioSdk.h>
#import "AttribioUnity.h"

/**
 * @brief The main interface to Attribio Unity delegate. Used to do callback methods swizzling where needed.
 */
@interface AttribioUnityDelegate : NSObject<AttribioDelegate>

/**
 * @brief Boolean indicating whether deferred deep link should be launched by SDK or not.
 */
@property (nonatomic) BOOL shouldLaunchDeferredDeeplink;

@property (nonatomic) AttribioDelegateAttributionCallback attributionCallback;
@property (nonatomic) AttribioDelegateEventSuccessCallback eventSuccessCallback;
@property (nonatomic) AttribioDelegateEventFailureCallback eventFailureCallback;
@property (nonatomic) AttribioDelegateSessionSuccessCallback sessionSuccessCallback;
@property (nonatomic) AttribioDelegateSessionFailureCallback sessionFailureCallback;
@property (nonatomic) AttribioDelegateDeferredDeeplinkCallback deferredDeeplinkCallback;
@property (nonatomic) AttribioDelegateRemoteTriggerCallback remoteTriggerCallback;
@property (nonatomic) AttribioDelegateSkanUpdatedCallback skanUpdatedCallback;
@property (nonatomic) AttribioDelegateThirdPartySharingSettingsChangedCallback thirdPartySharingSettingsChangedCallback;

/**
 * @brief Get instance of the AttribioUnityDelegate with properly swizzled callback methods.
 *
 * @param attributionCallback           Attribution callback function pointer.
 * @param eventSuccessCallback          Event success callback function pointer.
 * @param eventFailureCallback          Event failure callback function pointer.
 * @param sessionSuccessCallback        Session success callback function pointer.
 * @param sessionFailureCallback        Session failure callback function pointer.
 * @param deferredDeeplinkCallback      Deferred deep link callback function pointer.
 * @param remoteTriggerCallback         Remote trigger callback function pointer.
 * @param skanUpdatedCallback           SKAdNetwork conversion value update callback function pointer.
 * @param thirdPartySharingSettingsChangedCallback  Third party sharing settings changed callback function pointer.
 * @param shouldLaunchDeferredDeeplink  Indicator whether SDK should launch deferred deep link by default or not.
 *
 * @return AttribioUnityDelegate object instance with properly swizzled callback methods.
 */
+ (id)getInstanceWithAttributionCallback:(AttribioDelegateAttributionCallback)attributionCallback
                    eventSuccessCallback:(AttribioDelegateEventSuccessCallback)eventSuccessCallback
                    eventFailureCallback:(AttribioDelegateEventFailureCallback)eventFailureCallback
                  sessionSuccessCallback:(AttribioDelegateSessionSuccessCallback)sessionSuccessCallback
                  sessionFailureCallback:(AttribioDelegateSessionFailureCallback)sessionFailureCallback
                deferredDeeplinkCallback:(AttribioDelegateDeferredDeeplinkCallback)deferredDeeplinkCallback
                   remoteTriggerCallback:(AttribioDelegateRemoteTriggerCallback)remoteTriggerCallback
                     skanUpdatedCallback:(AttribioDelegateSkanUpdatedCallback)skanUpdatedCallback
thirdPartySharingSettingsChangedCallback:(AttribioDelegateThirdPartySharingSettingsChangedCallback)thirdPartySharingSettingsChangedCallback
            shouldLaunchDeferredDeeplink:(BOOL)shouldLaunchDeferredDeeplink;

@end
