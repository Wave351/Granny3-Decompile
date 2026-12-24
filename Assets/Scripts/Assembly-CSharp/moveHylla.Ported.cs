// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class moveHylla
{
	private void Update()
	{
		GameObject hyllaSound2 = default;
		bool flag = default;
		if (0.05f < gameObject.GetComponent<Rigidbody>().linearVelocity.magnitude)
		{
			if (hyllaMoves)
			{
				if (hyllaNotBlocking && !noMoreFlytta)
				{
					noMoreFlytta = true;
					GetComponent<Rigidbody>().isKinematic = true;
					hyllaSound.SetActive(false);
				}
				return;
			}
			hyllaSound2 = hyllaSound;
			hyllaMoves = true;
			flag = true;
		}
		else
		{
			if (0.1f <= gameObject.GetComponent<Rigidbody>().linearVelocity.magnitude || !hyllaMoves)
			{
				if (hyllaNotBlocking && !noMoreFlytta)
				{
					noMoreFlytta = true;
					GetComponent<Rigidbody>().isKinematic = true;
					hyllaSound.SetActive(false);
				}
				return;
			}
			hyllaSound2 = hyllaSound;
			hyllaMoves = false;
			flag = false;
		}
		hyllaSound2.SetActive(flag);
		if (hyllaNotBlocking && !noMoreFlytta)
		{
			noMoreFlytta = true;
			GetComponent<Rigidbody>().isKinematic = true;
			hyllaSound.SetActive(false);
		}
	}
}
