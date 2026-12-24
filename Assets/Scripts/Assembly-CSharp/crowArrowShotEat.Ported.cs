// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class crowArrowShotEat
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "arrow")
		{
			GetComponent<AudioSource>().PlayOneShot(crowShootLjud, 0.7f);
		}
	}
}
