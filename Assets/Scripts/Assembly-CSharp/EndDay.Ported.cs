// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;
using com.ootii.Actors.BoneControllers;

public partial class EndDay
{
	private void Start()
	{
		if (!noGranny_Granpa)
		{
			granny.SetActive(false);
			granny.transform.position = grannyStartPos1.position;
			granny.SetActive(true);
			granpa.SetActive(false);
			granpa.transform.position = granpaStartPos1.position;
			granpa.SetActive(true);
		}
		monster.SetActive(false);
		monster.transform.position = monsterStartPos1.position;
		monster.transform.rotation = monsterStartPos1.rotation;
		monster.SetActive(true);
		bloodScreenTexture.CrossFadeAlpha(0f, 1f, false);
	}

	public virtual void Update()
	{
		UnityEngine.UI.Image bloodScreenTexture2 = bloodScreenTexture;
		if (!FadingBlood)
		{
			fadeUpMusic = false;
			bloodScreenTexture2.CrossFadeAlpha(0f, 2f, false);
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.1f;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				GetComponent<AudioSource>().volume = 0f;
			}
		}
		else
		{
			bloodScreenTexture2.CrossFadeAlpha(1f, 2f, false);
			if (!fadeUpMusic)
			{
				GetComponent<AudioSource>().volume = Time.deltaTime * 0.4f + GetComponent<AudioSource>().volume;
				if (0.7f < GetComponent<AudioSource>().volume)
				{
					fadeUpMusic = true;
					GetComponent<AudioSource>().volume = 0.7f;
					return;
				}
			}
		}
	}

	public virtual IEnumerator endDay()
	{
		GameObject granpa2 = default;
		if (enDayStart)
		{
			yield break;
		}
		UnityEngine.Cursor.visible = false;
		UnityEngine.Screen.lockCursor = true;
		enDayStart = true;
		FadingBlood = false;
		blackScreenTexture.CrossFadeAlpha(1f, 0.8f, false);
		yield return new WaitForSeconds(1.5f);
		gameController.GetComponent<grannyRestartReal>().playerDead = true;
		gameController.GetComponent<granpaRestartReal>().playerDead = true;
		backgroundSound.GetComponent<backgroundSound>().fadeDown = true;
		backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().playerCaught = true;
		mainCam.SetActive(true);
		DoorHolder.GetComponent<OpenDoorsSystem>().playerInBalloon = false;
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
		if (GameObject.Find("BearTrap(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("BearTrap(Clone)"));
		}
		yield return new WaitForSeconds(2f);
		mainCam.GetComponent<Camera>().fieldOfView = 60f;
		swipe.SetActive(true);
		playerCam.transform.localEulerAngles = Vector3.zero;
		Player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		Player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		Player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		Player.GetComponent<FPSControllerNEW>().playerCrouch = false;
		Player.GetComponent<FPSControllerNEW>().tempGravity = false;
		Player.GetComponent<FPSControllerNEW>().ragdollIsHere = false;
		Player.GetComponent<FPSControllerNEW>().enableMouse();
		Player.GetComponent<FPSControllerNEW>().resetPlayerMovement();
		Player.GetComponent<FPSControllerNEW>().resetMouse();
		Player.GetComponent<FPSControllerNEW>().canNotCrouch = false;
		Player.GetComponent<FPSControllerNEW>().onElevator = false;
		Player.transform.SetParent(null);
		gameController.GetComponent<MathissControls>().playerUnderHiss = false;
		playerHead.transform.localEulerAngles = Vector3.zero;
		PickUpHolder.GetComponent<PickUpSystem>().playerTaken = false;
		DoorHolder.GetComponent<OpenDoorsSystem>().playerTaken = false;
		Player.GetComponent<playerCaught>().soundPlaying = false;
		playerHukarSigButton.GetComponent<playerCrawl>().playerIsStuck = false;
		Player.transform.localScale = new Vector3(1.547847f, 1.547846f, 0f);
		shootButtonHolder.SetActive(true);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			granny.SetActive(false);
			granny.transform.position = grannyStartPos1.position;
			granny.SetActive(true);
			granpa.SetActive(false);
			granpa.transform.position = granpaStartPos1.position;
			granpa2 = granpa;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
				{
					granny.GetComponent<EnemyAIGranny>().attackingPlayer = false;
					granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
					granny.GetComponent<EnemyAIGranny>().enabled = false;
					granny.GetComponent<EnemyAIGranny>().dontHitPlayer = false;
					granny.GetComponent<EnemyAIGranny>().GrannyGonnaSmack = false;
					granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
					granny.GetComponent<EnemyAIGranny>().waypointStop = true;
					granny.GetComponent<EnemyAIGranny>().timer = 20f;
					granny.GetComponent<EnemyAIGranny>().seePlayerTimer = false;
					granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
					granny.GetComponent<EnemyAIGranny>().GrannyMoving = false;
					granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = false;
					granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = false;
					granny.GetComponent<EnemyAIGranny>().slendrinaGetPlayer = false;
					granny.GetComponent<EnemyAIGranny>().walkingWater = false;
					granny.GetComponent<EnemyAIGranny>().navComponent.enabled = true;
					granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
					granny.GetComponent<EnemyAIGranny>().getStunned = false;
					granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
					granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
					granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
					grannyEye.GetComponent<EnemyEye>().PlayerUnhideShadow();
					gameController.GetComponent<grannyRestartReal>().startTimer2 = false;
					gameController.GetComponent<grannyRestartReal>().playerDead = false;
					gameController.GetComponent<grannyRestartReal>().haveFinishedSpawn = false;
					granpa.GetComponent<EnemyAIGrandpa>().attackingPlayer = false;
					granpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
					granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
					granpa.GetComponent<EnemyAIGrandpa>().dontHitPlayer = false;
					granpa.GetComponent<EnemyAIGrandpa>().GrannyGonnaSmack = false;
					granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
					granpa.GetComponent<EnemyAIGrandpa>().waypointStop = true;
					granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
					granpa.GetComponent<EnemyAIGrandpa>().seePlayerTimer = false;
					granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
					granpa.GetComponent<EnemyAIGrandpa>().GrannyMoving = false;
					granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = false;
					granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = false;
					granpa.GetComponent<EnemyAIGrandpa>().slendrinaGetPlayer = false;
					granpa.GetComponent<EnemyAIGrandpa>().walkingWater = false;
					granpa.GetComponent<EnemyAIGrandpa>().navComponent.enabled = true;
					granpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
					granpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
					granpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
					granpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
					granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
					granpa.GetComponent<EnemyAIGrandpa>().granpaWillShoot = false;
					granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
					granpaEye.GetComponent<EnemyEyeGranpa>().PlayerUnhideShadow();
					gameController.GetComponent<granpaRestartReal>().startTimer2 = false;
					gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
					gameController.GetComponent<granpaRestartReal>().playerDead = false;
					gameController.GetComponent<granpaRestartReal>().haveFinishedSpawn = false;
					granpaWeapon.SetActive(true);
					monster.GetComponent<MoatMonsterControls>().huntPlayer = false;
					monster.GetComponent<MoatMonsterControls>().playerDead = false;
					monster.GetComponent<MoatMonsterControls>().huntingPlayer = false;
					monster.GetComponent<MoatMonsterControls>().hitByGun = false;
					monster.GetComponent<MoatMonsterControls>().animPlayed = false;
					monster.GetComponent<MoatMonsterControls>().hitByGunTimer = 0f;
					monster.GetComponent<Collider>().enabled = false;
					monster.tag = "Untagged";
					StartCoroutine(slendrina.GetComponent<EnemyAISlendrina>().startSlendrina());
					boneControllerGranny.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
					boneControllerGranpa.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
					Player.GetComponent<CharacterController>().slopeLimit = 50f;
					Player.GetComponent<CharacterController>().stepOffset = 0.09f;
					Player.GetComponent<CharacterController>().skinWidth = 0.1f;
					Player.GetComponent<CharacterController>().radius = 0.2f;
					Player.GetComponent<CharacterController>().height = 2.55f;
					Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.52f, 0f);
					fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
					fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
					fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
					fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
					StartCoroutine(gameController.GetComponent<furnitureControlls>().cleanUp());
					FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = false;
					FireplaceHolder.GetComponent<FireplaceTimer>().fireTimer = 0f;
					Fire.SetActive(false);
					if (!FireplaceHolder.GetComponent<FireplaceTimer>().crowDead)
					{
						Crow.SetActive(true);
					}
					enDayStart = false;
					if (GameObject.FindGameObjectsWithTag("noiseobject") != null)
					{
						NPoints = GameObject.FindGameObjectsWithTag("noiseobject");
						int n = 16;
						int n2 = 0;
						for (; n2 < NPoints.Length; n2 += 1)
						{
							UnityEngine.Object.Destroy(NPoints[n2]);
							n += 4;
						}
					}
					if (gameController.GetComponent<StartNewDay>().DayCounter != 5f)
					{
						footstepsHolder.GetComponent<Footsteps>().walkWater = false;
						footstepsHolder.GetComponent<Footsteps>().walkGrus = false;
						footstepsHolder.GetComponent<Footsteps>().walkConcrete = false;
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
						yield break;
					}
					fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
					fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
					fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
					fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
					StartCoroutine(GameOver());
					yield break;
				}
				granpa.SetActive(false);
				granpa.transform.position = granpaStartPos1.position;
				granpa.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().attackingPlayer = false;
				granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
				granny.GetComponent<EnemyAIGranny>().enabled = false;
				granny.GetComponent<EnemyAIGranny>().dontHitPlayer = false;
				granny.GetComponent<EnemyAIGranny>().GrannyGonnaSmack = false;
				granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
				granny.GetComponent<EnemyAIGranny>().waypointStop = true;
				granny.GetComponent<EnemyAIGranny>().timer = 20f;
				granny.GetComponent<EnemyAIGranny>().seePlayerTimer = false;
				granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
				granny.GetComponent<EnemyAIGranny>().GrannyMoving = false;
				granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = false;
				granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = false;
				granny.GetComponent<EnemyAIGranny>().slendrinaGetPlayer = false;
				granny.GetComponent<EnemyAIGranny>().walkingWater = false;
				granny.GetComponent<EnemyAIGranny>().navComponent.enabled = true;
				granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
				granny.GetComponent<EnemyAIGranny>().getStunned = false;
				granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
				granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
				granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
				grannyEye.GetComponent<EnemyEye>().PlayerUnhideShadow();
				gameController.GetComponent<grannyRestartReal>().startTimer2 = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<grannyRestartReal>().haveFinishedSpawn = false;
				granpa.GetComponent<EnemyAIGrandpa>().attackingPlayer = false;
				granpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
				granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
				granpa.GetComponent<EnemyAIGrandpa>().dontHitPlayer = false;
				granpa.GetComponent<EnemyAIGrandpa>().GrannyGonnaSmack = false;
				granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
				granpa.GetComponent<EnemyAIGrandpa>().waypointStop = true;
				granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				granpa.GetComponent<EnemyAIGrandpa>().seePlayerTimer = false;
				granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
				granpa.GetComponent<EnemyAIGrandpa>().GrannyMoving = false;
				granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = false;
				granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = false;
				granpa.GetComponent<EnemyAIGrandpa>().slendrinaGetPlayer = false;
				granpa.GetComponent<EnemyAIGrandpa>().walkingWater = false;
				granpa.GetComponent<EnemyAIGrandpa>().navComponent.enabled = true;
				granpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
				granpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
				granpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
				granpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
				granpa.GetComponent<EnemyAIGrandpa>().granpaWillShoot = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
				granpaEye.GetComponent<EnemyEyeGranpa>().PlayerUnhideShadow();
				gameController.GetComponent<granpaRestartReal>().startTimer2 = false;
				gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().haveFinishedSpawn = false;
				granpaWeapon.SetActive(true);
				monster.GetComponent<MoatMonsterControls>().huntPlayer = false;
				monster.GetComponent<MoatMonsterControls>().playerDead = false;
				monster.GetComponent<MoatMonsterControls>().huntingPlayer = false;
				monster.GetComponent<MoatMonsterControls>().hitByGun = false;
				monster.GetComponent<MoatMonsterControls>().animPlayed = false;
				monster.GetComponent<MoatMonsterControls>().hitByGunTimer = 0f;
				monster.GetComponent<Collider>().enabled = false;
				monster.tag = "Untagged";
				StartCoroutine(slendrina.GetComponent<EnemyAISlendrina>().startSlendrina());
				boneControllerGranny.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
				boneControllerGranpa.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
				Player.GetComponent<CharacterController>().slopeLimit = 50f;
				Player.GetComponent<CharacterController>().stepOffset = 0.09f;
				Player.GetComponent<CharacterController>().skinWidth = 0.1f;
				Player.GetComponent<CharacterController>().radius = 0.2f;
				Player.GetComponent<CharacterController>().height = 2.55f;
				Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.52f, 0f);
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				StartCoroutine(gameController.GetComponent<furnitureControlls>().cleanUp());
				FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = false;
				FireplaceHolder.GetComponent<FireplaceTimer>().fireTimer = 0f;
				Fire.SetActive(false);
				if (!FireplaceHolder.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				enDayStart = false;
				if (GameObject.FindGameObjectsWithTag("noiseobject") != null)
				{
					NPoints = GameObject.FindGameObjectsWithTag("noiseobject");
					int n3 = 16;
					int n4 = 0;
					for (; n4 < NPoints.Length; n4 += 1)
					{
						UnityEngine.Object.Destroy(NPoints[n4]);
						n3 += 4;
					}
				}
				if (gameController.GetComponent<StartNewDay>().DayCounter != 5f)
				{
					footstepsHolder.GetComponent<Footsteps>().walkWater = false;
					footstepsHolder.GetComponent<Footsteps>().walkGrus = false;
					footstepsHolder.GetComponent<Footsteps>().walkConcrete = false;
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
					yield break;
				}
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				StartCoroutine(GameOver());
				yield break;
			}
			granny.SetActive(false);
			granny.transform.position = grannyStartPos1.position;
			granpa2 = granny;
		}
		granpa2.SetActive(true);
		granny.GetComponent<EnemyAIGranny>().attackingPlayer = false;
		granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
		granny.GetComponent<EnemyAIGranny>().enabled = false;
		granny.GetComponent<EnemyAIGranny>().dontHitPlayer = false;
		granny.GetComponent<EnemyAIGranny>().GrannyGonnaSmack = false;
		granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
		granny.GetComponent<EnemyAIGranny>().waypointStop = true;
		granny.GetComponent<EnemyAIGranny>().timer = 20f;
		granny.GetComponent<EnemyAIGranny>().seePlayerTimer = false;
		granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
		granny.GetComponent<EnemyAIGranny>().GrannyMoving = false;
		granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = false;
		granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = false;
		granny.GetComponent<EnemyAIGranny>().slendrinaGetPlayer = false;
		granny.GetComponent<EnemyAIGranny>().walkingWater = false;
		granny.GetComponent<EnemyAIGranny>().navComponent.enabled = true;
		granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
		granny.GetComponent<EnemyAIGranny>().getStunned = false;
		granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
		granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
		granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
		grannyEye.GetComponent<EnemyEye>().PlayerUnhideShadow();
		gameController.GetComponent<grannyRestartReal>().startTimer2 = false;
		gameController.GetComponent<grannyRestartReal>().playerDead = false;
		gameController.GetComponent<grannyRestartReal>().haveFinishedSpawn = false;
		granpa.GetComponent<EnemyAIGrandpa>().attackingPlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
		granpa.GetComponent<EnemyAIGrandpa>().dontHitPlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().GrannyGonnaSmack = false;
		granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
		granpa.GetComponent<EnemyAIGrandpa>().waypointStop = true;
		granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
		granpa.GetComponent<EnemyAIGrandpa>().seePlayerTimer = false;
		granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
		granpa.GetComponent<EnemyAIGrandpa>().GrannyMoving = false;
		granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().slendrinaGetPlayer = false;
		granpa.GetComponent<EnemyAIGrandpa>().walkingWater = false;
		granpa.GetComponent<EnemyAIGrandpa>().navComponent.enabled = true;
		granpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
		granpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
		granpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
		granpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
		granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
		granpa.GetComponent<EnemyAIGrandpa>().granpaWillShoot = false;
		granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
		granpaEye.GetComponent<EnemyEyeGranpa>().PlayerUnhideShadow();
		gameController.GetComponent<granpaRestartReal>().startTimer2 = false;
		gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
		gameController.GetComponent<granpaRestartReal>().playerDead = false;
		gameController.GetComponent<granpaRestartReal>().haveFinishedSpawn = false;
		granpaWeapon.SetActive(true);
		monster.GetComponent<MoatMonsterControls>().huntPlayer = false;
		monster.GetComponent<MoatMonsterControls>().playerDead = false;
		monster.GetComponent<MoatMonsterControls>().huntingPlayer = false;
		monster.GetComponent<MoatMonsterControls>().hitByGun = false;
		monster.GetComponent<MoatMonsterControls>().animPlayed = false;
		monster.GetComponent<MoatMonsterControls>().hitByGunTimer = 0f;
		monster.GetComponent<Collider>().enabled = false;
		monster.tag = "Untagged";
		StartCoroutine(slendrina.GetComponent<EnemyAISlendrina>().startSlendrina());
		boneControllerGranny.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
		boneControllerGranpa.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
		Player.GetComponent<CharacterController>().slopeLimit = 50f;
		Player.GetComponent<CharacterController>().stepOffset = 0.09f;
		Player.GetComponent<CharacterController>().skinWidth = 0.1f;
		Player.GetComponent<CharacterController>().radius = 0.2f;
		Player.GetComponent<CharacterController>().height = 2.55f;
		Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.52f, 0f);
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		StartCoroutine(gameController.GetComponent<furnitureControlls>().cleanUp());
		FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = false;
		FireplaceHolder.GetComponent<FireplaceTimer>().fireTimer = 0f;
		Fire.SetActive(false);
		if (!FireplaceHolder.GetComponent<FireplaceTimer>().crowDead)
		{
			Crow.SetActive(true);
		}
		enDayStart = false;
		if (GameObject.FindGameObjectsWithTag("noiseobject") != null)
		{
			NPoints = GameObject.FindGameObjectsWithTag("noiseobject");
			int n5 = 16;
			int n6 = 0;
			for (; n6 < NPoints.Length; n6 += 1)
			{
				UnityEngine.Object.Destroy(NPoints[n6]);
				n5 += 4;
			}
		}
		if (gameController.GetComponent<StartNewDay>().DayCounter != 5f)
		{
			footstepsHolder.GetComponent<Footsteps>().walkWater = false;
			footstepsHolder.GetComponent<Footsteps>().walkGrus = false;
			footstepsHolder.GetComponent<Footsteps>().walkConcrete = false;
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
			yield break;
		}
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		StartCoroutine(GameOver());
	}

	public virtual IEnumerator GameOver()
	{
		yield return new WaitForSeconds(1.1f);
		gameController.GetComponent<playerDead>().randomGameOverScene();
	}
}
