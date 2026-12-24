// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ignoreCollider
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(trap.GetComponent<Collider>(), other.GetComponent<CharacterController>(), true);
		}
	}
}
