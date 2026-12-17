# AI.md: 3d-unity-topdown-camera (for coding agents)

`com.itkamianets.3d-unity-topdown-camera` is a small overhead camera for strategy and tower-defense games on the IT-Kamianets 3D Engine: pan, zoom,
map bounds and screen-to-ground. It is not a strategy constructor. It depends on `3d-unity-input`
(`com.itkamianets.3d-unity-input`, declared in `package.json`). Namespace and assembly `ITKamianets.Engine.TopDown`
(Runtime only; the asmdef references `ITKamianets.Engine.Input` and `Unity.InputSystem`). Unity 6000.6. Version
in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/OverheadCamera.cs` | `sealed class OverheadCamera : MonoBehaviour` (`[RequireComponent(typeof(Camera))]`). Public fields: `Focus` (Vector3), `Bounds` (Rect: x, y are the ground x and z of the corner, width and height along x and z; default -50, -50, 100, 100), `Pitch` (20..89, default 58), `Yaw`, `MinDistance` (14), `MaxDistance` (48), `Distance` (32), `PanSpeed` (28), `EdgePan` (true), `EdgePixels` (14), `ZoomStep` (4), `Smoothing` (12). Methods: `Snap()` (jump to `Focus` and `Distance` without easing), `TryGroundPoint(Vector2 screenPosition, out Vector3 point)` (the point on the ground, y = 0, under a screen position; false when the ray points away from it). |
| `Runtime/ITKamianets.Engine.TopDown.asmdef` | The Runtime assembly; references `ITKamianets.Engine.Input` and `Unity.InputSystem`. |

## Usage rules

- Put `OverheadCamera` on the camera, set `Focus`, `Bounds` and the distances, and call `Snap()` after changing
  them from code; `OnEnable` snaps once.
- All input comes from `EngineInput.Default` (`3d-unity-input`): `Player.Move` pans, `UI.Point` gives the edge,
  `UI.ScrollWheel` zooms. Do not read `UnityEngine.Input` or add another input path here.
- Pan and zoom run in `LateUpdate` on `Time.unscaledDeltaTime`, so the camera still moves while the game is paused.
- This package depends only on `3d-unity-input`; never add a game concept or another `3d-unity-*` package.

## Traps

- The focus is always on the ground plane: `Clamp` forces `y = 0`, and `Bounds` limits x and z only.
- Edge panning works only with the keyboard and mouse scheme (`InputScheme.KeyboardMouse`), only while the application
  is focused, and ignores a pointer at exactly (0, 0) (an unmoved mouse reports it). Set `EdgePan = false` for games
  that pan with something else.
- `Distance` is clamped to `MinDistance..MaxDistance`; pan speed scales with the current distance (relative to 32).
- `TryGroundPoint` uses `GetComponent<Camera>()` on every call and the plane `y = 0`: ground that is not at height 0
  is not picked correctly.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
