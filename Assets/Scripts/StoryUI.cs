using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StoryUI : MonoBehaviour
{
	public StoryEngine engine;
	public GameObject panel;
	public TMP_Text storyText;
	public Transform choiceContainer;
	public Button choiceButtonPrefab;
	public TMP_Text debugText;
	public string titleScene = "Title";

	readonly List<GameObject> spawned = new List<GameObject>();

	void OnEnable()
	{
		engine.NodeEntered += Show;
		engine.ExplorationStarted += HidePanel;
	}

	void OnDisable()
	{
		engine.NodeEntered -= Show;
		engine.ExplorationStarted -= HidePanel;
	}

	void HidePanel(StoryNode node)
	{
		if (panel != null) panel.SetActive(false);
	}

	void GoToTitle()
	{
		SceneManager.LoadScene(titleScene);
	}

	void Show(StoryNode node, List<ChoiceView> choices)
	{
		if (panel != null) panel.SetActive(true);
		storyText.text = node.text;

		foreach (var go in spawned) Destroy(go);
		spawned.Clear();

		if (node.isEnding)
		{
			if (choices.Count == 0)
				SpawnButton("Play again", GoToTitle);
			else
				foreach (var cv in choices)
					SpawnButton(cv.choice.label, GoToTitle);
			UpdateDebug();
			return;
		}

		foreach (var cv in choices)
		{
			var captured = cv.choice;
			if (cv.open)
			{
				SpawnButton(captured.label, () => engine.Choose(captured));
			}
			else
			{
				string hint = string.IsNullOrEmpty(captured.lockedHint) ? "Locked" : captured.lockedHint;
				var btn = SpawnButton(captured.label + "  [" + hint + "]", null);
				btn.interactable = false;
			}
		}

		UpdateDebug();
	}

	Button SpawnButton(string text, UnityEngine.Events.UnityAction onClick)
	{
		var btn = Instantiate(choiceButtonPrefab, choiceContainer, false);
		btn.transform.localScale = Vector3.one;
		var label = btn.GetComponentInChildren<TMP_Text>();
		label.text = text;
		if (onClick != null) btn.onClick.AddListener(onClick);
		spawned.Add(btn.gameObject);
		return btn;
	}

	void UpdateDebug()
	{
		if (debugText == null) return;
		var s = engine.State;
		debugText.text = "trust " + s.Get("trust") +
			"  suspicion " + s.Get("suspicion") +
			"  gnaw " + s.Get("gnaw") +
			"  hawk " + s.Get("hawkAwareness") +
			"  tied " + s.Get("cordTied");
	}
}
