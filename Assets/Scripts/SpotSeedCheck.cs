using UnityEngine;

public class SpotSeedCheck : SkillCheck
{
	public int rounds = 3;
	public float baseWindow = 1.2f;

	int round, glint, hits;
	float t;

	protected override void OnBegin()
	{
		title = "Spot the seeds";
		round = 0;
		hits = 0;
		StartRound();
	}

	void StartRound()
	{
		glint = Random.Range(0, 5);
		t = 0f;
	}

	public override void Tick()
	{
		float window = Mathf.Max(0.5f, baseWindow - 0.1f * S.Get("hawkAwareness"));
		t += Time.deltaTime;

		for (int k = 0; k < 5; k++)
		{
			if (Input.GetKeyDown(KeyCode.Alpha1 + k)) { Resolve(k == glint); return; }
		}
		if (t > window) Resolve(false);
	}

	void Resolve(bool hit)
	{
		if (hit) hits++;
		round++;
		if (round < rounds) { StartRound(); return; }

		if (hits >= 2)
		{
			engine.WorldEvent("trust", 1);
			Finish("You found the seeds! (" + hits + "/" + rounds + ")", true);
		}
		else
		{
			engine.WorldEvent("suspicion", 1);
			Finish("Too slow. The Frog is watching you.", false);
		}
	}

	public override void Draw()
	{
		SkillGui.Text("Press the number of the glinting patch  (round " + (round + 1) + "/" + rounds + ")",
			Screen.height * 0.5f - 130f, 22, Color.white);

		float w = 70f, gap = 14f;
		float total = 5 * w + 4 * gap;
		float x0 = Screen.width * 0.5f - total * 0.5f;
		float y = Screen.height * 0.5f - 30f;

		for (int k = 0; k < 5; k++)
		{
			var r = new Rect(x0 + k * (w + gap), y, w, w);
			SkillGui.Box(r, k == glint ? new Color(1f, 0.92f, 0.3f) : new Color(0.2f, 0.35f, 0.2f));
			SkillGui.TextAt(r, (k + 1).ToString(), 30, k == glint ? Color.black : Color.white);
		}
	}
}
