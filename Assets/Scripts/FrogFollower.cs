using UnityEngine;

public class FrogFollower : MonoBehaviour
{
	public Transform target;
	public float speed = 3f;
	public float followDistance = 1.5f;

	void Update()
	{
		float d = Vector2.Distance(transform.position, target.position);
		if (d > followDistance)
			transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
	}
}
