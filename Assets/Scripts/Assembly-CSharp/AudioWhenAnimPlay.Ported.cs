// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class AudioWhenAnimPlay
{
	private void Update()
	{
		if (!animstartPlay)
		{
			if (GetComponent<Animation>().IsPlaying("GallerVindOpen"))
			{
				animstartPlay = true;
				gallerSound.SetActive(true);
			}
		}
	}
}
