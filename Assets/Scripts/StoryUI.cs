using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryUI : MonoBehaviour
{
    public StoryEngine engine;
    public TMP_Text storyText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab;
    public TMP_Text debugText;

    readonly List<GameObject> spawned = new List<GameObject>();

    void OnEnable()
    {
        engine.NodeEntered += Show;
    }

    void OnDisable()
    {
        engine.NodeEntered -= Show;
    }

    void Show(StoryNode node, List<ChoiceView> choices)
    {
        storyText.text = node.text;

        foreach (var go in spawned) Destroy(go);
        spawned.Clear();

        foreach (var cv in choices)
        {
            var btn = Instantiate(choiceButtonPrefab, choiceContainer);
            var label = btn.GetComponentInChildren<TMP_Text>();

            if (cv.open)
            {
                label.text = cv.choice.label;
                var captured = cv.choice;
                btn.onClick.AddListener(() => engine.Choose(captured));
            }
            else
            {
                string hint = string.IsNullOrEmpty(cv.choice.lockedHint) ? "Locked" : cv.choice.lockedHint;
                label.text = cv.choice.label + "  [" + hint + "]";
                btn.interactable = false;
            }
            spawned.Add(btn.gameObject);
        }

        UpdateDebug();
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