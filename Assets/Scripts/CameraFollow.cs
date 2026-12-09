using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	public Transform target;
	public float smoothTime = 0.15f;
	public float minX = -10f;
	public float maxX = 10f;
	public float fixedY = 0f;

	Vector3 velocity;

	void LateUpdate()
	{
		if (target == null) return;

		float x = Mathf.Clamp(target.position.x, minX, maxX);
		Vector3 goal = new Vector3(x, fixedY, -10f);
		transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
	}
}
