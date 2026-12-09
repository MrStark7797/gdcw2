using System.Collections.Generic;
using UnityEngine;

public class SkillCheckManager : MonoBehaviour
{
	public static bool Busy { get; private set; }

	public StoryEngine engine;
	public PlayerMover mover;
	public GameObject panel;

	public float introTime = 3f;

	SkillCheck[] checks;
	SkillCheck current;
	float hold;
	float intro;

	void Start()
	{
		if (engine == null) engine = FindObjectOfType<StoryEngine>();
		if (mover == null) mover = FindObjectOfType<PlayerMover>();
		if (panel == null && mover != null) panel = mover.panel;
		checks = GetComponents<SkillCheck>();
		engine.NodeEntered += OnNode;
	}

	void OnDestroy()
	{
		if (engine != null) engine.NodeEntered -= OnNode;
		Busy = false;
	}

	void OnNode(StoryNode node, List<ChoiceView> view)
	{
		if (current != null || node == null || node.isEnding) return;

		foreach (var c in checks)
		{
			if (!c.enabled || c.node != node) continue;

			current = c;
			hold = 0f;
			Busy = true;
			if (panel != null) panel.SetActive(false);
			if (c.lockPlayer && mover != null) mover.enabled = false;
			c.Begin(engine);
			intro = c.Finished ? 0f : introTime;
			return;
		}
	}

	void Update()
	{
		if (current == null) return;

		if (intro > 0f) { intro -= Time.deltaTime; return; }

		if (!current.Finished) { current.Tick(); return; }

		hold += Time.deltaTime;
		if (hold >= current.HoldTime) End();
	}

	void End()
	{
		current = null;
		Busy = false;
		if (mover != null) mover.enabled = true;
		if (panel != null) panel.SetActive(true);
	}

	void OnGUI()
	{
		if (current == null) return;

		SkillGui.Text(current.title, Screen.height * 0.5f - 190f, 34, Color.white);

		if (current.Finished && !string.IsNullOrEmpty(current.Result))
		{
			SkillGui.Text(current.Result, Screen.height * 0.5f - 130f, 28, current.ResultColor);
		}
		else if (!current.Finished)
		{
			current.Draw();
			if (intro > 0f)
				SkillGui.Text("Starting in " + Mathf.CeilToInt(intro) + "...",
					Screen.height * 0.5f + 180f, 28, new Color(1f, 0.92f, 0.3f));
		}
	}
}
