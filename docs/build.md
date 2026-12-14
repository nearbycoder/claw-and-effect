# Building Claw & Effect

The checked-in scene, meshes, audio and album atlas are ready for Unity. Open this repository with Unity 6000.3.29f1 and load `Assets/Scenes/Arcade.unity`. The scene starts with one bootstrap object. Press Play to build the cabinet, camera, UI and pile.

## Source map

- `Assets/Scripts/Arcade.cs` drives the playable claw, from approach through release.
- `PrizeBed.cs` runs PhysX at 60 Hz, even when the render rate changes. Each plush has a rigid body, a convex hull and a mass based on volume. The fingers have moving pad colliders. The grip takes control of a held toy and gives it back to the solver on a slip.
- `Stock.cs` keeps 64 prizes in play, favors new finds and routes requested toys through the refill hatch. `Opening.json` is a settled opening pile from the same simulation.
- `Run.cs` contains upgrade costs, trading, discovery stamps, tokens and cabinet milestones. `GameHud.cs` draws the in-game controls. `Panels.cs` fits overlays to the display and handles transitions.
- `Shop.cs`, `Album.cs`, `Cabinets.cs`, `Showtime.cs` and `Options.cs` build the individual menus. `ArcadeCraft.cs` and the shaders in `Assets/Resources/Shaders` draw the cloth, paper, enamel, stars, stitches and tactile buttons.
- `Art/PlushPanic.blend` contains the editable Blender library. The parametric model definitions live in `Art/sculpt.py`, `Art/toys/`, `Art/families.py`, `Art/decor.py` and `Art/interface.py`.
- `Site/` contains the browser interface, install manifest and opt-in offline support.

## Regenerate assets

The release was made with Blender 5.3.1, Unity 6000.3.29f1 and Xcode 27.2 on macOS. The shell commands below run from the repository root. Put Blender on the path. Set `UNITY` to the editor executable if the local Unity Hub installation differs from the default in `Tools/unity`.

```sh
Tools/sculpt
Tools/icons
uv run Art/music.py
Tools/check
```

`Tools/sculpt` replaces the generated Blender library, compact mesh archive and C# catalog. Keep manual Blender edits in a separate file or change the corresponding generator. Preserve existing toy IDs for save compatibility. The export compares quantized vertex positions, checks names and descriptions and builds the collision hulls. `Tools/icons` renders the portraits, 36 interface pins and six cabinet postcards with the in-game shaders. Run `Tools/icons --menus` to refresh just the pins and postcards. The index in `Emblems.cs` and the sprite positions in `Site/arcade.css` use the same six-column sheet. The music script synthesizes the original score and sound effects.

## Build players

Install Unity Hub support for each target. Run one Unity build at a time with the project closed in the editor. The Mac test tools require Metal. For Android, use the matching Unity SDK, NDK and OpenJDK modules. For iOS, install Xcode and the iOS SDK.

```sh
Tools/unity StandaloneOSX Mac
Tools/unity StandaloneWindows64 Windows
Tools/unity StandaloneLinux64 Linux
Tools/unity WebGL Web
Tools/site
Tools/unity Android Android
Tools/sign-android
Tools/unity iOS Simulator
Tools/xcode Simulator
Tools/unity iOS Ios
Tools/xcode iOS
Tools/package
```

- `Tools/site` uses Python 3 and either macOS sips or ImageMagick. It verifies the compressed Unity output, gives each build file a content-specific URL and writes a static site to `Builds/Pages`. Publish this directory at the root of the Pages branch, including `.nojekyll`. The game needs an HTTP origin. Offline installation also needs a secure context.
- `Tools/sign-android` generates a private local certificate on first use. Override the location with `CLAW_ANDROID_KEYS`. Store that directory privately and back it up. Updates require the same key. The release script verifies APK signatures, alignment and both ARM libraries.
- `Tools/xcode` builds for the simulator or a physical device without signing. For a personal iPhone build, open `Builds/iOS/Unity-iPhone.xcodeproj`, select the Unity-iPhone target, choose your development team in Signing & Capabilities, set an available bundle identifier, choose your device and run from Xcode. Public App Store or TestFlight distribution requires a separate submission.
- `Tools/package` produces six archives and a SHA-256 manifest in `Builds/Release`. It uses an ad hoc signature on macOS and leaves the iOS device IPA unsigned. A separately signed and notarized Mac app requires the publisher's Apple credentials.

## Tests

```sh
Tools/check
CLAW_ALBUM=1 Tools/check --run
Tools/simulate --run active-609 casual-233 collector-619
Tools/simulate --run active-2822 casual-5138 collector-1908
```

Tests compile in a separate `Builds/Tests` player. Game releases do not include the test controller. `Tools/check` exercises the actual scene, signs off the starter duck and capybara, pushes a giant onto the pile, verifies gravity and chute catches, checks each rush, rotates toys, tests requests, reloads a saved pile and verifies the 300th unlock. It also taps the play screen and shop, buys each upgrade, checks the trade costs, switches cabinets and exercises the settings and restart prompt. Screenshots and six numbered collection sheets go to `TestData`. The rotation check turns the screen with a menu open and midway through a lift, verifies that the camera reframes, and finishes the squeeze. The separate album run opens every sticker page and all 900 colored 3D models at both 844 × 390 and 390 × 844. Truncated labels fail the test.

The accelerated campaign runner uses the same claw movement, economy and physics. The active profile allows 0.95–2.25 seconds of aiming per turn and tries to time the squeeze 81% of the time. The casual profile allows 3–7.25 seconds and aims for the band 31% of the time. Both include simulated menu time. The collector uses the request feature to find all 50 toys in a cabinet before advancing.

### Version 1.1.1

These six simulated runs reached level 54. Each collector finished with all 300 toys. The times below include aiming and menu time, rounded to the nearest minute.

| Profile | Seed | Estimated time to finish | Unique toys |
| --- | ---: | ---: | ---: |
| Active | 609 | 1 h 58 min | 282 |
| Active | 2822 | 1 h 58 min | 283 |
| Casual | 233 | 3 h 49 min | 282 |
| Casual | 5138 | 3 h 45 min | 282 |
| Collector | 619 | 1 h 58 min | 300 |
| Collector | 1908 | 1 h 57 min | 300 |

The [full results](playtests.csv) include every cabinet from 14 runs across three releases. Filter by `version`, `profile` and `seed` to follow a run. The `totalSeconds` column includes the time spent in earlier cabinets. The seed controls the simulated player’s decisions. Toys can settle differently on each run.

These are pacing estimates. Real playtimes depend on aim, strategy and the pile. The story clock stops at the finale and you can keep filling the album afterward.
