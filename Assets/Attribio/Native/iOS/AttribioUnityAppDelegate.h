//
//  AttribioUnityAppDelegate.h
//  Attribio SDK
//
//

/**
 * @brief The interface to Attribio App Delegate. Used to do callback methods swizzling for deep linking.
 */
@interface AttribioUnityAppDelegate : NSObject

/**
 * @brief Swizzle AppDelegate deep linking callbacks.
 */
+ (void)swizzleAppDelegateCallbacks;

@end
