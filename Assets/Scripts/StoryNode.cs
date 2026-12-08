using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Story/Node", fileName = "NewStoryNode")]
public class StoryNode : ScriptableObject
{
    public string speaker;
    [TextArea(3, 8)] public string text;
    public int act = 1;
    public bool isEnding;
    public List<Effect> onEnter = new List<Effect>();
    public List<Choice> choices = new List<Choice>();
	public string waitForTrigger;
}
