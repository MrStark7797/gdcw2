using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour
{
	public AudioClip clip;
	[Range(0f, 1f)] public float volume = 0.8f;

	void Awake()
	{
		GetComponent<Button>().onClick.AddListener(Play);
	}

	void Play()
	{
		if (clip == null) return;
		var cam = Camera.main;
		var src = cam != null ? cam.GetComponent<AudioSource>() : null;
		if (src != null) src.PlayOneShot(clip, volume);
		else AudioSource.PlayClipAtPoint(clip, Vector3.zero, volume);
	}
}
