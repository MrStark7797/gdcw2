using UnityEngine;

public class CalmCheck : SkillCheck
{
	public int needed = 3;
	public float speed = 1.1f;
	public float tolerance = 0.15f;
	public int maxTries = 6;

	float phase, pulse;
	int good, tries;

	protected override void OnBegin()
	{
		title = "Stay calm";
		phase = 0f;
		good = 0;
		tries = 0;
	}

	public override void Tick()
	{
		phase += Time.deltaTime * speed * (1f + 0.1f * S.Get("suspicion"));
		pulse = Mathf.PingPong(phase, 1f);

		if (!SkillInput.Pressed()) return;

		tries++;
		if (pulse > 1f - tolerance) good++;
		else good = 0;

		if (good >= needed)
		{
			S.Set("calmed", 1);
			engine.WorldEvent("trust", 1);
			Finish("The Frog listens.", true);
		}
		else if (tries >= maxTries)
		{
			S.Set("calmed", 0);
			engine.WorldEvent("suspicion", 1);
			Finish("Your voice shakes. The Frog doubts you.", false);
		}
	}

	public override void Draw()
	{
		SkillGui.Text("Press SPACE at the top of each breath  (" + good + "/" + needed + ")",
			Screen.height * 0.5f - 130f, 22, Color.white);
		float size = 60f + pulse * 120f;
		var r = new Rect(Screen.width * 0.5f - size * 0.5f, Screen.height * 0.5f - size * 0.5f + 20f, size, size);
		SkillGui.Box(r, Color.Lerp(new Color(0.3f, 0.6f, 0.9f, 0.6f), new Color(0.4f, 1f, 0.6f, 0.9f), pulse));
	}
}
