// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class GrannyOrGranpaBreakWood
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "granny")
		{
			if (other.gameObject.tag != "granpa")
			{
				return;
			}
		}
		if (!HaveBreaked)
		{
			HaveBreaked = true;
			gameObject.GetComponent<Rigidbody>().isKinematic = false;
			GetComponent<AudioSource>().PlayOneShot(BreakWoodSound);
		}
	}
}
