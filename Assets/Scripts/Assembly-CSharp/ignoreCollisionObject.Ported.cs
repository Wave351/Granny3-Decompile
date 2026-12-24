// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ignoreCollisionObject
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			if (other.gameObject.tag != "water")
			{
				if (other.gameObject.name != "Water")
				{
					if (other.gameObject.tag != "granny")
					{
						if (other.gameObject.tag != "granpa")
						{
							if (other.gameObject.tag != "ignoreobject")
							{
								if (other.gameObject.tag != "robot")
								{
									return;
								}
							}
						}
					}
				}
			}
		}
		Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
	}
}
