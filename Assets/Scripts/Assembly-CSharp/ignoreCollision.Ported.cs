// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ignoreCollision
{
	private void Start()
	{
		GameObject gameObject2 = GameObject.Find("Player");
		player = gameObject2;
		Physics.IgnoreCollision(gameObject2.GetComponent<Collider>(), GetComponent<Collider>());
	}
}
