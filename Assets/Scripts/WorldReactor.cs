using UnityEngine;

public class WorldReactor : MonoBehaviour
{
	public StoryEngine engine;
	public FrogFollower frogFollower;
	public Transform frog;
	public Transform pondPoint;
	public StoryNode struggleNode;
	public Sprite hawkShadowSprite;

	public float maxDarkness = 0.45f;
	public float darkPerAwareness = 0.07f;
	public float pullSpeed = 2.2f;
	public float shadowWidth = 7f;

	SpriteRenderer dark;
	SpriteRenderer shadow;
	Camera cam;

	void Start()
	{
		if (engine == null) engine = FindObjectOfType<StoryEngine>();
		if (frogFollower == null) frogFollower = FindObjectOfType<FrogFollower>();
		if (frog == null && frogFollower != null) frog = frogFollower.transform;
		cam = Camera.main;

		var d = new GameObject("DarkOverlay");
		d.transform.SetParent(transform, false);
		dark = d.AddComponent<SpriteRenderer>();
		dark.sprite = MakeBlock();
		dark.sortingOrder = 3;
		d.transform.localScale = new Vector3(60f, 20f, 1f);
		dark.color = new Color(0.05f, 0.05f, 0.15f, 0f);

		var s = new GameObject("HawkShadow");
		s.transform.SetParent(transform, false);
		shadow = s.AddComponent<SpriteRenderer>();
		shadow.sprite = hawkShadowSprite != null ? hawkShadowSprite : MakeEllipse();
		shadow.sortingOrder = 3;
		float w = shadow.sprite.bounds.size.x;
		s.transform.localScale = Vector3.one * (shadowWidth / w);
		shadow.color = new Color(0f, 0f, 0f, 0f);
	}

	void Update()
	{
		if (engine == null || cam == null) return;
		var st = engine.State;
		int aware = st.Get("hawkAwareness");

		float darkA = Mathf.Min(maxDarkness, aware * darkPerAwareness);
		var dc = dark.color; dc.a = darkA; dark.color = dc;
		dark.transform.position = new Vector3(cam.transform.position.x, 0f, 0f);

		float sa = aware >= 2 ? Mathf.Min(0.55f, 0.1f * aware) : 0f;
		var sc = shadow.color; sc.a = Mathf.Lerp(sc.a, sa, Time.deltaTime * 2f); shadow.color = sc;
		float cx = cam.transform.position.x;
		float t = Time.time * (0.25f + 0.06f * aware);
		shadow.transform.position = new Vector3(cx + Mathf.Sin(t) * 5f, Mathf.Cos(t * 0.7f) * 2.5f, 0f);

		bool pulling = struggleNode != null && engine.Current == struggleNode
					   && st.Get("cordCut") == 0 && pondPoint != null && frog != null;
		bool cut = st.Get("cordCut") == 1;

		if (frogFollower != null) frogFollower.enabled = !pulling && !cut;

		if (pulling)
			frog.position = Vector2.MoveTowards(frog.position, pondPoint.position, pullSpeed * Time.deltaTime);
	}

	static Sprite MakeBlock()
	{
		var tex = new Texture2D(1, 1);
		tex.SetPixel(0, 0, Color.white);
		tex.Apply();
		return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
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
