// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class inactivateButtons
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			forwardButton.SetActive(false);
			backButton.SetActive(false);
			startButton.SetActive(false);
			return;
		}
	}
}
