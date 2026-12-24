// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class bedButton3
{
	public virtual void Start()
	{
		button.sprite = hideTexture;
		PlayerHiding = false;
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			if (!gameController.GetComponent<StartNewDay>().menuEnabled)
			{
				if (!PlayerHiding)
				{
					player.SetActive(false);
					PlayerHiding = true;
					underBed.SetActive(true);
					underBedCam.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
					GameObject granny2 = granny;
					PlayerHiding = true;
					granny2.GetComponent<EnemyAIGranny>().playerHidingUnderBed = true;
					granny.GetComponent<EnemyAIGranny>().hidingUnderBed3 = true;
					granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
					granpa.GetComponent<EnemyAIGrandpa>().playerHidingUnderBed = true;
					granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed3 = true;
					granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
					slendrina.GetComponent<EnemyAISlendrina>().slendrinaPassive = true;
					slendrina.GetComponent<EnemyAISlendrina>().Teleportaway();
					crouchButton.SetActive(false);
					shootButtonHolder.SetActive(false);
					optionButton.SetActive(false);
					dropButtonHolder.SetActive(false);
					pickupButton.SetActive(false);
					openDoorButton.SetActive(false);
					soundHolder.GetComponent<soundEffects>().underBed();
				}
				else
				{
					underBed.SetActive(false);
					player.transform.position = playerPosition.transform.position;
					player.SetActive(true);
					player.transform.localEulerAngles = Vector3.zero;
					playerCam.transform.localEulerAngles = Vector3.zero;
					player.GetComponent<FPSControllerNEW>().resetMouse();
					GameObject granny3 = granny;
					PlayerHiding = false;
					granny3.GetComponent<EnemyAIGranny>().playerHidingUnderBed = false;
					granny.GetComponent<EnemyAIGranny>().hidingUnderBed3 = false;
					granpa.GetComponent<EnemyAIGrandpa>().playerHidingUnderBed = false;
					granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed3 = false;
					slendrina.GetComponent<EnemyAISlendrina>().slendrinaPassive = false;
					crouchButton.SetActive(true);
					dropButtonHolder.SetActive(true);
					shootButtonHolder.SetActive(true);
					optionButton.SetActive(true);
					soundHolder.GetComponent<soundEffects>().fromBed();
					playerHukaKnapp.GetComponent<playerCrawl>().standUpFromBed();
					player.GetComponent<FPSControllerNEW>().timeInAir = 0f;
				}
			}
		}
		if (!PlayerHiding)
		{
			button.sprite = hideTexture;
			return;
		}
		button.sprite = UnhideTexture;
	}
}
