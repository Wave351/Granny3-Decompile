// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class playerCaught
{
	public virtual void Start()
	{
		playerStop = GameObject.Find("Main Camera");
		if (PlayerPrefs.GetInt("DifficultyData") != 0)
		{
			if (PlayerPrefs.GetInt("DifficultyData") == 1)
			{
				faceSlendrinaDiffTime = 3f;
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 2)
			{
				faceSlendrinaDiffTime = 4f;
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 3)
			{
				faceSlendrinaDiffTime = 6f;
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") != 4)
			{
				return;
			}
		}
		faceSlendrinaDiffTime = 1f;
	}

	public virtual void Update()
	{
		GameObject gameController2 = default;
		GameObject gameController3 = default;
		GameObject gameController4 = default;
		GameObject gameController5 = default;
		GameObject gameController6 = default;
		GameObject gameController7 = default;
		GameObject gameController8 = default;
		GameObject gameController9 = default;
		GameObject gameController10 = default;
		GameObject gameController11 = default;
		GameObject gameController12 = default;
		GameObject gameController13 = default;
		GameObject gameController14 = default;
		GameObject gameController15 = default;
		GameObject gameController16 = default;
		GameObject gameController17 = default;
		GameObject gameController18 = default;
		GameObject gameController19 = default;
		GameObject gameController20 = default;
		GameObject gameController21 = default;
		if (testKillPlayer)
		{
			grannyTakePlayer = true;
			testKillPlayer = false;
		}
		if (testFacingSlendrina)
		{
			faceSlendrina();
		}
		if (!grannyTakePlayer || playerLostLife)
		{
			goto LAB_1032b63a;
		}
		else
		{
			gameController2 = gameController;
			playerLostLife = true;
			gameController2.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer)
			{
				goto LAB_1032b63a;
			}
			if (!granpaTakePlayer)
			{
				if (!monsterTakePlayer && !slendrinaTakePlayer && !playerIsShot)
				{
					StartCoroutine(faceGranny());
				}
				goto LAB_1032b63a;
			}
			if (playerLostLife)
			{
				goto LAB_1032b705;
			}
			gameController3 = gameController;
			playerLostLife = true;
			gameController3.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer)
			{
				goto LAB_1032b705;
			}
			if (!monsterTakePlayer)
			{
				if (!slendrinaTakePlayer && !playerIsShot)
				{
					StartCoroutine(faceGranpa());
				}
				goto LAB_1032b705;
			}
			if (playerLostLife)
			{
				goto LAB_1032b7d0;
			}
			gameController4 = gameController;
			playerLostLife = true;
			gameController4.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (!playerFallDead)
			{
				if (!explodingPlayer && !grannyTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer && !playerIsShot)
				{
					StartCoroutine(faceMonster());
				}
				goto LAB_1032b7d0;
			}
			if (playerLostLife)
			{
				goto LAB_1032b889;
			}
			gameController5 = gameController;
			playerLostLife = true;
			gameController5.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (grannyTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b889;
			}
			if (!slendrinaTakePlayer)
			{
				StartCoroutine(fallingDead());
				goto LAB_1032b889;
			}
			if (playerLostLife)
			{
				goto LAB_1032b954;
			}
			gameController6 = gameController;
			playerLostLife = true;
			gameController6.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer || monsterTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b954;
			}
			if (!playerIsShot)
			{
				StartCoroutine(slendrinaKill());
				goto LAB_1032b954;
			}
		}
		goto LAB_1032b63a_e5;
	LAB_1032b63a:;
		if (granpaTakePlayer)
		{
			if (playerLostLife)
			{
				goto LAB_1032b705;
			}
			gameController7 = gameController;
			playerLostLife = true;
			gameController7.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer)
			{
				goto LAB_1032b705;
			}
			if (!monsterTakePlayer)
			{
				if (!slendrinaTakePlayer && !playerIsShot)
				{
					StartCoroutine(faceGranpa());
				}
				goto LAB_1032b705;
			}
			if (playerLostLife)
			{
				goto LAB_1032b7d0;
			}
			gameController8 = gameController;
			playerLostLife = true;
			gameController8.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (!playerFallDead)
			{
				if (!explodingPlayer && !grannyTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer && !playerIsShot)
				{
					StartCoroutine(faceMonster());
				}
				goto LAB_1032b7d0;
			}
			if (playerLostLife)
			{
				goto LAB_1032b889;
			}
			gameController9 = gameController;
			playerLostLife = true;
			gameController9.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (grannyTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b889;
			}
			if (!slendrinaTakePlayer)
			{
				StartCoroutine(fallingDead());
				goto LAB_1032b889;
			}
			if (playerLostLife)
			{
				goto LAB_1032b954;
			}
			gameController10 = gameController;
			playerLostLife = true;
			gameController10.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer || monsterTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b954;
			}
			if (!playerIsShot)
			{
				StartCoroutine(slendrinaKill());
				goto LAB_1032b954;
			}
			if (!playerLostLife)
			{
				gameController11 = gameController;
				playerLostLife = true;
				gameController11.GetComponent<BalloonFillController>().playerInBalloon = false;
				if (!playerFallDead && !explodingPlayer && !grannyTakePlayer && !monsterTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer)
				{
					StartCoroutine(playerGetShot());
				}
			}
			if (startFOV)
			{
				if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
				{
					stopFOV = true;
					startFOV = false;
				}
				if (!stopFOV)
				{
					playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
				}
			}
			if (grannyTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (granpaTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (monsterTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			return;
		}
	LAB_1032b705:;
		if (monsterTakePlayer)
		{
			if (playerLostLife)
			{
				goto LAB_1032b7d0;
			}
			gameController12 = gameController;
			playerLostLife = true;
			gameController12.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (!playerFallDead)
			{
				if (!explodingPlayer && !grannyTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer && !playerIsShot)
				{
					StartCoroutine(faceMonster());
				}
				goto LAB_1032b7d0;
			}
			if (playerLostLife)
			{
				goto LAB_1032b889;
			}
			gameController13 = gameController;
			playerLostLife = true;
			gameController13.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (grannyTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b889;
			}
			if (!slendrinaTakePlayer)
			{
				StartCoroutine(fallingDead());
				goto LAB_1032b889;
			}
			if (playerLostLife)
			{
				goto LAB_1032b954;
			}
			gameController14 = gameController;
			playerLostLife = true;
			gameController14.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer || monsterTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b954;
			}
			if (!playerIsShot)
			{
				StartCoroutine(slendrinaKill());
				goto LAB_1032b954;
			}
			if (!playerLostLife)
			{
				gameController15 = gameController;
				playerLostLife = true;
				gameController15.GetComponent<BalloonFillController>().playerInBalloon = false;
				if (!playerFallDead && !explodingPlayer && !grannyTakePlayer && !monsterTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer)
				{
					StartCoroutine(playerGetShot());
				}
			}
			if (startFOV)
			{
				if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
				{
					stopFOV = true;
					startFOV = false;
				}
				if (!stopFOV)
				{
					playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
				}
			}
			if (grannyTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (granpaTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (monsterTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			return;
		}
	LAB_1032b7d0:;
		if (playerFallDead)
		{
			if (playerLostLife)
			{
				goto LAB_1032b889;
			}
			gameController16 = gameController;
			playerLostLife = true;
			gameController16.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (grannyTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b889;
			}
			if (!slendrinaTakePlayer)
			{
				StartCoroutine(fallingDead());
				goto LAB_1032b889;
			}
			if (playerLostLife)
			{
				goto LAB_1032b954;
			}
			gameController17 = gameController;
			playerLostLife = true;
			gameController17.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer || monsterTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b954;
			}
			if (!playerIsShot)
			{
				StartCoroutine(slendrinaKill());
				goto LAB_1032b954;
			}
			if (!playerLostLife)
			{
				gameController18 = gameController;
				playerLostLife = true;
				gameController18.GetComponent<BalloonFillController>().playerInBalloon = false;
				if (!playerFallDead && !explodingPlayer && !grannyTakePlayer && !monsterTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer)
				{
					StartCoroutine(playerGetShot());
				}
			}
			if (startFOV)
			{
				if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
				{
					stopFOV = true;
					startFOV = false;
				}
				if (!stopFOV)
				{
					playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
				}
			}
			if (grannyTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (granpaTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (monsterTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			return;
		}
	LAB_1032b889:;
		if (slendrinaTakePlayer)
		{
			if (playerLostLife)
			{
				goto LAB_1032b954;
			}
			gameController19 = gameController;
			playerLostLife = true;
			gameController19.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (playerFallDead || explodingPlayer || grannyTakePlayer || monsterTakePlayer || granpaTakePlayer)
			{
				goto LAB_1032b954;
			}
			if (!playerIsShot)
			{
				StartCoroutine(slendrinaKill());
				goto LAB_1032b954;
			}
			if (!playerLostLife)
			{
				gameController20 = gameController;
				playerLostLife = true;
				gameController20.GetComponent<BalloonFillController>().playerInBalloon = false;
				if (!playerFallDead && !explodingPlayer && !grannyTakePlayer && !monsterTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer)
				{
					StartCoroutine(playerGetShot());
				}
			}
			if (startFOV)
			{
				if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
				{
					stopFOV = true;
					startFOV = false;
				}
				if (!stopFOV)
				{
					playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
				}
			}
			if (grannyTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (granpaTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (monsterTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			return;
		}
	LAB_1032b954:;
		if (!playerIsShot)
		{
			if (startFOV)
			{
				if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
				{
					stopFOV = true;
					startFOV = false;
				}
				if (!stopFOV)
				{
					playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
				}
			}
			if (grannyTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (granpaTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			if (monsterTakePlayer)
			{
				footstepScriptHolder.GetComponent<Animation>().enabled = false;
				playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f));
			}
			return;
		}
	LAB_1032b63a_e5:;
		if (!playerLostLife)
		{
			gameController21 = gameController;
			playerLostLife = true;
			gameController21.GetComponent<BalloonFillController>().playerInBalloon = false;
			if (!playerFallDead && !explodingPlayer && !grannyTakePlayer && !monsterTakePlayer && !granpaTakePlayer && !slendrinaTakePlayer)
			{
				StartCoroutine(playerGetShot());
			}
		}
		if (startFOV)
		{
			if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
			{
				stopFOV = true;
				startFOV = false;
			}
			if (!stopFOV)
			{
				playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
			}
		}
		if (grannyTakePlayer)
		{
			footstepScriptHolder.GetComponent<Animation>().enabled = false;
			playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
		}
		if (granpaTakePlayer)
		{
			footstepScriptHolder.GetComponent<Animation>().enabled = false;
			playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
		}
		if (monsterTakePlayer)
		{
			footstepScriptHolder.GetComponent<Animation>().enabled = false;
			playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f));
		}
	}

	public virtual IEnumerator fallingDead()
	{
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().resetMouse();
		joystick.SetActive(false);
		swipe.SetActive(false);
		duckaKnapp.SetActive(false);
		optionButton.SetActive(false);
		pickUpButton.SetActive(false);
		OpenDoorButton.SetActive(false);
		mittenring.SetActive(false);
		ShootButton.SetActive(false);
		allBedButtons.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		lockpickButton.SetActive(false);
		gameController.GetComponent<InventorySystem>().DropObject();
		dooropener.GetComponent<OpenDoorsSystem>().playerTaken = true;
		seeHolder.GetComponent<PickUpSystem>().playerTaken = true;
		granny.GetComponent<EnemyAIGranny>().playerFallDead();
		granpa.GetComponent<EnemyAIGrandpa>().playerFallDead();
		gameController.GetComponent<disableText>().closeAllObjectsTexts();
		gameController.GetComponent<grannyRestartReal>().playerDead = true;
		gameController.GetComponent<granpaRestartReal>().playerDead = true;
		yield return new WaitForSeconds(2.2f);
		playerFallDead = false;
		explodingPlayer = false;
		playerLostLife = false;
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		slendrinaTakePlayer = false;
		footstepScriptHolder.GetComponent<Animation>().enabled = true;
		playerIsShot = false;
		ToEndDay();
	}

	public virtual IEnumerator faceGranny()
	{
		playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, grannyEye.position - playerEye.position, Time.deltaTime * speed, 0f));
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().resetMouse();
		slendrina.GetComponent<EnemyAISlendrina>().playerIsDead = true;
		joystick.SetActive(false);
		swipe.SetActive(false);
		duckaKnapp.SetActive(false);
		optionButton.SetActive(false);
		pickUpButton.SetActive(false);
		OpenDoorButton.SetActive(false);
		mittenring.SetActive(false);
		ShootButton.SetActive(false);
		allBedButtons.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		lockpickButton.SetActive(false);
		dooropener.GetComponent<OpenDoorsSystem>().playerTaken = true;
		seeHolder.GetComponent<PickUpSystem>().playerTaken = true;
		gameController.GetComponent<InventorySystem>().DropObject();
		gameController.GetComponent<disableText>().closeAllObjectsTexts();
		if (!soundPlaying)
		{
			soundPlaying = true;
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				soundHolder.GetComponent<soundEffects>().playerCaughtNightmare();
			}
		}
		if (granny.GetComponent<EnemyAIGranny>().playerCaughtLastTime)
		{
			yield return new WaitForSeconds(0.8f);
			if (!explodingPlayer)
			{
				player.GetComponent<FPSControllerNEW>().PlayerGetsCaught();
				gameController.GetComponent<grannyRestartReal>().playerDead = true;
				gameController.GetComponent<granpaRestartReal>().playerDead = true;
			}
			yield return new WaitForSeconds(2.8f);
			grannyTakePlayer = false;
			granpaTakePlayer = false;
			monsterTakePlayer = false;
			slendrinaTakePlayer = false;
			playerIsShot = false;
			playerLostLife = false;
			footstepScriptHolder.GetComponent<Animation>().enabled = true;
			if (!explodingPlayer)
			{
				ToEndDay();
			}
		}
		else
		{
			yield return new WaitForSeconds(2.8f);
			grannyTakePlayer = false;
			granpaTakePlayer = false;
			monsterTakePlayer = false;
			slendrinaTakePlayer = false;
			playerIsShot = false;
			playerLostLife = false;
			footstepScriptHolder.GetComponent<Animation>().enabled = true;
			if (!explodingPlayer)
			{
				ToEndDay();
			}
		}
	}

	public virtual IEnumerator faceGranpa()
	{
		playerEye.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, granpaEye.position - playerEye.position, Time.deltaTime * speed, 0f));
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().resetMouse();
		slendrina.GetComponent<EnemyAISlendrina>().playerIsDead = true;
		joystick.SetActive(false);
		swipe.SetActive(false);
		duckaKnapp.SetActive(false);
		optionButton.SetActive(false);
		pickUpButton.SetActive(false);
		OpenDoorButton.SetActive(false);
		mittenring.SetActive(false);
		ShootButton.SetActive(false);
		allBedButtons.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		lockpickButton.SetActive(false);
		dooropener.GetComponent<OpenDoorsSystem>().playerTaken = true;
		seeHolder.GetComponent<PickUpSystem>().playerTaken = true;
		gameController.GetComponent<InventorySystem>().DropObject();
		gameController.GetComponent<disableText>().closeAllObjectsTexts();
		if (!soundPlaying)
		{
			soundPlaying = true;
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				soundHolder.GetComponent<soundEffects>().playerCaughtNightmare();
			}
		}
		if (granpa.GetComponent<EnemyAIGrandpa>().playerCaughtLastTime)
		{
			yield return new WaitForSeconds(0.8f);
			if (!explodingPlayer)
			{
				player.GetComponent<FPSControllerNEW>().PlayerGetsCaught();
				gameController.GetComponent<grannyRestartReal>().playerDead = true;
				gameController.GetComponent<granpaRestartReal>().playerDead = true;
			}
			yield return new WaitForSeconds(2.8f);
			grannyTakePlayer = false;
			granpaTakePlayer = false;
			monsterTakePlayer = false;
			slendrinaTakePlayer = false;
			playerIsShot = false;
			playerLostLife = false;
			footstepScriptHolder.GetComponent<Animation>().enabled = true;
			if (!explodingPlayer)
			{
				ToEndDay();
			}
		}
		else
		{
			yield return new WaitForSeconds(2.8f);
			grannyTakePlayer = false;
			granpaTakePlayer = false;
			monsterTakePlayer = false;
			slendrinaTakePlayer = false;
			playerIsShot = false;
			playerLostLife = false;
			footstepScriptHolder.GetComponent<Animation>().enabled = true;
			if (!explodingPlayer)
			{
				ToEndDay();
			}
		}
	}

	public virtual IEnumerator faceMonster()
	{
		Vector3 vector3 = Vector3.RotateTowards(playerEye.forward, monsterEye.position - playerEye.position, Time.deltaTime * speed, 0f);
		GetComponent<AudioSource>().PlayOneShot(splashAttackSound);
		playerEye.rotation = Quaternion.LookRotation(vector3);
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().resetMouse();
		slendrina.GetComponent<EnemyAISlendrina>().playerIsDead = true;
		joystick.SetActive(false);
		swipe.SetActive(false);
		duckaKnapp.SetActive(false);
		optionButton.SetActive(false);
		pickUpButton.SetActive(false);
		OpenDoorButton.SetActive(false);
		mittenring.SetActive(false);
		ShootButton.SetActive(false);
		allBedButtons.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		lockpickButton.SetActive(false);
		dooropener.GetComponent<OpenDoorsSystem>().playerTaken = true;
		seeHolder.GetComponent<PickUpSystem>().playerTaken = true;
		gameController.GetComponent<InventorySystem>().DropObject();
		gameController.GetComponent<disableText>().closeAllObjectsTexts();
		if (!soundPlaying)
		{
			soundPlaying = true;
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				soundHolder.GetComponent<soundEffects>().playerCaughtNightmare();
			}
		}
		yield return new WaitForSeconds(1.3f);
		player.GetComponent<FPSControllerNEW>().PlayerGetsCaught();
		gameController.GetComponent<grannyRestartReal>().playerDead = true;
		gameController.GetComponent<granpaRestartReal>().playerDead = true;
		yield return new WaitForSeconds(2.8f);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		slendrinaTakePlayer = false;
		playerIsShot = false;
		playerLostLife = false;
		footstepScriptHolder.GetComponent<Animation>().enabled = true;
		if (!explodingPlayer)
		{
			ToEndDay();
		}
	}

	public void faceSlendrina()
	{
		if (!teddyInVagga)
		{
			playerSeeSlendrinaAnim.GetComponent<Animation>().Play("LookAtSlendrina");
			bloodScreenSlendrina.CrossFadeColor(new Color(1f, 1f, 1f, 1f), 3f, true, true);
			float num = Time.deltaTime * faceSlendrinaDiffTime + SlendrinaSeeTimer;
			SlendrinaSeeTimer = num;
			if (num < 0.5f)
			{
				player.GetComponent<FPSControllerNEW>().disableMouse();
			}
			else if (0.5f < num)
			{
				player.GetComponent<FPSControllerNEW>().enableMouse();
			}
			if (5f < SlendrinaSeeTimer)
			{
				slendrinaTakePlayer = true;
			}
			footstepScriptHolder.GetComponent<Animation>().enabled = false;
			float num2 = Time.deltaTime * speedTurnSlendrina;
			Vector3 vector3 = Vector3.RotateTowards(PlayerNeck.forward, slendrina.transform.position - PlayerNeck.transform.position, num2, 0f);
			playerEye.transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(playerEye.forward, slendrinaEye.transform.position - playerEye.transform.position, num2, 0f));
			PlayerNeck.transform.rotation = Quaternion.LookRotation(vector3);
			player.GetComponent<FPSControllerNEW>().slendrinaAttack();
		}
	}

	public virtual IEnumerator slendrinaKill()
	{
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().resetMouse();
		granny.GetComponent<EnemyAIGranny>().slendrinaGetPlayer = true;
		granpa.GetComponent<EnemyAIGrandpa>().slendrinaGetPlayer = true;
		footstepScriptHolder.GetComponent<Animation>().enabled = true;
		joystick.SetActive(false);
		swipe.SetActive(false);
		duckaKnapp.SetActive(false);
		optionButton.SetActive(false);
		pickUpButton.SetActive(false);
		OpenDoorButton.SetActive(false);
		mittenring.SetActive(false);
		ShootButton.SetActive(false);
		allBedButtons.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		lockpickButton.SetActive(false);
		dooropener.GetComponent<OpenDoorsSystem>().playerTaken = true;
		seeHolder.GetComponent<PickUpSystem>().playerTaken = true;
		gameController.GetComponent<InventorySystem>().DropObject();
		gameController.GetComponent<disableText>().closeAllObjectsTexts();
		gameController.GetComponent<grannyRestartReal>().playerDead = true;
		gameController.GetComponent<granpaRestartReal>().playerDead = true;
		player.GetComponent<FPSControllerNEW>().PlayerGetsCaught();
		slendrina.GetComponent<EnemyAISlendrina>().playerIsDead = true;
		yield return new WaitForSeconds(2.8f);
		GameObject player2 = player;
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		slendrinaTakePlayer = false;
		playerIsShot = false;
		playerLostLife = false;
		SlendrinaSeeTimer = 0f;
		player2.GetComponent<FPSControllerNEW>().enableMouse();
		playerSeeSlendrinaAnim.GetComponent<Animation>().Stop("LookAtSlendrina");
		ToEndDay();
	}

	public virtual IEnumerator playerGetShot()
	{
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().resetMouse();
		slendrina.GetComponent<EnemyAISlendrina>().playerIsDead = true;
		joystick.SetActive(false);
		swipe.SetActive(false);
		duckaKnapp.SetActive(false);
		optionButton.SetActive(false);
		pickUpButton.SetActive(false);
		OpenDoorButton.SetActive(false);
		mittenring.SetActive(false);
		ShootButton.SetActive(false);
		allBedButtons.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		lockpickButton.SetActive(false);
		beartrapButton.SetActive(false);
		dooropener.GetComponent<OpenDoorsSystem>().playerTaken = true;
		seeHolder.GetComponent<PickUpSystem>().playerTaken = true;
		gameController.GetComponent<InventorySystem>().DropObject();
		gameController.GetComponent<disableText>().closeAllObjectsTexts();
		gameController.GetComponent<grannyRestartReal>().playerDead = true;
		gameController.GetComponent<granpaRestartReal>().playerDead = true;
		if (!soundPlaying)
		{
			soundPlaying = true;
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				soundHolder.GetComponent<soundEffects>().playerCaughtNightmare();
			}
		}
		player.GetComponent<FPSControllerNEW>().PlayerGetsCaught();
		yield return new WaitForSeconds(2.8f);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		slendrinaTakePlayer = false;
		playerIsShot = false;
		playerLostLife = false;
		if (!explodingPlayer)
		{
			ToEndDay();
		}
	}

	public void ToEndDay()
	{
		StartCoroutine(gameController.GetComponent<EndDay>().endDay());
	}

	public playerCaught()
	{
		offScreenDot = 0.8f;
	}
}
