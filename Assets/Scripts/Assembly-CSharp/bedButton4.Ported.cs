// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class bedButton4
{
	public virtual void Start()
	{
		button.sprite = hideTexture;
		PlayerHiding = false;
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		if (!PlayerHiding)
		{
			player.SetActive(false);
			PlayerHiding = true;
			underBed.SetActive(true);
			underBedCam.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
			PlayerHiding = true;
			joystick.SetActive(false);
			crouchButton.SetActive(false);
			dropButtonHolder.SetActive(false);
			shootButtonHolder.SetActive(false);
			shootGunButtonHolder.SetActive(false);
			throwButtonHolder.SetActive(false);
			pickupButton.SetActive(false);
			openDoorButton.SetActive(false);
			mittenRing.SetActive(false);
			soundHolder.GetComponent<soundEffects>().underBed();
		}
		else
		{
			underBed.SetActive(false);
			player.transform.position = playerPosition.transform.position;
			player.SetActive(true);
			player.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
			PlayerHiding = false;
			joystick.SetActive(true);
			crouchButton.SetActive(true);
			dropButtonHolder.SetActive(true);
			shootButtonHolder.SetActive(true);
			shootGunButtonHolder.SetActive(true);
			throwButtonHolder.SetActive(true);
			soundHolder.GetComponent<soundEffects>().fromBed();
		}
		if (!PlayerHiding)
		{
			button.sprite = hideTexture;
			return;
		}
		button.sprite = UnhideTexture;
	}
}
