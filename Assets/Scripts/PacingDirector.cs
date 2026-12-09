using UnityEngine;

public class PacingDirector : MonoBehaviour
{
	public StoryEngine engine;
	public PlayerMover mover;

	public StoryNode shadowNode;
	public StoryNode strikeNode;

	public string startWhenKey = "cordTied";
	public float secondsPerTick = 6f;
	public int shadowAt = 3;
	public int strikeAt = 7;
	public int gnawNoise = 1;

	float timer;
	int lastGnaw;
	bool shadowFired, strikeFired;

	void Start()
	{
		if (engine == null) engine = FindObjectOfType<StoryEngine>();
		if (mover == null) mover = FindObjectOfType<PlayerMover>();
		engine.State.Changed += OnChanged;
	}

	void OnDestroy()
	{
		if (engine != null) engine.State.Changed -= OnChanged;
	}

	void OnChanged(string key, int value)
	{
		if (key != "gnaw") return;
		if (value > lastGnaw && Running) engine.WorldEvent("hawkAwareness", gnawNoise);
		lastGnaw = value;
	}

	bool PanelOpen { get { return mover != null && mover.panel != null && mover.panel.activeSelf; } }

	bool Running
	{
		get
		{
			if (engine.Current == null || engine.Current.isEnding) return false;
			if (engine.State.Get("cordCut") == 1) return false;
			return engine.State.Get(startWhenKey) == 1;
		}
	}

	void Update()
	{
		if (engine == null) return;

		int a = engine.State.Get("hawkAwareness");
		if (a == 0) { shadowFired = false; strikeFired = false; }

		if (!Running || PanelOpen || SkillCheckManager.Busy) return;
		timer += Time.deltaTime;
		if (timer >= secondsPerTick)
		{
			timer = 0f;
			engine.WorldEvent("hawkAwareness", 1);
			a = engine.State.Get("hawkAwareness");
		}

		if (!strikeFired && a >= strikeAt && strikeNode != null)
		{
			strikeFired = true;
			engine.Interrupt(strikeNode);
		}
		else if (!shadowFired && a >= shadowAt && shadowNode != null)
		{
			shadowFired = true;
			engine.Interrupt(shadowNode);
		}
	}
}
