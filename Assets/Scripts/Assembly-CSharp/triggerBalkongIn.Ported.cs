// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class triggerBalkongIn
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			SoundIn.GetComponent<backgroundSound>().fadeDown = true;
			SoundOut.GetComponent<backgroundSound>().fadeUp = true;
		}
	}
}
