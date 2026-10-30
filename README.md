# Unity Top-Down Camera

A small overhead camera for strategy and tower-defense games. It is not a full strategy constructor: it
pans, zooms and stays inside the map, and that is all.

- **Pan:** the engine's `Move` action (W A S D or the left stick) and, optionally, the screen edge.
- **Zoom:** the mouse wheel changes the distance to the ground between `MinDistance` and `MaxDistance`.
- **Bounds:** the focus point stays inside `Bounds` (a rectangle on the ground plane, x and z).
- **Screen to ground:** `TryGroundPoint(screenPosition, out point)` for picking a spot or a pad.

All input comes through `3d-unity-input`. Put `OverheadCamera` on a camera, set `Focus`, `Bounds` and the
distances, and call `Snap()` after changing them in code.
