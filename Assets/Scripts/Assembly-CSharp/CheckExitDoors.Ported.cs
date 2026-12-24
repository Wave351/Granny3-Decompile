// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public partial class CheckExitDoors
{
	private void Start()
	{
		GameObject ammo_42 = default;
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				Train.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
				return;
			}
			ammo_1.SetActive(true);
			ammo_2.SetActive(true);
			ammo_3.SetActive(true);
			ammo_42 = ammo_4;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 1)
		{
			KnarrGolv.SetActive(true);
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				Train.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
				return;
			}
			ammo_1.SetActive(true);
			ammo_2.SetActive(true);
			ammo_42 = ammo_3;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 2)
		{
			KnarrGolv.SetActive(true);
			extraCrowbarPlank.SetActive(true);
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				Train.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
				return;
			}
			ammo_1.SetActive(true);
			ammo_42 = ammo_2;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 3)
		{
			KnarrGolv.SetActive(true);
			extraCrowbarPlank.SetActive(true);
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				Train.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
				return;
			}
			ammo_42 = ammo_1;
		}
		else
		{
			if (PlayerPrefs.GetInt("DifficultyData") != 4)
			{
				Train.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
				return;
			}
			ammo_42 = KnarrGolv;
		}
		ammo_42.SetActive(true);
		Train.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
	}

	private void Update()
	{
		if (textOn)
		{
			float num = Time.deltaTime + texttimer;
			texttimer = num;
			if (3f < num)
			{
				textOn = false;
				textTimer();
			}
		}
		if (testGateEscapeEscape && !testOK)
		{
			testGateEscapeEscape = false;
			testOK = true;
			StartCoroutine(playerEscapeGate());
		}
		if (testTrainEscapeEscape && !testtrainOK)
		{
			testTrainEscapeEscape = false;
			testtrainOK = true;
			StartCoroutine(playerEscapeTrain());
		}
		if (slendrinaGone)
		{
			if (0f < slendrinaTexture.GetComponent<Renderer>().material.color.a)
			{
				Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
				slendrinaTexture.GetComponent<Renderer>().material.color = new Color(color.r, color.g, color.b, slendrinaTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.3f);
			}
			if (0f < hairTexture.GetComponent<Renderer>().material.color.a)
			{
				Color color2 = hairTexture.GetComponent<Renderer>().material.color;
				hairTexture.GetComponent<Renderer>().material.color = new Color(color2.r, color2.g, color2.b, hairTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.3f);
			}
			if (slendrinaTexture.GetComponent<Renderer>().material.color.a <= 0f)
			{
				slendrinaGone = false;
			}
		}
		if (slendrinaAwake)
		{
			if (slendrinaTexture.GetComponent<Renderer>().material.color.a < 0.4f)
			{
				Color color3 = slendrinaTexture.GetComponent<Renderer>().material.color;
				slendrinaTexture.GetComponent<Renderer>().material.color = new Color(color3.r, color3.g, color3.b, Time.deltaTime * 0.3f + slendrinaTexture.GetComponent<Renderer>().material.color.a);
			}
			if (hairTexture.GetComponent<Renderer>().material.color.a < 0.5f)
			{
				Color color4 = hairTexture.GetComponent<Renderer>().material.color;
				hairTexture.GetComponent<Renderer>().material.color = new Color(color4.r, color4.g, color4.b, Time.deltaTime * 0.3f + hairTexture.GetComponent<Renderer>().material.color.a);
			}
		}
	}

	public virtual void CheckGateEscape()
	{
		StartCoroutine(playerEscapeGate());
	}

	public virtual void CheckTrainEscape()
	{
		StartCoroutine(playerEscapeTrain());
	}

	public virtual void CheckBalloonEscape()
	{
		StartCoroutine(playerEscapeBalloon());
	}

	public virtual void textTimer()
	{
		texttimer = 0f;
		doorIsLockedText.SetActive(false);
		YouCantLeaveYetText.SetActive(false);
	}

	public virtual void ElectricTrainON()
	{
		StartCoroutine(setElectricON());
	}

	public virtual IEnumerator setElectricON()
	{
		trainHasPower = true;
		yield return new WaitForSeconds(0.8f);
		electricSparkle.SetActive(true);
		electricSound.SetActive(true);
		if (trainKeyIsOK)
		{
			trainControlLamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(0f, 1f, 0f, 1f));
		}
	}

	public virtual void TrainKeyOK()
	{
		StartCoroutine(trainKeyON());
	}

	public virtual IEnumerator trainKeyON()
	{
		trainKeyIsOK = true;
		yield return new WaitForSeconds(0.8f);
		if (trainHasPower)
		{
			trainControlLamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(0f, 1f, 0f, 1f));
		}
	}

	public virtual IEnumerator playerEscapeGate()
	{
		slendrinaHair.SetActive(false);
		granny.GetComponent<EnemyAIGranny>().disableHeadFollow();
		granpa.GetComponent<EnemyAIGrandpa>().disableHeadFollow();
		HuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		HuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		HuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		HuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		slendrina.GetComponent<EnemyAISlendrina>().NotInGame = true;
		slendrina.transform.position = slendrinaStartPos.transform.position;
		slendrina.transform.rotation = slendrinaStartPos.transform.rotation;
		slendrinaGone = true;
		granny.SetActive(false);
		granpa.SetActive(false);
		GateEscapeScene.SetActive(true);
		blackScreen.SetActive(true);
		playerWon = true;
		player.SetActive(false);
		joystick.SetActive(false);
		swipe.SetActive(false);
		pickUpButton.SetActive(false);
		openDoorButton.SetActive(false);
		optionButton.SetActive(false);
		crouchButton.SetActive(false);
		gunButton.SetActive(false);
		stoneImages.SetActive(false);
		lockpickPic.SetActive(false);
		handObjects.SetActive(false);
		MusicHolder.SetActive(false);
		MusicHolderNightmare.SetActive(false);
		bloodScreen.SetActive(false);
		dropButton.SetActive(false);
		EscapeMusic.SetActive(true);
		yield return new WaitForSeconds(0.2f);
		granny.transform.position = grannyStandPoint.transform.position;
		granny.transform.rotation = grannyStandPoint.transform.rotation;
		granpa.transform.position = granpaStandPoint.transform.position;
		granpa.transform.rotation = granpaStandPoint.transform.rotation;
		slendrina.transform.position = slendrinaStandPoint.transform.position;
		slendrina.transform.rotation = slendrinaStandPoint.transform.rotation;
		slendrina.SetActive(true);
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(8f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			granpaBone.SetActive(true);
			granpa.SetActive(true);
			granpaAnim.GetComponent<Animation>().Play("search");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(8f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			grannyBone.SetActive(true);
			granpaBone.SetActive(true);
			granny.SetActive(true);
			granpa.SetActive(true);
			grannyAnim.GetComponent<Animation>().Play("Look");
			granpaAnim.GetComponent<Animation>().Play("search");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(8f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else
		{
			grannyBone.SetActive(true);
			granny.SetActive(true);
			grannyAnim.GetComponent<Animation>().Play("Look");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(8f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
	}

	public virtual IEnumerator playerEscapeTrain()
	{
		trainEscapeIsOn = true;
		slendrinaHair.SetActive(false);
		granny.GetComponent<EnemyAIGranny>().disableHeadFollow();
		granpa.GetComponent<EnemyAIGrandpa>().disableHeadFollow();
		HuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		HuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		HuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		HuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		slendrina.GetComponent<EnemyAISlendrina>().NotInGame = true;
		slendrina.transform.position = slendrinaStartPos.transform.position;
		slendrina.transform.rotation = slendrinaStartPos.transform.rotation;
		slendrinaGone = true;
		granny.SetActive(false);
		granpa.SetActive(false);
		TrainEscapeScene.SetActive(true);
		blackScreen.SetActive(true);
		playerWon = true;
		player.SetActive(false);
		joystick.SetActive(false);
		swipe.SetActive(false);
		pickUpButton.SetActive(false);
		openDoorButton.SetActive(false);
		optionButton.SetActive(false);
		crouchButton.SetActive(false);
		gunButton.SetActive(false);
		stoneImages.SetActive(false);
		lockpickPic.SetActive(false);
		handObjects.SetActive(false);
		MusicHolder.SetActive(false);
		MusicHolderNightmare.SetActive(false);
		bloodScreen.SetActive(false);
		dropButton.SetActive(false);
		EscapeMusicSubway.SetActive(true);
		blackScreenFade.CrossFadeAlpha(0f, 0.1f, false);
		playerHead.SetActive(true);
		Accelerator.GetComponent<Animation>().Play("AcceleratorBack");
		Train.GetComponent<Animation>().Play("TrainAway");
		yield return new WaitForSeconds(7.2f);
		Accelerator.GetComponent<Animation>().Play("AcceleratorForward");
		yield return new WaitForSeconds(7.1f);
		playerHead.SetActive(false);
		EndCam.SetActive(true);
		granny.transform.position = SubwaygrannyStandPoint.transform.position;
		granny.transform.rotation = SubwaygrannyStandPoint.transform.rotation;
		granpa.transform.position = SubwaygranpaStandPoint.transform.position;
		granpa.transform.rotation = SubwaygranpaStandPoint.transform.rotation;
		slendrina.transform.position = SubwayslendrinaStandPoint.transform.position;
		slendrina.transform.rotation = SubwayslendrinaStandPoint.transform.rotation;
		slendrina.SetActive(true);
		slendrina.GetComponent<EnemyAISlendrina>().enabled = false;
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			yield return new WaitForSeconds(0.2f);
			yield return new WaitForSeconds(6f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			granpaBone.SetActive(true);
			granpa.SetActive(true);
			granpaAnim.GetComponent<Animation>().Play("search");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			yield return new WaitForSeconds(6f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			grannyBone.SetActive(true);
			granpaBone.SetActive(true);
			granny.SetActive(true);
			granpa.SetActive(true);
			grannyAnim.GetComponent<Animation>().Play("Look");
			granpaAnim.GetComponent<Animation>().Play("search");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			yield return new WaitForSeconds(6f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else
		{
			grannyBone.SetActive(true);
			granny.SetActive(true);
			grannyAnim.GetComponent<Animation>().Play("Look");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			yield return new WaitForSeconds(6f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
	}

	public virtual IEnumerator playerEscapeBalloon()
	{
		granny.GetComponent<EnemyAIGranny>().disableHeadFollow();
		granpa.GetComponent<EnemyAIGrandpa>().disableHeadFollow();
		HuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		HuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		HuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		HuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		slendrina.GetComponent<EnemyAISlendrina>().NotInGame = true;
		slendrina.transform.position = slendrinaStartPos.transform.position;
		slendrina.transform.rotation = slendrinaStartPos.transform.rotation;
		slendrinaGone = true;
		granny.SetActive(false);
		granpa.SetActive(false);
		BalloonEscapeScene.SetActive(true);
		blackScreen.SetActive(true);
		playerWon = true;
		player.SetActive(false);
		joystick.SetActive(false);
		swipe.SetActive(false);
		pickUpButton.SetActive(false);
		openDoorButton.SetActive(false);
		optionButton.SetActive(false);
		crouchButton.SetActive(false);
		gunButton.SetActive(false);
		stoneImages.SetActive(false);
		lockpickPic.SetActive(false);
		handObjects.SetActive(false);
		MusicHolder.SetActive(false);
		MusicHolderNightmare.SetActive(false);
		bloodScreen.SetActive(false);
		dropButton.SetActive(false);
		EscapeMusicBalloon.SetActive(true);
		yield return new WaitForSeconds(0.2f);
		granny.transform.position = grannyStandPointBalloon.transform.position;
		granny.transform.rotation = grannyStandPointBalloon.transform.rotation;
		granpa.transform.position = granpaStandPointBalloon.transform.position;
		granpa.transform.rotation = granpaStandPointBalloon.transform.rotation;
		slendrina.transform.position = slendrinaStandPointBalloon.transform.position;
		slendrina.transform.rotation = slendrinaStandPointBalloon.transform.rotation;
		slendrina.SetActive(true);
		slendrina.GetComponent<EnemyAISlendrina>().enabled = false;
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(18f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			granpaBone.SetActive(true);
			granpa.SetActive(true);
			granpaAnim.GetComponent<Animation>().Play("search");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(18f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			grannyBone.SetActive(true);
			granpaBone.SetActive(true);
			granny.SetActive(true);
			granpa.SetActive(true);
			grannyAnim.GetComponent<Animation>().Play("Look");
			granpaAnim.GetComponent<Animation>().Play("search");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(18f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
		else
		{
			grannyBone.SetActive(true);
			granny.SetActive(true);
			grannyAnim.GetComponent<Animation>().Play("Look");
			if (GameObject.Find("GrannyRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
			}
			if (GameObject.Find("GranpaRagdollShoot(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
			}
			yield return new WaitForSeconds(0.2f);
			blackScreenFade.CrossFadeAlpha(0f, 4f, false);
			yield return new WaitForSeconds(18f);
			slendrinaHair.SetActive(true);
			slendrinaAwake = true;
			yield return new WaitForSeconds(4f);
			CongratulationsText.SetActive(true);
			CongratulationsTextFade.CrossFadeAlpha(1f, 1.2f, false);
			blackScreenFade.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(5f);
			CongratulationsTextFade.CrossFadeAlpha(0f, 2f, false);
			yield return new WaitForSeconds(3f);
			gameController.GetComponent<FetchAds>().toMainMenu();
		}
	}
}
