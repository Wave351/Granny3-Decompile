// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SafeSpawnKugg
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "kugg")
		{
			other.gameObject.transform.position = SpawnPoint.transform.position;
		}
	}
}
