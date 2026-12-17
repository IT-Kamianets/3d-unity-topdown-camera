# Unity Top-Down Camera

A small overhead camera for strategy and tower-defense games. It is not a full strategy constructor: it
pans, zooms and stays inside the map, and that is all.

- **Pan:** the engine's `Move` action (W A S D or the left stick) and, optionally, the screen edge.
- **Zoom:** the mouse wheel changes the distance to the ground between `MinDistance` and `MaxDistance`.
- **Bounds:** the focus point stays inside `Bounds` (a rectangle on the ground plane, x and z).
- **Screen to ground:** `TryGroundPoint(screenPosition, out point)` for picking a spot or a pad.

All input comes through `3d-unity-input`. Put `OverheadCamera` on a camera, set `Focus`, `Bounds` and the
distances, and call `Snap()` after changing them in code.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-topdown-camera.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-topdown-camera": "https://github.com/IT-Kamianets/3d-unity-topdown-camera.git#v0.2.0"
  }
}
```

The versions are the tags `v0.2.0`, `v<next>` and so on, listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-topdown-camera/releases) with their changelog. Unity needs 6000.6 or newer. It depends on `com.itkamianets.3d-unity-input` (see `package.json`): Unity does not resolve a git URL dependency of a git URL package, so add `3d-unity-input` to `Packages/manifest.json` of the game too, at the engine release that matches.
