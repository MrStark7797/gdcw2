using UnityEngine;

public abstract class SkillCheck : MonoBehaviour
{
	public StoryNode node;
	public bool lockPlayer = true;
	public float resultHold = 1.4f;

	[HideInInspector] public string title = "";

	public bool Finished { get; private set; }
	public string Result { get; private set; }
	public Color ResultColor { get; private set; }
	public float HoldTime { get; private set; }

	protected StoryEngine engine;
	protected WorldState S { get { return engine.State; } }

	public void Begin(StoryEngine e)
	{
		engine = e;
		Finished = false;
		Result = "";
		OnBegin();
	}

	protected abstract void OnBegin();
	public abstract void Tick();
	public abstract void Draw();

	protected void Finish(string msg, bool good)
	{
		Result = msg;
		ResultColor = good ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.45f, 0.4f);
		HoldTime = string.IsNullOrEmpty(msg) ? 0f : resultHold;
		Finished = true;
	}
}
