using UnityEngine;

public class WalkCheck : SkillCheck
{
	public float duration = 7f;
	public float strainRatio = 0.9f;
	public float maxStrain = 1.5f;

	Tether tether;
	float t, strain, ratio;

	void Reset() { lockPlayer = false; }

	protected override void OnBegin()
	{
		title = "Keep the cord slack";
		t = 0f;
		strain = 0f;
		ratio = 0f;
		tether = FindObjectOfType<Tether>();
		if (tether == null || S.Get("cordTied") == 0 || S.Get("cordCut") == 1)
			Finish("", true);
	}

	public override void Tick()
	{
		t += Time.deltaTime;
		float dist = Vector2.Distance(tether.mouse.position, tether.frog.position);
		ratio = dist / tether.Limit;
		if (ratio > strainRatio) strain += Time.deltaTime;

		if (t < duration) return;

		if (strain <= maxStrain)
		{
			engine.WorldEvent("trust", 1);
			Finish("The Frog hops along happily.", true);
		}
		else
		{
			engine.WorldEvent("hawkAwareness", 1);
			Finish("You tugged the cord. Something rustled above...", false);
		}
	}

	public override void Draw()
	{
		SkillGui.Text("Walk with the Frog. Don't yank the cord taut! (" + Mathf.CeilToInt(duration - t) + "s)",
			Screen.height * 0.5f - 130f, 22, Color.white);
		var r = SkillGui.BarRect(120f);
		SkillGui.Bar(r, ratio, ratio > strainRatio ? new Color(0.9f, 0.3f, 0.25f) : new Color(0.9f, 0.8f, 0.5f));
		SkillGui.Zone(r, (strainRatio + 1f) * 0.5f, (1f - strainRatio) * 0.5f, new Color(1f, 0.2f, 0.2f, 0.35f));
	}
}
