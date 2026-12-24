// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class RagdollTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "floor")
		{
			GetComponent<AudioSource>().PlayOneShot(bodyFall);
		}
		if (other.gameObject.tag == "grus")
		{
			GetComponent<AudioSource>().PlayOneShot(bodyFallGrus);
		}
		if (other.gameObject.tag == "vallgrav")
		{
			GetComponent<AudioSource>().PlayOneShot(waterSplash);
		}
		if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
		}
	}
}
