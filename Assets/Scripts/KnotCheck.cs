using UnityEngine;

public class KnotCheck : SkillCheck
{
	public float fillSpeed = 0.55f;
	public float bandCenter = 0.72f;
	public float bandHalf = 0.08f;
	public float timeout = 8f;

	float gauge, t;
	bool started;

	float Half { get { return bandHalf + 0.01f * S.Get("trust"); } }

	protected override void OnBegin()
	{
		title = "Tie the knot";
		gauge = 0f;
		t = 0f;
		started = false;
	}

	public override void Tick()
	{
		t += Time.deltaTime;

		if (SkillInput.Held())
		{
			started = true;
			gauge += fillSpeed * Time.deltaTime;
			if (gauge >= 1f) { Resolve(); return; }
		}
		else if (started) { Resolve(); return; }

		if (t > timeout) Resolve();
	}

	void Resolve()
	{
		if (Mathf.Abs(gauge - bandCenter) <= Half)
		{
			S.Set("knotLoose", 0);
			Finish("A snug knot.", true);
		}
		else if (gauge < bandCenter)
		{
			S.Set("knotLoose", 1);
			Finish("The knot is loose...", false);
		}
		else
		{
			S.Set("knotLoose", 0);
			engine.WorldEvent("suspicion", 1);
			Finish("Too tight! The Frog winces.", false);
		}
	}

	public override void Draw()
	{
		SkillGui.Text("Hold SPACE to pull the knot, release in the green", Screen.height * 0.5f - 130f, 22, Color.white);
		var r = SkillGui.BarRect(0f);
		SkillGui.Bar(r, gauge, new Color(0.9f, 0.8f, 0.5f));
		SkillGui.Zone(r, bandCenter, Half, new Color(0.3f, 0.85f, 0.4f, 0.55f));
	}
}
