// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class PlayerWindowController
{
	public virtual void Start()
	{

	}

	public virtual void jumpIn()
	{
		granny.GetComponent<EnemyAIGranny>().seePlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().seePlayer = false;
		player.SetActive(false);
		camOutdoor.SetActive(true);
		player.GetComponent<FPSControllerNEW>().canNotCrouch = true;
		shotButtons.SetActive(false);
		dropButton.SetActive(false);
		InHandObjects.SetActive(false);
		camOutdoor.GetComponent<Animation>().Play("PlayerJumpWindow");
		camOutdoor.GetComponent<Animation>()["PlayerJumpWindow"].speed = 1.3f;
		climbSound.SetActive(true);
		StartCoroutine(playerSpawnInside());
	}

	public virtual IEnumerator playerSpawnInside()
	{
		yield return new WaitForSeconds(3.4f);
		player.transform.position = PlayerInPos.position;
		player.transform.localEulerAngles = Vector3.zero;
		player.SetActive(true);
		camOutdoor.SetActive(false);
		player.GetComponent<FPSControllerNEW>().canNotCrouch = false;
		shotButtons.SetActive(true);
		dropButton.SetActive(true);
		InHandObjects.SetActive(true);
		player.GetComponent<FPSControllerNEW>().resetPlayerMovement();
		player.GetComponent<FPSControllerNEW>().resetMouse();
		checkDoor.GetComponent<OpenDoorsSystem>().blockingTextShowed = true;
		crowBarDoor.name = "CrowbarInPlace";
		windowController.SetActive(false);
	}
}
