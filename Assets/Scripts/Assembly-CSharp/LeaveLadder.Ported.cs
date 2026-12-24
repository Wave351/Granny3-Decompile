// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class LeaveLadder
{
	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			return;
		}
		ladderTrigger1.SetActive(false);
	}

	public virtual void OnTriggerEnter(Collider other)
	{

	}
}
