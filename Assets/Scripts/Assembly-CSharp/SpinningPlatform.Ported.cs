// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SpinningPlatform
{
	private void OnTriggerStay(Collider other)
	{
		if (other.transform.name == "Player")
		{
			other.transform.parent = transform;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.transform.name == "Player")
		{
			other.transform.parent = null;
			return;
		}
	}
}
