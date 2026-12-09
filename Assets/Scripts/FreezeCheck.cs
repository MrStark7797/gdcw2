using UnityEngine;

public class FreezeCheck : SkillCheck
{
	public float delay = 0.9f;
	public float freezeTime = 2.2f;

	float t;

	void Reset() { lockPlayer = false; }

	protected override void OnBegin()
	{
		title = "A shadow passes...";
		t = 0f;
	}

	bool Moving()
	{
		return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).sqrMagnitude > 0.01f;
	}

	public override void Tick()
	{
		t += Time.deltaTime;
		if (t < delay) return;

		if (Moving())
		{
			engine.WorldEvent("hawkAwareness", 1);
			Finish("You rustled the grass!", false);
			return;
		}

		if (t >= delay + freezeTime)
		{
			if (S.Get("hawkAwareness") > 0) engine.WorldEvent("hawkAwareness", -1);
			Finish("The shadow drifts away.", true);
		}
	}

	public override void Draw()
	{
		if (t < delay)
		{
			SkillGui.Text("Get ready...", Screen.height * 0.5f - 60f, 28, Color.white);
			return;
		}
		SkillGui.Text("FREEZE!", Screen.height * 0.5f - 90f, 64, new Color(1f, 0.35f, 0.3f));
		var r = SkillGui.BarRect(30f);
		SkillGui.Bar(r, 1f - (t - delay) / freezeTime, new Color(0.9f, 0.8f, 0.5f));
	}
}
