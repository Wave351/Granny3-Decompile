// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class hideCrouchButton
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			return;
		}
		crouchButton.SetActive(false);
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			return;
		}
		crouchButton.SetActive(true);
	}
}
