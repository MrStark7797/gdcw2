using UnityEngine;

public class StoryTrigger : MonoBehaviour
{
	public StoryEngine engine;
	public string triggerId;

	void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player")) engine.TriggerReached(triggerId);
	}
}
