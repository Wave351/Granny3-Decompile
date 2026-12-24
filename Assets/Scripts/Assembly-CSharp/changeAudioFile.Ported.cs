// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class changeAudioFile
{
	private void Start()
	{
		AudioClip nightmare2 = default;
		AudioSource audioSource = GetComponent<AudioSource>();
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			nightmare2 = nightmare;
		}
		else
		{
			nightmare2 = standard;
		}
		audioSource.clip = nightmare2;
		audioSource.Play();
	}
}
