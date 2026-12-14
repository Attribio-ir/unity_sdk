# Attribio SDK for Unity

The [Attribio](https://attribio.ir) SDK supports Android and iOS players built
with Unity 2022.3 or later.

## Installation

In Unity Package Manager, choose **Add package from disk** and select
`Assets/Attribio/package.json` from this directory. Install External Dependency
Manager for Unity (EDM4U) to resolve the Android library and iOS pod declared
in `Assets/Attribio/Native/Editor/Dependencies.xml`.

The Android build needs `com.attribio.sdk:attribio-android:5.7.0` built from an
Attribio Android SDK revision that supports analytics events. To build it from
this checkout, save the following as a Gradle init script named
`unsigned-local.gradle`:

```groovy
gradle.projectsEvaluated {
    gradle.rootProject.findProject(':sdk-core').signing.required = false
}
```

From `../android/Attribio`, run
`./gradlew --init-script /path/to/unsigned-local.gradle :sdk-core:publishToMavenLocal`.
Add `mavenLocal()` to the Unity Android build's Gradle repositories. The iOS
dependency is Attribio 5.8.0.

## Usage

Place the Attribio prefab in your first scene for automatic Android deep-link
handling. Keep **Start Manually** enabled and initialize with the app ID from
the Attribio dashboard.

```csharp
using AttribioSdk;
using System.Collections.Generic;

Attribio.InitSdk(new AttribioConfig("APP_ID", AttribioEnvironment.Production));
Attribio.TrackPageView("home");
Attribio.TrackCustomEvent("EVENT_ID");
Attribio.TrackAnalyticsEvent("TAG_ID", new Dictionary<string, string>
{
    { "level", "1" },
});
```

Pass page names, custom event IDs and analytics tag IDs as strings. Analytics
events are recorded on Android. Configure the app's URL schemes or associated
domains in the platform project to receive deep links.

## License

Distributed under the [MIT license](LICENSE).
