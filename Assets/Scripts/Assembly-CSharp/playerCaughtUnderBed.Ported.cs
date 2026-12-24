// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class playerCaughtUnderBed
{
	public virtual IEnumerator EndDayUnderBed()
	{
		mittPrick.SetActive(false);
		yield return new WaitForSeconds(1.7f);
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		gameController.GetComponent<EndDay>().FadingBlood = false;
		blackScreenTexture.CrossFadeAlpha(1f, 0.2f, false);
		yield return new WaitForSeconds(2f);
		soundHolder2.GetComponent<backgroundSound>().fadeDown = true;
		teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().playerCaught = true;
		if (GameObject.Find("PlayerRagdoll(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("PlayerRagdoll(Clone)"));
		}
		if (GameObject.Find("GranpaRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
		}
		if (GameObject.Find("GrannyRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
		}
		if (GameObject.Find("Shotgun(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("Shotgun(Clone)"));
		}
		yield return new WaitForSeconds(3f);
		allBedButtons.SetActive(true);
		if (bedCam1Holder.activeSelf)
		{
			bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
			bedCam1.GetComponent<bedEyes>().lookAtGranpa = false;
			bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
			bedCam1Holder.SetActive(false);
		}
		if (bedCam2Holder.activeSelf)
		{
			bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
			bedCam2.GetComponent<bedEyes2>().lookAtGranpa = false;
			bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
			bedCam2Holder.SetActive(false);
		}
		if (bedCam3Holder.activeSelf)
		{
			bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
			bedCam3.GetComponent<bedEyes3>().lookAtGranpa = false;
			bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
			bedCam3Holder.SetActive(false);
		}
		if (bedButton1.activeSelf)
		{
			bedButton1.GetComponent<bedButton>().PlayerHiding = false;
			bedButton1.SetActive(false);
		}
		if (bedButton2.activeSelf)
		{
			bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
			bedButton2.SetActive(false);
		}
		if (bedButton3.activeSelf)
		{
			bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
			bedButton3.SetActive(false);
		}
		Player.SetActive(true);
		playerCam.GetComponent<Camera>().fieldOfView = 60f;
		playerCam.transform.localEulerAngles = Vector3.zero;
		Player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		Player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		Player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		Player.GetComponent<FPSControllerNEW>().playerCrouch = false;
		Player.GetComponent<FPSControllerNEW>().tempGravity = false;
		Player.GetComponent<FPSControllerNEW>().ragdollIsHere = false;
		FPSControllerNEW fPSControllerNEW = Player.GetComponent<FPSControllerNEW>();
		fPSControllerNEW.SeeSlendrina = false;
		fPSControllerNEW.mainCam.transform.localEulerAngles = new Vector3(fPSControllerNEW.mainCam.transform.localEulerAngles.x, 0f, 0f);
		Player.GetComponent<FPSControllerNEW>().resetMouse();
		playerHead.transform.localEulerAngles = Vector3.zero;
		PickUpHolder.GetComponent<PickUpSystem>().playerTaken = false;
		DoorHolder.GetComponent<OpenDoorsSystem>().playerTaken = false;
		Player.GetComponent<playerCaught>().soundPlaying = false;
		DoorHolder.GetComponent<OpenDoorsSystem>().playerTaken = true;
		PickUpHolder.GetComponent<PickUpSystem>().playerTaken = true;
		gameController.GetComponent<InventorySystem>().CheckInventory();
		if (Granpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn)
		{
			gameController.GetComponent<granpaRestartReal>().playerDead = true;
		}
		if (Granny.GetComponent<EnemyAIGranny>().ragdollSpawn)
		{
			gameController.GetComponent<grannyRestartReal>().playerDead = true;
		}
		GameObject gameObject2 = GameObject.Find("Main Camera");
		playerStop = gameObject2;
		playerStopscript = (MonoBehaviour)gameObject2.GetComponent("CameraFollowExample");
		playerCam.transform.localEulerAngles = Vector3.zero;
		yield return new WaitForSeconds(0.1f);
		if (GameObject.Find("Shotgun(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("Shotgun(Clone)"));
		}
		if (GameObject.Find("BearTrap(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("BearTrap(Clone)"));
		}
		DoorHolder.GetComponent<OpenDoorsSystem>().playerTaken = false;
		PickUpHolder.GetComponent<PickUpSystem>().playerTaken = false;
		dropButtonHolder.SetActive(true);
		shootButtonHolder.SetActive(true);
		dropButton.SetActive(false);
		Player.transform.position = PlayerStartPos.position;
		Player.transform.rotation = PlayerStartPos.rotation;
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			Granny.SetActive(false);
			Granny.transform.position = GrannyStartPos.position;
			Granny.SetActive(true);
			Granpa.SetActive(false);
			Granpa.transform.position = GranpaStartPos.position;
			Granpa.SetActive(true);
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				Granny.SetActive(false);
				Granny.transform.position = GrannyStartPos.position;
				Granny.SetActive(true);
				crouchButton.SetActive(false);
				optionButton.SetActive(false);
				allBedButtons.SetActive(true);
				if (bedCam1Holder.activeSelf)
				{
					bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
					bedCam1.GetComponent<bedEyes>().lookAtGranpa = false;
					bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
					bedCam1Holder.SetActive(false);
				}
				if (bedCam2Holder.activeSelf)
				{
					bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
					bedCam2.GetComponent<bedEyes2>().lookAtGranpa = false;
					bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
					bedCam2Holder.SetActive(false);
				}
				if (bedCam3Holder.activeSelf)
				{
					bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
					bedCam3.GetComponent<bedEyes3>().lookAtGranpa = false;
					bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
					bedCam3Holder.SetActive(false);
				}
				if (bedButton1.activeSelf)
				{
					bedButton1.GetComponent<bedButton>().PlayerHiding = false;
					bedButton1.SetActive(false);
				}
				if (bedButton2.activeSelf)
				{
					bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
					bedButton2.SetActive(false);
				}
				if (bedButton3.activeSelf)
				{
					bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
					bedButton3.SetActive(false);
				}
				Player.SetActive(false);
				Player.transform.position = PlayerSpawnPosition_1.position;
				Player.transform.rotation = PlayerSpawnPosition_1.rotation;
				Player.SetActive(true);
				Granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				Granny.GetComponent<EnemyAIGranny>().attackingPlayer = false;
				Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
				Granny.GetComponent<EnemyAIGranny>().enabled = false;
				Granny.GetComponent<EnemyAIGranny>().grannyLookUnderBed = false;
				Granny.GetComponent<EnemyAIGranny>().hidingUnderBed1 = false;
				Granny.GetComponent<EnemyAIGranny>().hidingUnderBed2 = false;
				Granny.GetComponent<EnemyAIGranny>().hidingUnderBed3 = false;
				Granny.GetComponent<EnemyAIGranny>().playerHidingUnderBed = false;
				Granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = false;
				Granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
				Granny.GetComponent<EnemyAIGranny>().waypointStop = false;
				Granny.GetComponent<EnemyAIGranny>().timer = 20f;
				Granny.GetComponent<EnemyAIGranny>().seePlayerTimer = false;
				Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
				Granny.GetComponent<EnemyAIGranny>().getStunned = false;
				Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
				Granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
				Granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
				gameController.GetComponent<grannyRestartReal>().startTimer2 = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<grannyRestartReal>().haveFinishedSpawn = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				Granpa.GetComponent<EnemyAIGrandpa>().attackingPlayer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
				Granpa.GetComponent<EnemyAIGrandpa>().grannyLookUnderBed = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed1 = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed2 = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed3 = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerHidingUnderBed = false;
				Granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
				Granpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hitByGun = false;
				Granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
				Granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				Granpa.GetComponent<EnemyAIGrandpa>().seePlayerTimer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
				Granpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
				gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
				gameController.GetComponent<granpaRestartReal>().startTimer2 = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().haveFinishedSpawn = false;
				granpaWeapon.SetActive(true);
				slendrina.GetComponent<EnemyAISlendrina>().slendrinaPassive = false;
				mittPrick.SetActive(false);
				gameController.GetComponent<resetDay>().resetDays();
				FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = false;
				FireplaceHolder.GetComponent<FireplaceTimer>().fireTimer = 0f;
				Fire.SetActive(false);
				if (!FireplaceHolder.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				if (gameController.GetComponent<StartNewDay>().DayCounter != 5f)
				{
					ScreenSwipe.GetComponent<Footsteps>().walkWater = false;
					ScreenSwipe.GetComponent<Footsteps>().walkGrus = false;
					ScreenSwipe.GetComponent<Footsteps>().walkConcrete = false;
					Player.SetActive(false);
					Player.transform.position = PlayerSpawnPosition_1.position;
					Player.transform.rotation = PlayerSpawnPosition_1.rotation;
					Player.SetActive(true);
					playerHukarSigButton.GetComponent<playerCrawl>().standUp();
					gameController.GetComponent<resetDay>().resetDays();
					StartCoroutine(daysCountHolder.GetComponent<StartNewDay>().newDay());
					backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
					backgroundSound.GetComponent<backgroundSound>().fadeUp = true;
					bedButton1.SetActive(false);
					bedButton2.SetActive(false);
					bedButton3.SetActive(false);
					beartrapDestroy();
					yield break;
				}
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				StartCoroutine(GameOver());
				beartrapDestroy();
				yield break;
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
			{
				Granpa.SetActive(false);
				Granpa.transform.position = GranpaStartPos.position;
				Granpa.SetActive(true);
				crouchButton.SetActive(false);
				optionButton.SetActive(false);
				allBedButtons.SetActive(true);
				if (bedCam1Holder.activeSelf)
				{
					bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
					bedCam1.GetComponent<bedEyes>().lookAtGranpa = false;
					bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
					bedCam1Holder.SetActive(false);
				}
				if (bedCam2Holder.activeSelf)
				{
					bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
					bedCam2.GetComponent<bedEyes2>().lookAtGranpa = false;
					bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
					bedCam2Holder.SetActive(false);
				}
				if (bedCam3Holder.activeSelf)
				{
					bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
					bedCam3.GetComponent<bedEyes3>().lookAtGranpa = false;
					bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
					bedCam3Holder.SetActive(false);
				}
				if (bedButton1.activeSelf)
				{
					bedButton1.GetComponent<bedButton>().PlayerHiding = false;
					bedButton1.SetActive(false);
				}
				if (bedButton2.activeSelf)
				{
					bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
					bedButton2.SetActive(false);
				}
				if (bedButton3.activeSelf)
				{
					bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
					bedButton3.SetActive(false);
				}
				Player.SetActive(false);
				Player.transform.position = PlayerSpawnPosition_1.position;
				Player.transform.rotation = PlayerSpawnPosition_1.rotation;
				Player.SetActive(true);
				Granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				Granny.GetComponent<EnemyAIGranny>().attackingPlayer = false;
				Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
				Granny.GetComponent<EnemyAIGranny>().enabled = false;
				Granny.GetComponent<EnemyAIGranny>().grannyLookUnderBed = false;
				Granny.GetComponent<EnemyAIGranny>().hidingUnderBed1 = false;
				Granny.GetComponent<EnemyAIGranny>().hidingUnderBed2 = false;
				Granny.GetComponent<EnemyAIGranny>().hidingUnderBed3 = false;
				Granny.GetComponent<EnemyAIGranny>().playerHidingUnderBed = false;
				Granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = false;
				Granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
				Granny.GetComponent<EnemyAIGranny>().waypointStop = false;
				Granny.GetComponent<EnemyAIGranny>().timer = 20f;
				Granny.GetComponent<EnemyAIGranny>().seePlayerTimer = false;
				Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
				Granny.GetComponent<EnemyAIGranny>().getStunned = false;
				Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
				Granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
				Granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
				gameController.GetComponent<grannyRestartReal>().startTimer2 = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<grannyRestartReal>().haveFinishedSpawn = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				Granpa.GetComponent<EnemyAIGrandpa>().attackingPlayer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
				Granpa.GetComponent<EnemyAIGrandpa>().grannyLookUnderBed = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed1 = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed2 = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed3 = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerHidingUnderBed = false;
				Granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
				Granpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn = false;
				Granpa.GetComponent<EnemyAIGrandpa>().hitByGun = false;
				Granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
				Granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				Granpa.GetComponent<EnemyAIGrandpa>().seePlayerTimer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
				Granpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
				Granpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
				Granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
				gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
				gameController.GetComponent<granpaRestartReal>().startTimer2 = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().haveFinishedSpawn = false;
				granpaWeapon.SetActive(true);
				slendrina.GetComponent<EnemyAISlendrina>().slendrinaPassive = false;
				mittPrick.SetActive(false);
				gameController.GetComponent<resetDay>().resetDays();
				FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = false;
				FireplaceHolder.GetComponent<FireplaceTimer>().fireTimer = 0f;
				Fire.SetActive(false);
				if (!FireplaceHolder.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				if (gameController.GetComponent<StartNewDay>().DayCounter != 5f)
				{
					ScreenSwipe.GetComponent<Footsteps>().walkWater = false;
					ScreenSwipe.GetComponent<Footsteps>().walkGrus = false;
					ScreenSwipe.GetComponent<Footsteps>().walkConcrete = false;
					Player.SetActive(false);
					Player.transform.position = PlayerSpawnPosition_1.position;
					Player.transform.rotation = PlayerSpawnPosition_1.rotation;
					Player.SetActive(true);
					playerHukarSigButton.GetComponent<playerCrawl>().standUp();
					gameController.GetComponent<resetDay>().resetDays();
					StartCoroutine(daysCountHolder.GetComponent<StartNewDay>().newDay());
					backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
					backgroundSound.GetComponent<backgroundSound>().fadeUp = true;
					bedButton1.SetActive(false);
					bedButton2.SetActive(false);
					bedButton3.SetActive(false);
					beartrapDestroy();
					yield break;
				}
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				StartCoroutine(GameOver());
				beartrapDestroy();
				yield break;
			}
		}
		crouchButton.SetActive(false);
		optionButton.SetActive(false);
		allBedButtons.SetActive(true);
		if (bedCam1Holder.activeSelf)
		{
			bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
			bedCam1.GetComponent<bedEyes>().lookAtGranpa = false;
			bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
			bedCam1Holder.SetActive(false);
		}
		if (bedCam2Holder.activeSelf)
		{
			bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
			bedCam2.GetComponent<bedEyes2>().lookAtGranpa = false;
			bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
			bedCam2Holder.SetActive(false);
		}
		if (bedCam3Holder.activeSelf)
		{
			bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
			bedCam3.GetComponent<bedEyes3>().lookAtGranpa = false;
			bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
			bedCam3Holder.SetActive(false);
		}
		if (bedButton1.activeSelf)
		{
			bedButton1.GetComponent<bedButton>().PlayerHiding = false;
			bedButton1.SetActive(false);
		}
		if (bedButton2.activeSelf)
		{
			bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
			bedButton2.SetActive(false);
		}
		if (bedButton3.activeSelf)
		{
			bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
			bedButton3.SetActive(false);
		}
		Player.SetActive(false);
		Player.transform.position = PlayerSpawnPosition_1.position;
		Player.transform.rotation = PlayerSpawnPosition_1.rotation;
		Player.SetActive(true);
		Granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
		Granny.GetComponent<EnemyAIGranny>().attackingPlayer = false;
		Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
		Granny.GetComponent<EnemyAIGranny>().enabled = false;
		Granny.GetComponent<EnemyAIGranny>().grannyLookUnderBed = false;
		Granny.GetComponent<EnemyAIGranny>().hidingUnderBed1 = false;
		Granny.GetComponent<EnemyAIGranny>().hidingUnderBed2 = false;
		Granny.GetComponent<EnemyAIGranny>().hidingUnderBed3 = false;
		Granny.GetComponent<EnemyAIGranny>().playerHidingUnderBed = false;
		Granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = false;
		Granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
		Granny.GetComponent<EnemyAIGranny>().waypointStop = false;
		Granny.GetComponent<EnemyAIGranny>().timer = 20f;
		Granny.GetComponent<EnemyAIGranny>().seePlayerTimer = false;
		Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
		Granny.GetComponent<EnemyAIGranny>().getStunned = false;
		Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
		Granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
		Granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
		gameController.GetComponent<grannyRestartReal>().startTimer2 = false;
		gameController.GetComponent<grannyRestartReal>().playerDead = false;
		gameController.GetComponent<grannyRestartReal>().haveFinishedSpawn = false;
		Granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
		Granpa.GetComponent<EnemyAIGrandpa>().attackingPlayer = false;
		Granpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
		Granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
		Granpa.GetComponent<EnemyAIGrandpa>().grannyLookUnderBed = false;
		Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed1 = false;
		Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed2 = false;
		Granpa.GetComponent<EnemyAIGrandpa>().hidingUnderBed3 = false;
		Granpa.GetComponent<EnemyAIGrandpa>().playerHidingUnderBed = false;
		Granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = false;
		Granpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
		Granpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn = false;
		Granpa.GetComponent<EnemyAIGrandpa>().hitByGun = false;
		Granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
		Granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
		Granpa.GetComponent<EnemyAIGrandpa>().seePlayerTimer = false;
		Granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
		Granpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
		Granpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
		Granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
		Granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
		gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
		gameController.GetComponent<granpaRestartReal>().startTimer2 = false;
		gameController.GetComponent<granpaRestartReal>().playerDead = false;
		gameController.GetComponent<granpaRestartReal>().haveFinishedSpawn = false;
		granpaWeapon.SetActive(true);
		slendrina.GetComponent<EnemyAISlendrina>().slendrinaPassive = false;
		mittPrick.SetActive(false);
		gameController.GetComponent<resetDay>().resetDays();
		FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = false;
		FireplaceHolder.GetComponent<FireplaceTimer>().fireTimer = 0f;
		Fire.SetActive(false);
		if (!FireplaceHolder.GetComponent<FireplaceTimer>().crowDead)
		{
			Crow.SetActive(true);
		}
		if (gameController.GetComponent<StartNewDay>().DayCounter != 5f)
		{
			ScreenSwipe.GetComponent<Footsteps>().walkWater = false;
			ScreenSwipe.GetComponent<Footsteps>().walkGrus = false;
			ScreenSwipe.GetComponent<Footsteps>().walkConcrete = false;
			Player.SetActive(false);
			Player.transform.position = PlayerSpawnPosition_1.position;
			Player.transform.rotation = PlayerSpawnPosition_1.rotation;
			Player.SetActive(true);
			playerHukarSigButton.GetComponent<playerCrawl>().standUp();
			gameController.GetComponent<resetDay>().resetDays();
			StartCoroutine(daysCountHolder.GetComponent<StartNewDay>().newDay());
			backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
			backgroundSound.GetComponent<backgroundSound>().fadeUp = true;
			bedButton1.SetActive(false);
			bedButton2.SetActive(false);
			bedButton3.SetActive(false);
			beartrapDestroy();
			yield break;
		}
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		StartCoroutine(GameOver());
		beartrapDestroy();
	}

	public virtual void beartrapDestroy()
	{
		GameObject[] gameObject2 = GameObject.FindGameObjectsWithTag("BearTrapActivated");
		beartraps = gameObject2;
		int n = 16;
		int n2 = 0;
		for (; n2 < gameObject2.Length; n2 += 1)
		{
			UnityEngine.Object.Destroy(beartraps[n2]);
			gameObject2 = beartraps;
			n += 4;
		}
	}

	public virtual IEnumerator GameOver()
	{
		yield return new WaitForSeconds(1.1f);
		gameController.GetComponent<playerDead>().randomGameOverScene();
	}
}
