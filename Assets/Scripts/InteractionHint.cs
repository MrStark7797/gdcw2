using UnityEngine;

public class InteractionHint : MonoBehaviour
{
	public Color glowColor = new Color(1f, 0.95f, 0.5f, 1f);
	public float baseAlpha = 0.25f;
	public float nearAlpha = 0.6f;
	public float pulseSpeed = 2f;
	public float pulseAmount = 0.08f;
	public float nearDistance = 4f;
	public bool hideAfterEnter = true;

	SpriteRenderer glow;
	Transform player;
	bool used;

	void Start()
	{
		var col = GetComponent<BoxCollider2D>();
		Vector2 size = col != null ? col.size : new Vector2(2f, 2f);

		var go = new GameObject("Glow");
		go.transform.SetParent(transform, false);
		glow = go.AddComponent<SpriteRenderer>();
		glow.sprite = MakeGlow();
		glow.sortingOrder = 2;
		go.transform.localScale = new Vector3(size.x * 1.2f, size.y * 0.8f, 1f);

		var p = GameObject.FindGameObjectWithTag("Player");
		if (p != null) player = p.transform;
	}

	void Update()
	{
		if (glow == null) return;
		if (used) { glow.enabled = false; return; }

		float d = player != null ? Vector2.Distance(player.position, transform.position) : 99f;
		float near = Mathf.Clamp01(1f - d / nearDistance);
		float a = Mathf.Lerp(baseAlpha, nearAlpha, near);
		a += Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

		var c = glowColor;
		c.a = Mathf.Clamp01(a);
		glow.color = c;
	}

	void OnTriggerEnter2D(Collider2D other)
	{
		if (hideAfterEnter && other.CompareTag("Player")) used = true;
	}

	static Sprite MakeGlow()
	{
		int s = 64;
		var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
		tex.filterMode = FilterMode.Bilinear;
		tex.wrapMode = TextureWrapMode.Clamp;
		for (int y = 0; y < s; y++)
			for (int x = 0; x < s; x++)
			{
				float dx = (x - s / 2f) / (s / 2f);
				float dy = (y - s / 2f) / (s / 2f);
				float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
				tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
			}
		tex.Apply();
		return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
	}
}
