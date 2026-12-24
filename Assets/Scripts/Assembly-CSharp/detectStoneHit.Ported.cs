// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class detectStoneHit
{
	private void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "stoneshoot")
		{
			Subway_window.GetComponent<breakGlass>().glassBreak();
		}
	}
}
