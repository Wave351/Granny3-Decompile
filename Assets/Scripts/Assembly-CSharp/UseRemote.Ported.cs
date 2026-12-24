// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class UseRemote
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	public virtual void Update()
	{

	}

	private void TaskOnClick()
	{
		remoteLocktrigger remoteLocktrigger = doorLock.GetComponent<remoteLocktrigger>();
		if (!doorUnlocked)
		{
			if (remoteLocktrigger.playerNearDoorLock)
			{
				doorUnlocked = true;
				door.tag = "smalldoorClosed";
				doorLockOpen.SetActive(true);
				doorLockClosed.SetActive(false);
				doorLockCollider.SetActive(false);
				lockSound.SetActive(true);
				lamp.material.SetColor("_Color", new Color(0f, 1f, 0f, 1f));
				return;
			}
			needToGetCloserText.SetActive(true);
			remoteTextHolder.GetComponent<remoteTextScript>().textTimer = 0f;
			remoteTextHolder.GetComponent<remoteTextScript>().textTimerOnOff = true;
		}
	}
}
