using UnityEngine;

public class BraceCheck : SkillCheck
{
	public float perPress = 0.1f;
	public float baseDecay = 0.35f;
	public float duration = 6f;

	float meter, t;

	protected override void OnBegin()
	{
		title = "Dig in your heels";
		meter = 0.3f;
		t = 0f;
	}

	public override void Tick()
	{
		t += Time.deltaTime;
		float decay = baseDecay + 0.04f * S.Get("suspicion");
		meter = Mathf.Max(0f, meter - decay * Time.deltaTime);

		if (SkillInput.Held()) meter += perPress;

		if (meter >= 1f)
		{
			S.Set("braced", 1);
			Finish("You hold your ground!", true);
		}
		else if (t >= duration)
		{
			S.Set("braced", 0);
			Finish("You're dragged to the water's edge...", false);
		}
	}

	public override void Draw()
	{
		SkillGui.Text("Mash SPACE!", Screen.height * 0.5f - 100f, 44, Color.white);
		SkillGui.Bar(SkillGui.BarRect(0f), meter, new Color(0.4f, 0.8f, 1f));
	}
}
