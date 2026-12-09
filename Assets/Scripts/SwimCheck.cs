using UnityEngine;

public class SwimCheck : SkillCheck
{
	public int strokesNeeded = 12;
	public float duration = 8f;

	int strokes;
	KeyCode lastKey;
	float t;

	protected override void OnBegin()
	{
		title = "Keep your head up";
		strokes = 0;
		lastKey = KeyCode.None;
		t = 0f;
	}

	public override void Tick()
	{
		t += Time.deltaTime;

		var k = SkillInput.Down();
		if (k != KeyCode.None)
		{
			if (k != lastKey) { strokes++; lastKey = k; }
			else strokes = Mathf.Max(0, strokes - 1);
		}

		if (strokes >= strokesNeeded)
		{
			S.Set("swum", 1);
			engine.WorldEvent("gnaw", 1);
			Finish("Your head breaks the surface. The cord is within reach.", true);
		}
		else if (t >= duration)
		{
			S.Set("swum", 0);
			engine.WorldEvent("hawkAwareness", 1);
			Finish("You thrash and swallow water...", false);
		}
	}

	public override void Draw()
	{
		SkillGui.Text("Alternate between two keys", Screen.height * 0.5f - 100f, 30, Color.white);
		SkillGui.Bar(SkillGui.BarRect(0f), strokes / (float)strokesNeeded, new Color(0.4f, 0.8f, 1f));
		SkillGui.Text(Mathf.CeilToInt(duration - t) + "s", Screen.height * 0.5f + 40f, 24, Color.white);
	}
}
