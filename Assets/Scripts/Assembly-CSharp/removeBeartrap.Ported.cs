// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;

public partial class removeBeartrap
{
	public virtual void Start()
	{
		removeBar.fillAmount = 0f;
	}

	public virtual void Update()
	{
		seeBearTrap seeBearTrap = default;
		if (!playerTaken)
		{
			if (!seeTrap)
			{
				removeBar.fillAmount = 0f;
				seeBearTrap = rayHolder.GetComponent<seeBearTrap>();
			}
			else
			{
				if (!gameController.GetComponent<StartNewDay>().menuEnabled)
				{
					if (Input.GetKey(KeyCode.F))
					{
						GameObject rayHolder2 = rayHolder;
						PressButton = true;
						rayHolder2.GetComponent<seeBearTrap>().destroyTrap = true;
					}
					else if (Input.GetKeyUp(KeyCode.F))
					{
						GameObject rayHolder3 = rayHolder;
						PressButton = false;
						rayHolder3.GetComponent<seeBearTrap>().destroyTrap = false;
					}
				}
				if (PressButton)
				{
					return;
				}
				UnityEngine.UI.Image removeBar2 = removeBar;
				removeBar2.fillAmount = removeBar2.fillAmount - Time.deltaTime;
				seeBearTrap = rayHolder.GetComponent<seeBearTrap>();
			}
			seeBearTrap.destroyTrap = false;
		}
	}

	public removeBeartrap()
	{
		layerMask = 256;
	}
}
