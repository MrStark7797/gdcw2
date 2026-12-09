using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(300)]
public class HawkStrike : MonoBehaviour
{
	public StoryEngine engine;
	public StoryNode strikeNode;
	public Transform mouse;
	public Transform frog;
	public Sprite shadowSprite;

	public float swoopTime = 1.4f;
	public float liftTime = 3f;
	public float liftAccel = 5f;
	public float shadowWidth = 8f;
	public float dangleGap = 1.4f;

	SpriteRenderer shadow;
	bool running, takeMouse, waiting;
	float t;
	Vector2 frogStart;

	void Start()
	{
		if (engine == null) engine = FindObjectOfType<StoryEngine>();
		engine.NodeEntered += OnNode;

		var go = new GameObject("StrikeShadow");
		go.transform.SetParent(transform, false);
		shadow = go.AddComponent<SpriteRenderer>();
		shadow.sprite = shadowSprite != null ? shadowSprite : MakeEllipse();
		shadow.sortingOrder = 4;
		shadow.enabled = false;
	}

	void OnDestroy()
	{
		if (engine != null) engine.NodeEntered -= OnNode;
	}

	void OnNode(StoryNode node, List<ChoiceView> choices)
	{
		if (node != strikeNode || running) return;
		waiting = true;
	}

	void BeginStrike()
	{
		running = true;
		t = 0f;
		takeMouse = engine.State.Get("cordTied") == 1 && engine.State.Get("cordCut") == 0;
		frogStart = frog.position;

		var old = GameObject.Find("HawkShadow");
		if (old != null) old.SetActive(false);
		shadow.enabled = true;
	}

	void LateUpdate()
	{
		if (waiting && !SkillCheckManager.Busy)
		{
			waiting = false;
			BeginStrike();
		}

		if (!running) return;
		t += Time.deltaTime;

		float baseScale = shadowWidth / shadow.sprite.bounds.size.x;

		if (t < swoopTime)
		{
			float k = Mathf.SmoothStep(0f, 1f, t / swoopTime);
			Vector2 from = frogStart + new Vector2(-8f, 4f);
			Vector2 p = Vector2.Lerp(from, frogStart + new Vector2(0f, -0.3f), k);
			shadow.transform.position = new Vector3(p.x, p.y, 0f);
			shadow.transform.localScale = Vector3.one * baseScale * Mathf.Lerp(1.8f, 1f, k);
			shadow.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.1f, 0.75f, k));
			frog.position = new Vector3(frogStart.x + Mathf.Sin(t * 40f) * 0.05f * k, frogStart.y, frog.position.z);
			return;
		}

		float u = t - swoopTime;
		float lift = 0.5f * liftAccel * u * u;

		frog.position = new Vector3(frogStart.x, frogStart.y + lift, frog.position.z);

		if (takeMouse)
		{
			float sway = Mathf.Sin(u * 6f) * 0.3f;
			mouse.position = new Vector3(frogStart.x + sway, frogStart.y + lift - dangleGap, mouse.position.z);
		}

		shadow.transform.position = new Vector3(frogStart.x + u * 2f, frogStart.y - 0.3f, 0f);
		shadow.transform.localScale = Vector3.one * baseScale * Mathf.Lerp(1f, 0.4f, u / liftTime);
		shadow.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.75f, 0f, u / liftTime));

		if (u >= liftTime)
		{
			running = false;
			shadow.enabled = false;
			frog.gameObject.SetActive(false);
			if (takeMouse) mouse.gameObject.SetActive(false);
		}
	}

	static Sprite MakeEllipse()
	{
		int s = 64;
		var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
		tex.filterMode = FilterMode.Bilinear;
		for (int y = 0; y < s; y++)
			for (int x = 0; x < s; x++)
			{
				float dx = (x - s / 2f) / (s / 2f);
				float dy = (y - s / 2f) / (s / 2f);
				float a = Mathf.Clamp01(1.4f - Mathf.Sqrt(dx * dx + dy * dy) * 1.4f);
				tex.SetPixel(x, y, new Color(0, 0, 0, a));
			}
		tex.Apply();
		return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
	}
}
