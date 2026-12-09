using UnityEngine;

public class DodgeCheck : SkillCheck
{
	public float minDelay = 0.6f;
	public float maxDelay = 1.4f;
	public float baseWindow = 0.8f;

	float t, delay, window;
	int dir;
	static readonly string[] names = { "LEFT", "RIGHT", "UP", "DOWN" };

	protected override void OnBegin()
	{
		title = "The Hawk dives!";
		t = 0f;
		delay = Random.Range(minDelay, maxDelay);
		window = Mathf.Max(0.35f, baseWindow - 0.05f * S.Get("hawkAwareness"));
		dir = Random.Range(0, 4);
	}

	int Pressed()
	{
		if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) return 0;
		if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) return 1;
		if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) return 2;
		if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) return 3;
		return -1;
	}

	public override void Tick()
	{
		t += Time.deltaTime;
		int p = Pressed();

		if (t < delay)
		{
			if (p >= 0) Fail("Too early!");
			return;
		}

		if (p >= 0)
		{
			if (p == dir) Success();
			else Fail("Wrong way!");
		}
		else if (t > delay + window) Fail("Too slow!");
	}

	void Success()
	{
		S.Set("dodged", 1);
		S.Set("cordCut", 1);
		Finish("You throw yourself aside. The cord slips free!", true);
	}

	void Fail(string why)
	{
		S.Set("dodged", 0);
		Finish(why + " Talons close around you.", false);
	}

	public override void Draw()
	{
		if (t < delay)
		{
			SkillGui.Text("Watch the sky...", Screen.height * 0.5f - 60f, 30, Color.white);
			return;
		}
		SkillGui.Text(names[dir] + "!", Screen.height * 0.5f - 90f, 72, new Color(1f, 0.35f, 0.3f));
		SkillGui.Bar(SkillGui.BarRect(40f), 1f - (t - delay) / window, new Color(1f, 0.35f, 0.3f));
	}
}
