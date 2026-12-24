// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class triggerBalkongOut
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			SoundOut.GetComponent<backgroundSound>().fadeDown = true;
			SoundIn.GetComponent<backgroundSound>().fadeUp = true;
			inOut = true;
		}
	}

	public virtual void OnTriggerexit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			SoundIn.GetComponent<backgroundSound>().fadeDown = true;
			SoundOut.GetComponent<backgroundSound>().fadeUp = true;
			inOut = false;
		}
	}
}
