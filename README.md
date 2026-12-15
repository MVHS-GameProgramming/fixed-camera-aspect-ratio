# Fixed Camera Aspect Ratio

`FixedCameraAspectRatio` keeps a camera's view at a selected shape, such as **16:9**, even if the game window is resized.

For example, a 16:9 game played in a 4:3 window will have unused space above and below the camera view (letterboxing) instead of showing more of the level.

## How to use it

1. Select your **Main Camera** in the Hierarchy.
2. Add the **Fixed Camera Aspect Ratio** component to the camera.
3. Choose an **Aspect Ratio** in the Inspector (usually **W16_H9**).
4. Press **Play** and try resizing the Game view or game window.

The script adjusts the camera's viewport. It does **not** change the monitor's resolution.


## Use for 2D projects

For most 2D projects, select your camera and set **Projection → Orthographic**.

**Orthographic Size is half the height of the visible world, measured in Unity units.** It is *not* the width, the pixel resolution, or the aspect ratio.

If you want a background image to fill the camera vertically, and its Transform scale is `(1, 1, 1)`:

```
Orthographic Size = Image Height in Pixels / (Pixels Per Unit × 2)
```

**Example:** A 1920 × 1080 background imported at 100 Pixels Per Unit:

```
1080 / (100 × 2) = 5.4
```

Set the Camera's **Size to 5.4**. At 16:9, this gives a visible area of **19.2 × 10.8 Unity units**, which matches that sprite at 100 Pixels Per Unit.

For this to fit correctly, the background also needs to be **16:9**, centered in the camera, and not resized. If you scale the background, adjust the camera size to match.

**You do not always need Size = 5.4.** For a game without a full-screen image, choose the Size based on how much of the level you want the player to see.

## Important limitations

- **Only the camera viewport is restricted.** The script does not resize background sprites or other GameObjects.
- **Unused screen areas can appear as bars.** The script does not automatically decorate those areas; their appearance can depend on your camera/rendering setup.
- **Screen Space – Overlay UI is not restricted by the camera viewport.** UI can still appear in the unused areas. Use a **Screen Space – Camera** Canvas or another UI layout approach if the UI must stay inside the camera view.
- **Other cameras are not automatically controlled.** If your scene uses multiple cameras, configure them separately.
- **The camera's Size or FOV still matters.** Locking the aspect ratio controls the *shape* of the view, not how zoomed-in it is.
