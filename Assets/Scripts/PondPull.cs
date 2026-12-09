using UnityEngine;

[DefaultExecutionOrder(200)]
public class PondPull : MonoBehaviour
{
	public StoryEngine engine;
	public StoryNode struggleNode;
	public Transform mouse;
	public Transform frog;
	public Transform pondCenter;

	public float pullSpeed = 2.4f;
	public float mouseOffsetX = 1.4f;
	public float bobAmount = 0.06f;
	public float bobSpeed = 3f;
	public float waterRadius = 2.5f;
	public Color waterTint = new Color(0.65f, 0.85f, 1f, 1f);

	bool active, inWater;
	Vector2 fp, mp;
	SpriteRenderer mouseSr, frogSr;
	Color mouseBase = Color.white, frogBase = Color.white;

	void Start()
	{
		if (engine == null) engine = FindObjectOfType<StoryEngine>();
		mouseSr = mouse.GetComponent<SpriteRenderer>();
		frogSr = frog.GetComponent<SpriteRenderer>();
		if (mouseSr != null) mouseBase = mouseSr.color;
		if (frogSr != null) frogBase = frogSr.color;
	}

	void LateUpdate()
	{
		if (engine == null || pondCenter == null) return;

		bool want = struggleNode != null && engine.Current == struggleNode
					&& engine.State.Get("cordCut") == 0;

		if (want && !active)
		{
			active = true;
			fp = frog.position;
			mp = mouse.position;
		}
		if (!want) active = false;

		if (active)
		{
			Vector2 fc = pondCenter.position;
			Vector2 mc = fc - new Vector2(mouseOffsetX, 0f);
			float step = pullSpeed * Time.deltaTime;

			fp = Vector2.MoveTowards(fp, fc, step);
			mp = Vector2.MoveTowards(mp, mc, step);

			bool arrived = (fp - fc).sqrMagnitude < 0.01f && (mp - mc).sqrMagnitude < 0.01f;
			float bob = arrived ? Mathf.Sin(Time.time * bobSpeed) * bobAmount : 0f;
			float bob2 = arrived ? Mathf.Sin(Time.time * bobSpeed + 1.3f) * bobAmount : 0f;

			frog.position = new Vector3(fp.x, fp.y + bob, frog.position.z);
			mouse.position = new Vector3(mp.x, mp.y + bob2, mouse.position.z);

			if (Vector2.Distance(fp, fc) < waterRadius) inWater = true;
		}

		if (mouseSr != null) mouseSr.color = inWater ? waterTint : mouseBase;
		if (frogSr != null) frogSr.color = inWater ? waterTint : frogBase;
	}
}
