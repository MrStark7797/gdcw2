using System;
using System.Collections.Generic;
using UnityEngine;

public class ChoiceView
{
	public Choice choice;
	public bool open;
}

public class StoryEngine : MonoBehaviour
{
	public StoryNode start;
	public WorldState State { get; } = new WorldState();
	public StoryNode Current { get; private set; }

	public event Action<StoryNode, List<ChoiceView>> NodeEntered;
	public event Action<StoryNode> Ended;
	public event Action<StoryNode> ExplorationStarted;
	StoryNode pending;

	void Start()
	{
		Restart();
	}

	public void Restart()
	{
		State.Clear();
		pending = null;	
		GoTo(start);
	}

	public void GoTo(StoryNode node)
	{
		if (node == null) { Debug.LogError("StoryEngine: target node is missing."); return; }

		if (!string.IsNullOrEmpty(node.waitForTrigger))
		{
			pending = node;
			ExplorationStarted?.Invoke(node);
			return;
		}
		Enter(node);
	}

	public void TriggerReached(string id)
	{
		if (pending != null && pending.waitForTrigger == id)
		{
			var n = pending;
			pending = null;
			Enter(n);
		}
	}

	void Enter(StoryNode node)
	{
		Current = node;
		foreach (var e in node.onEnter) State.Apply(e);

		var view = new List<ChoiceView>();
		foreach (var c in node.choices)
		{
			bool open = State.CheckAll(c.conditions);
			if (open || c.showWhenLocked) view.Add(new ChoiceView { choice = c, open = open });
		}
		NodeEntered?.Invoke(node, view);
		if (node.isEnding) Ended?.Invoke(node);
	}
	public void Choose(Choice c)
	{
		if (!State.CheckAll(c.conditions)) return;
		foreach (var e in c.effects) State.Apply(e);
		GoTo(c.target);
	}

	public void WorldEvent(string key, int amount)
	{
		State.Apply(new Effect { key = key, op = Op.Add, value = amount });
	}

	public void Interrupt(StoryNode node)
	{
		pending = null;
		GoTo(node);
	}
}
