<img src="Assets/CabinetIcon.png" width="88" alt="Capy Nap with a duck on its head">

# Claw & Effect

**[Play in your browser](https://nearbycoder.github.io/claw-and-effect/)** · **[Download the game](https://github.com/nearbycoder/claw-and-effect/releases/latest)** · **[See all 300 toys](docs/toys/README.md)**

Start with an 11 cm claw and a little yellow duck. Build up to a claw big enough to lift King Capy. Try to keep his crown on.

![A tiny claw hovers over Puddle Duck, surrounded by plushies in Cotton Cove](docs/cotton-cove.png)

A free single-player 3D arcade game by Nearby Coder. Six cabinets hold **300 different plush toys**, each with its own model, name, album note and collision shape. Classic, Sorbet and Gilded finishes give you 900 color stamps to chase. The pile stays stocked with 64 prizes, including rolling bonus capsules.

A focused trip through the six cabinets takes about two hours in our [simulated playtests](docs/build.md#tests). A more leisurely run takes three to four hours. Progress saves automatically on this device.

## Your first grab

1. Aim at the duck. Click or tap the middle of a toy, or drag the claw over it.
2. Press **Drop**. As you lift, press **Squeeze** when the marker crosses the gold band. A good squeeze can save a loose grip and earns extra coins.
3. Tap the **bag**. Sell prizes to grow your claw, or trade them for a buddy magnet, sticky pads or a whole new shower of prizes. Your album keeps the stamps.
4. If a giant blocks your path, **nudge** it for free. A toy that tumbles into the chute on its own counts as a catch if it fits your claw.
5. Catch the giant on the gold album tag and 17 other different toys in each cabinet. Finish Dream Parade to win. Keep playing for the golden claw at 300.

Each drop costs one token. You get one every nine seconds of play. At zero, tap **Refill** for four free tokens. There are no purchases, ads or timed lockouts.

![A larger claw lifting Capy Nap during a timed squeeze](docs/capy-nap.png)

## Around the arcade

| The prize counter | The sticker album |
|---|---|
| [![Capy runs the upgrade shop](docs/prize-shop.png)](docs/prize-shop.png) | [![Numbered plush stickers, giant badges and color stamps](docs/album.png)](docs/album.png) |
| **Cabinet tour** | **Toy viewer** |
| [![Six illustrated cabinet postcards](docs/tour.png)](docs/tour.png) | [![Puddle Duck on the rotating display](docs/puddle-duck.png)](docs/puddle-duck.png) |

Tap the bell by your tokens to give up to three prizes rare colors. One turns gold and trades for four times its usual price. The other two turn sorbet and trade for double.

## Controls

| Action | Keyboard and mouse | Touch |
| --- | --- | --- |
| Move in depth and across the pile | WASD, arrows, click or drag | Tap or drag |
| Fine aim | Hold Shift while moving | Drag a short distance |
| Drop, squeeze, nudge or refill | Space or Enter | Action button |
| Toggle overhead view | C or camera button | Camera button |
| Orbit the camera | Q / E or right-drag | Use the camera button for a second angle |
| Shop and powers | B | Bag or coin counter |
| Album and toy viewer | Tab, then drag a model | Book, then drag a model |
| Cabinets | M | Cabinet name |
| Help, pause and settings | H, P or Escape | Order or gear |

Grip assist gives you more time and squeezes automatically if you leave it alone. Reduced motion steadies the camera. Open a toy in the album to aim at it or request it with the next refill.

## On a phone

Play upright or sideways. In portrait, the controls sit below the pile, the upgrade cards stack, and every pair of stickers shares a row. Turning your phone keeps your current tab, toy and grip timing.

<p align="center">
  <img src="docs/phone-shop.png" width="31%" alt="Upgrade costs and progress in the portrait prize shop">
  <img src="docs/phone-album.png" width="31%" alt="The two-column sticker album in portrait">
  <img src="docs/phone-viewer.png" width="31%" alt="Puddle Duck’s portrait, color stamps and trade prices">
</p>

## Where to play

- **Browser** — [GitHub Pages](https://nearbycoder.github.io/claw-and-effect/). In Download, choose **Save for offline play** to keep the game on this device.
- **Windows** — [64-bit ZIP](https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-Windows.zip). Extract the folder and run **Claw & Effect.exe** alongside its data folder.
- **macOS** — [Universal ZIP](https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-macOS.zip) for Intel and Apple silicon. The app is locally signed and unnotarized. The browser edition is available if macOS declines to open it.
- **Linux** — [x86-64 archive](https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-Linux.tar.gz). Extract it and run `./ClawAndEffect.x86_64` from the extracted directory.
- **Android** — [Signed APK](https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-Android.apk) for ARM devices with Android 8 or later.
- **iPhone and iPad** — Open the browser edition in Safari and choose **Share → Add to Home Screen**. The [unsigned iOS IPA](https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-iOS-unsigned.ipa) needs your own signing and provisioning. There is also an [Apple silicon Simulator build](https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-iOS-Simulator.zip) for Xcode.

Progress saves locally, including the positions of toys in the cabinet. Browsers, profiles and native apps have separate saves. Clearing browser data removes that browser's progress.

## Make your own build

Open the project in **Unity 6000.3.29f1**, open `Assets/Scenes/Arcade.unity` and press Play. The editable Blender library and the generated game resources are included. See the [build and test notes](docs/build.md) for the Blender pipeline, platform builds and accelerated campaign tests.

The game is free to play. [Lilita One](Assets/Resources/Fonts/Lilita/OFL.txt) by Juan Montoreano and [Nunito](Assets/Resources/Fonts/OFL.txt) by the Nunito Project authors are included under the SIL Open Font License.
