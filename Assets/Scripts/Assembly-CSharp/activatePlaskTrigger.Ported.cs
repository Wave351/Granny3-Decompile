// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class activatePlaskTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			plaskTrigger.SetActive(true);
			otherTrigger.SetActive(false);
			otherTrigger2.SetActive(false);
			return;
		}
	}
}
