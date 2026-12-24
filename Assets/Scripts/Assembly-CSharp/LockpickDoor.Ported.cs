// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class LockpickDoor
{
	public virtual void Start()
	{
		layerMask = 9;
		skillCheck = 0.1f;
	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		Vector3 vector3 = SeeRay.transform.TransformDirection(Vector3.forward);
		if (playerTaken)
		{
			return;
		}
		if (!haveFoundLockpick)
		{
			return;
		}
		if (Physics.Raycast(SeeRay.transform.position, vector3, out hit, 3f, layerMask))
		{
			if (hit.collider.gameObject.tag == "lockpickcollider" && haveFoundLockpick)
			{
				buttonHolder.SetActive(true);
				button.enabled = true;
				if (seeLockFirstTime)
				{
					if (!HoldToPickLockText.activeSelf)
					{
						E_text.SetActive(true);
					}
				}
				LockpickImage.SetActive(false);
				if (!seeLockFirstTime)
				{
					seeLockFirstTime = true;
					HoldToPickLockText.SetActive(true);
				}
				seeLock = true;
				button.GetComponent<lockpickButton>().seeLock = true;
				if (!lockpicking)
				{
					return;
				}
				buttonAnim.GetComponent<Animation>().Play("PicklockMove");
				UnityEngine.UI.Image lockpickBar2 = lockpickBar;
				lockpickBar2.fillAmount = Time.deltaTime * skillCheck + lockpickBar2.fillAmount;
				if (lockpickBar.fillAmount != 1f)
				{
					return;
				}
				lockpickBar.fillAmount = 0f;
				if (hit.collider.gameObject.tag != "lockpickcollider")
				{
					return;
				}
				hit.collider.gameObject.GetComponent<lockHealth>().unlockingTheDoor();
				buttonHolder.SetActive(false);
				button.enabled = false;
				E_text.SetActive(false);
				LockpickImage.SetActive(true);
				lockpicking = false;
				GetComponent<AudioSource>().PlayOneShot(unlockDoorSound);
				button.GetComponent<lockpickButton>().seeLock = false;
				lockpickSound.SetActive(false);
				buttonAnim.GetComponent<Animation>().Stop("PicklockMove");
				if (1f <= skillCheck)
				{
					return;
				}
				skillCheck += 0.05f;
				return;
			}
			if (hit.collider.gameObject.tag == "lockpickcollider")
			{
				return;
			}
		}
		if (seeLock)
		{
			UnityEngine.UI.Image button2 = button;
			seeLock = false;
			button2.GetComponent<lockpickButton>().seeLock = false;
			lockpickBar.fillAmount = 0f;
			buttonHolder.SetActive(false);
			button.enabled = false;
			E_text.SetActive(false);
			LockpickImage.SetActive(true);
			lockpicking = false;
			lockpickSound.SetActive(false);
			buttonAnim.GetComponent<Animation>().Stop("PicklockMove");
		}
	}

	public LockpickDoor()
	{
		layerMask = 512;
	}
}
