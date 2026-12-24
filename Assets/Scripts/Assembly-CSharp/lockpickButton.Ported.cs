// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class lockpickButton
{
	public virtual void Start()
	{
		lockpickBar.fillAmount = 0f;
	}

	public virtual void Update()
	{
		GameObject lockpickSound2 = default;
		bool flag = default;
		if (!PressButton)
		{
			UnityEngine.UI.Image lockpickBar2 = lockpickBar;
			lockpickBar2.fillAmount = lockpickBar2.fillAmount - Time.deltaTime;
		}
		if (!seeLock)
		{
			lockpickBar.fillAmount = 0f;
		}
		if (playerTaken)
		{
			return;
		}
		if (!seeLock)
		{
			lockpickBar.fillAmount = 0f;
			rayHolder.GetComponent<LockpickDoor>().lockpicking = false;
			return;
		}
		if (!gameController.GetComponent<StartNewDay>().menuEnabled)
		{
			if (Input.GetKey(KeyCode.E))
			{
				GameObject rayHolder2 = rayHolder;
				PressButton = true;
				rayHolder2.GetComponent<LockpickDoor>().lockpicking = true;
				lockpickSound2 = lockpickSound;
				flag = true;
			}
			else
			{
				if (!Input.GetKeyUp(KeyCode.E))
				{
					if (PressButton)
					{
						return;
					}
					lockpickBar.fillAmount = 0f;
					rayHolder.GetComponent<LockpickDoor>().lockpicking = false;
					return;
				}
				PressButton = false;
				lockpickBar.fillAmount = 0f;
				rayHolder.GetComponent<LockpickDoor>().lockpicking = false;
				lockpickSound2 = lockpickSound;
				flag = false;
			}
			lockpickSound2.SetActive(flag);
		}
		if (PressButton)
		{
			return;
		}
		lockpickBar.fillAmount = 0f;
		rayHolder.GetComponent<LockpickDoor>().lockpicking = false;
	}

	public lockpickButton()
	{
		layerMask = 256;
	}
}
