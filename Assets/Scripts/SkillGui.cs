using UnityEngine;

public static class SkillGui
{
	static GUIStyle style;

	public static void Box(Rect r, Color c)
	{
		var old = GUI.color;
		GUI.color = c;
		GUI.DrawTexture(r, Texture2D.whiteTexture);
		GUI.color = old;
	}

	public static void TextAt(Rect r, string t, int size, Color c)
	{
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label);
			style.alignment = TextAnchor.MiddleCenter;
			style.fontStyle = FontStyle.Bold;
		}
		style.fontSize = size;
		style.normal.textColor = Color.black;
		GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), t, style);
		style.normal.textColor = c;
		GUI.Label(r, t, style);
	}

	public static void Text(string t, float y, int size, Color c)
	{
		TextAt(new Rect(0, y, Screen.width, size * 1.8f), t, size, c);
	}

	public static Rect BarRect(float yOffset)
	{
		float w = 380f, h = 28f;
		return new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f + yOffset, w, h);
	}

	public static void Bar(Rect r, float v, Color fill)
	{
		Box(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), new Color(0, 0, 0, 0.7f));
		Box(r, new Color(0.25f, 0.25f, 0.25f));
		Box(new Rect(r.x, r.y, r.width * Mathf.Clamp01(v), r.height), fill);
	}

	public static void Zone(Rect r, float center, float half, Color col)
	{
		Box(new Rect(r.x + (center - half) * r.width, r.y, half * 2f * r.width, r.height), col);
	}

	public static void Marker(Rect r, float v)
	{
		Box(new Rect(r.x + v * r.width - 3f, r.y - 5f, 6f, r.height + 10f), Color.white);
	}
}
