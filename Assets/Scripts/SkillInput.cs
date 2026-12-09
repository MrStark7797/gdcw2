using UnityEngine;

public static class SkillInput
{
	static readonly KeyCode[] all = (KeyCode[])System.Enum.GetValues(typeof(KeyCode));

	static bool IsMouse(KeyCode k)
	{
		return k >= KeyCode.Mouse0 && k <= KeyCode.Mouse6;
	}

	public static KeyCode Down()
	{
		if (!Input.anyKeyDown) return KeyCode.None;
		foreach (var k in all)
		{
			if (k == KeyCode.None || IsMouse(k)) continue;
			if (Input.GetKeyDown(k)) return k;
		}
		return KeyCode.None;
	}

	public static bool Pressed()
	{
		return Down() != KeyCode.None;
	}

	public static bool Held()
	{
		if (!Input.anyKey) return false;
		foreach (var k in all)
		{
			if (k == KeyCode.None || IsMouse(k)) continue;
			if (Input.GetKey(k)) return true;
		}
		return false;
	}
}
