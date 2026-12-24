// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class skullTrigger
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !skullFallen)
		{
			skullFallen = true;
			skull.GetComponent<Rigidbody>().isKinematic = false;
			return;
		}
	}
}
