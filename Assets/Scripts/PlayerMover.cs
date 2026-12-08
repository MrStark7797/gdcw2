using UnityEngine;

public class PlayerMover : MonoBehaviour
{
	public StoryEngine engine;
	public float speed = 4f;
	public GameObject panel;

	void Update()
	{
		if (panel != null && panel.activeSelf) return;
		var dir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
		transform.position += (Vector3)(dir * speed * Time.deltaTime);
	}
}
