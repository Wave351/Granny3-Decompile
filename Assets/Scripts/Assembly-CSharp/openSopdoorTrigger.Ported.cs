// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class openSopdoorTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "bob")
		{
			if (other.gameObject.tag != "buck")
			{
				if (other.gameObject.tag != "granny")
				{
					if (other.gameObject.tag != "granpa")
					{
						return;
					}
				}
			}
		}
		door.GetComponent<Animation>().Play("soprumsDoorOpen");
	}
}
