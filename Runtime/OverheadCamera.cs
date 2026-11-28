using ITKamianets.Engine.Input;
using UnityEngine;

namespace ITKamianets.Engine.TopDown
{
	/// <summary>
	/// An overhead camera that looks down at the ground at a fixed angle from a distance you can zoom.
	/// Pan with the move keys or the screen edge, zoom with the wheel; the point it looks at never leaves
	/// <see cref="Bounds"/>.
	/// </summary>
	[RequireComponent(typeof(Camera))]
	public sealed class OverheadCamera : MonoBehaviour
	{
		/// <summary>The ground point in the middle of the screen.</summary>
		public Vector3 Focus = Vector3.zero;

		/// <summary>Where the focus may go: x, y = ground x and z of the corner, width and height along x and z.</summary>
		public Rect Bounds = new Rect(-50f, -50f, 100f, 100f);

		[Range(20f, 89f)] public float Pitch = 58f;
		public float Yaw;
		public float MinDistance = 14f;
		public float MaxDistance = 48f;
		public float Distance = 32f;

		public float PanSpeed = 28f;
		/// <summary>Pans when the pointer touches the screen edge.</summary>
		public bool EdgePan = true;
		public float EdgePixels = 14f;
		public float ZoomStep = 4f;
		public float Smoothing = 12f;

		Vector3 _focus;
		float _distance;
		bool _snapped;

		void OnEnable() => Snap();

		/// <summary>Jumps to <see cref="Focus"/> and <see cref="Distance"/> without easing.</summary>
		public void Snap()
		{
			_focus = Clamp(Focus);
			_distance = Mathf.Clamp(Distance, MinDistance, MaxDistance);
			Apply();
			_snapped = true;
		}

		void LateUpdate()
		{
			if (!_snapped) Snap();
			var input = EngineInput.Default;
			var dt = Time.unscaledDeltaTime;

			var pan = input.Player.Map.enabled ? input.Player.Move.ReadValue<Vector2>() : Vector2.zero;
			// Only a mouse pans at the edge: a finger lifted near the edge leaves its last position behind, which would pan forever.
			if (EdgePan && Application.isFocused && Screen.width > 0 && input.Scheme == InputScheme.KeyboardMouse)
			{
				var pointer = input.UI.Point.ReadValue<Vector2>();
				// (0, 0) is what an unmoved mouse reports before the first movement, so it is not "at the edge".
				if (pointer != Vector2.zero && pointer.x >= 0f && pointer.y >= 0f && pointer.x <= Screen.width && pointer.y <= Screen.height)
				{
					if (pointer.x < EdgePixels) pan.x -= 1f;
					else if (pointer.x > Screen.width - EdgePixels) pan.x += 1f;
					if (pointer.y < EdgePixels) pan.y -= 1f;
					else if (pointer.y > Screen.height - EdgePixels) pan.y += 1f;
				}
			}
			if (pan.sqrMagnitude > 1f) pan.Normalize();

			var scroll = input.UI.ScrollWheel.ReadValue<Vector2>().y;
			if (Mathf.Abs(scroll) > 0.01f) Distance = Mathf.Clamp(Distance - Mathf.Sign(scroll) * ZoomStep, MinDistance, MaxDistance);

			// Pan faster when zoomed out, so a screen's worth of ground takes the same time to cross.
			var right = Quaternion.Euler(0f, Yaw, 0f) * Vector3.right;
			var forward = Quaternion.Euler(0f, Yaw, 0f) * Vector3.forward;
			Focus = Clamp(Focus + (right * pan.x + forward * pan.y) * (PanSpeed * (_distance / 32f) * dt));

			var k = 1f - Mathf.Exp(-Smoothing * dt);
			_focus = Vector3.Lerp(_focus, Focus, k);
			_distance = Mathf.Lerp(_distance, Mathf.Clamp(Distance, MinDistance, MaxDistance), k);
			Apply();
		}

		void Apply()
		{
			var rotation = Quaternion.Euler(Pitch, Yaw, 0f);
			transform.SetPositionAndRotation(_focus - rotation * Vector3.forward * _distance, rotation);
		}

		Vector3 Clamp(Vector3 point)
		{
			point.x = Mathf.Clamp(point.x, Bounds.xMin, Bounds.xMax);
			point.z = Mathf.Clamp(point.z, Bounds.yMin, Bounds.yMax);
			point.y = 0f;
			return point;
		}

		/// <summary>The point on the ground (y = 0) under a screen position. False when the ray points away from the ground.</summary>
		public bool TryGroundPoint(Vector2 screenPosition, out Vector3 point)
		{
			var camera = GetComponent<Camera>();
			var ray = camera.ScreenPointToRay(screenPosition);
			var ground = new Plane(Vector3.up, Vector3.zero);
			if (ground.Raycast(ray, out var enter))
			{
				point = ray.GetPoint(enter);
				return true;
			}
			point = default;
			return false;
		}
	}
}
