using UnityEngine;

public class Tether : MonoBehaviour
{
	public StoryEngine engine;
	public Transform mouse;
	public Transform frog;
	public PlayerMover mover;

	public float maxLength = 3.5f;
	public float looseBonus = 1.5f;
	public float sagAmount = 0.6f;
	public KeyCode gnawKey = KeyCode.G;
	public float gnawReach = 2.5f;
	public float secondsPerGnaw = 0.8f;
	public int gnawToCut = 3;
	public float Limit
	{
		get { return maxLength + (engine.State.Get("knotLoose") == 1 ? looseBonus : 0f); }
	}
	public Color slackColor = new Color(0.82f, 0.68f, 0.42f);
	public Color tautColor = new Color(0.85f, 0.25f, 0.2f);

	LineRenderer line;
	float gnawTimer;
	bool cutAnnounced;

	void Start()
	{
		if (engine == null) engine = FindObjectOfType<StoryEngine>();
		if (mouse == null) mouse = GameObject.Find("Mouse").transform;
		if (frog == null) frog = GameObject.Find("Frog").transform;
		if (mover == null) mover = FindObjectOfType<PlayerMover>();

		line = gameObject.AddComponent<LineRenderer>();
		line.material = new Material(Shader.Find("Sprites/Default"));
		line.positionCount = 14;
		line.startWidth = line.endWidth = 0.09f;
		line.sortingOrder = 4;
		line.enabled = false;
	}

	bool Tied
	{
		get { return engine.State.Get("cordTied") == 1 && engine.State.Get("cordCut") == 0; }
	}

	bool PanelOpen
	{
		get { return mover != null && mover.panel != null && mover.panel.activeSelf; }
	}

	void LateUpdate()
	{
		if (engine == null) return;

		if (!Tied) { line.enabled = false; return; }

		Vector2 a = mouse.position;
		Vector2 b = frog.position;
		Vector2 off = a - b;
		float dist = off.magnitude;

		if (dist > Limit)
		{
			Vector2 clamped = b + off.normalized * Limit;
			mouse.position = new Vector3(clamped.x, clamped.y, mouse.position.z);
			a = clamped;
			dist = Limit;
		}

		float tension = Mathf.Clamp01(dist / Limit);
		DrawCord(a, b, tension);
		HandleGnaw(a, b);
	}

	void DrawCord(Vector2 a, Vector2 b, float tension)
	{
		line.enabled = true;
		Color c = Color.Lerp(slackColor, tautColor, Mathf.Pow(tension, 3f));
		line.startColor = line.endColor = c;

		float sag = sagAmount * (1f - tension);
		int n = line.positionCount;
		for (int i = 0; i < n; i++)
		{
			float t = i / (float)(n - 1);
			Vector2 p = Vector2.Lerp(a, b, t);
			p.y -= Mathf.Sin(t * Mathf.PI) * sag;
			line.SetPosition(i, new Vector3(p.x, p.y, 0f));
		}
	}

	void HandleGnaw(Vector2 a, Vector2 b)
	{
		if (PanelOpen) return;

		Vector2 mid = (a + b) * 0.5f;
		bool near = Vector2.Distance(mouse.position, mid) <= gnawReach;

		if (near && Input.GetKey(gnawKey))
		{
			gnawTimer += Time.deltaTime;
			line.widthMultiplier = 1f + Mathf.Sin(Time.time * 40f) * 0.25f;

			if (gnawTimer >= secondsPerGnaw)
			{
				gnawTimer = 0f;
				engine.WorldEvent("gnaw", 1);
				if (engine.State.Get("gnaw") >= gnawToCut)
					engine.State.Set("cordCut", 1);
			}
		}
		else
		{
			gnawTimer = 0f;
			line.widthMultiplier = 1f;
		}
	}

	void OnGUI()
	{
		if (engine == null || !Tied || PanelOpen) return;
		int g = engine.State.Get("gnaw");
		GUI.Label(new Rect(12, 10, 400, 24),
			"Hold " + gnawKey + " near the cord to gnaw  (" + g + "/" + gnawToCut + ")");
	}
}
