// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class TriggerSilouettePlanka
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			return;
		}
		silouettePlanka.SetActive(true);
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			return;
		}
		silouettePlanka.SetActive(false);
	}
}
