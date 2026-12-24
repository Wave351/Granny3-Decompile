// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class KlockTrigger
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "Subway_ShopDoor")
		{
			klocka.GetComponent<Animation>().Play("klocka");
			GetComponent<AudioSource>().PlayOneShot(klockaSound);
			callGranny.SetActive(true);
			return;
		}
	}
}
