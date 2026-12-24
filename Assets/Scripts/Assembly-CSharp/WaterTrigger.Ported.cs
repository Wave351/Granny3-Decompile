// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class WaterTrigger
{
	private void Start()
	{
		Physics.IgnoreLayerCollision(0, 4, true);
		Physics.IgnoreCollision(player.GetComponent<Collider>(), water.GetComponent<Collider>());
	}
}
