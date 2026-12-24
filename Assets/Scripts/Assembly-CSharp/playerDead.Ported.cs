// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public partial class playerDead
{
	public virtual void Start()
	{

	}

	private void Update()
	{
		if (testGameOverScene && !testOK)
		{
			testGameOverScene = false;
			testOK = true;
			StartCoroutine(startGameOverScene3());
		}
	}

	public void randomGameOverScene()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			StartCoroutine(gameOverPractice());
		}
		else
		{
			if (PlayerPrefs.GetInt("GameOverSceneData") == 0)
			{
				PlayerPrefs.SetInt("GameOverSceneData", 1);
				StartCoroutine(startGameOverScene1());
				return;
			}
			if (PlayerPrefs.GetInt("GameOverSceneData") == 1)
			{
				PlayerPrefs.SetInt("GameOverSceneData", 2);
				StartCoroutine(startGameOverScene2());
				return;
			}
			if (PlayerPrefs.GetInt("GameOverSceneData") == 2)
			{
				PlayerPrefs.SetInt("GameOverSceneData", 0);
				StartCoroutine(startGameOverScene3());
				return;
			}
		}
	}

	public virtual IEnumerator startGameOverScene1()
	{
		backgroundSoundInside.GetComponent<backgroundSound>().fadeDown = true;
		backgroundSoundOutside.GetComponent<backgroundSound>().fadeUp = true;
		granny.GetComponent<EnemyAIGranny>().disableHeadFollow();
		granpa.GetComponent<EnemyAIGrandpa>().disableHeadFollow();
		granny.SetActive(false);
		granpa.SetActive(false);
		blackScreen.SetActive(true);
		player.SetActive(false);
		GameOverSceneCarScene.SetActive(true);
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
		objectPlaces.SetActive(false);
		MusicHolder.SetActive(false);
		MusicHolderNightmare.SetActive(false);
		GameOverMusic.SetActive(true);
		yield return new WaitForSeconds(0.2f);
		granny.transform.position = grannyStandPoint.transform.position;
		granny.transform.rotation = grannyStandPoint.transform.rotation;
		granpa.transform.position = granpaStandPoint.transform.position;
		granpa.transform.rotation = granpaStandPoint.transform.rotation;
		grannyBone.SetActive(true);
		granpaBone.SetActive(true);
		granny.SetActive(true);
		granpa.SetActive(true);
		grannySkin.GetComponent<Renderer>().enabled = true;
		granpaSkin.GetComponent<Renderer>().enabled = true;
		grannyAnim.GetComponent<Animation>().Play("dropDynamite");
		granpaAnim.GetComponent<Animation>().Play("LookInCar");
		if (GameObject.Find("GrannyRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
		}
		if (GameObject.Find("GranpaRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
		}
		blackScreenFade.CrossFadeAlpha(0f, 1f, false);
		yield return new WaitForSeconds(7.5f);
		dynamite.SetActive(true);
		yield return new WaitForSeconds(5.1f);
		dynamite.transform.parent = null;
		dynamite.GetComponent<Rigidbody>().isKinematic = false;
		yield return new WaitForSeconds(2f);
		granpa.GetComponent<Animation>().Play("WalkFromCar");
		granpaAnim.GetComponent<Animation>().Play("walkExplosion");
		yield return new WaitForSeconds(1.6f);
		playerEyeCam.SetActive(false);
		CamOutsideCar.SetActive(true);
		bloodscreen.SetActive(false);
		Time.timeScale = 0.5f;
		yield return new WaitForSeconds(1f);
		Explosion.SetActive(true);
		granny.SetActive(false);
		dynamite.SetActive(false);
		UnityEngine.Object.Instantiate(grannyRagdoll, grannyStandPoint.position, grannyStandPoint.rotation);
		yield return new WaitForSeconds(4f);
		blackScreenFade.CrossFadeAlpha(1f, 2.5f, false);
		yield return new WaitForSeconds(2f);
		GameOverText.SetActive(true);
		GameOverTextFade.CrossFadeAlpha(1f, 0.5f, false);
		Time.timeScale = 1f;
		yield return new WaitForSeconds(5f);
		GameOverTextFade.CrossFadeAlpha(0f, 3f, false);
		yield return new WaitForSeconds(5f);
		gameController.GetComponent<FetchAds>().enabled = true;
		gameController.GetComponent<FetchAds>().toMainMenu();
	}

	public virtual IEnumerator startGameOverScene2()
	{
		backgroundSoundInside.GetComponent<backgroundSound>().fadeDown = true;
		backgroundSoundOutside.GetComponent<backgroundSound>().fadeUp = true;
		granny.GetComponent<EnemyAIGranny>().disableHeadFollow();
		granpa.GetComponent<EnemyAIGrandpa>().disableHeadFollow();
		monster.GetComponent<MoatMonsterControls>().GameOverScenePlay = true;
		granny.SetActive(false);
		granpa.SetActive(false);
		monster.SetActive(false);
		blackScreen.SetActive(true);
		player.SetActive(false);
		GameOverSceneRoofScene.SetActive(true);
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
		objectPlaces.SetActive(false);
		MusicHolder.SetActive(false);
		MusicHolderNightmare.SetActive(false);
		GameOverMusic.SetActive(true);
		yield return new WaitForSeconds(0.2f);
		granny.transform.position = grannyStandPointRoof.transform.position;
		granny.transform.rotation = grannyStandPointRoof.transform.rotation;
		granpa.transform.position = granpaStandPointRoof.transform.position;
		granpa.transform.rotation = granpaStandPointRoof.transform.rotation;
		monster.transform.position = monsterStandPointRoof.transform.position;
		monster.transform.rotation = monsterStandPointRoof.transform.rotation;
		monsterBody.transform.position = monsterBodyStandPointRoof.transform.position;
		monsterBody.transform.rotation = monsterBodyStandPointRoof.transform.rotation;
		grannyBone.SetActive(true);
		granpaBone.SetActive(true);
		granny.SetActive(true);
		granpa.SetActive(true);
		grannySkin.GetComponent<Renderer>().enabled = true;
		granpaSkin.GetComponent<Renderer>().enabled = true;
		monster.SetActive(true);
		grannyAnim.GetComponent<Animation>().Play("idle");
		granpaAnim.GetComponent<Animation>().Play("idle");
		monsterAnim.GetComponent<Animation>().Play("idle");
		if (GameObject.Find("GrannyRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
		}
		if (GameObject.Find("GranpaRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
		}
		blackScreenFade.CrossFadeAlpha(0f, 1f, false);
		yield return new WaitForSeconds(6.5f);
		monsterSound.SetActive(true);
		yield return new WaitForSeconds(4.6f);
		granpaAnim.GetComponent<Animation>().CrossFade("shootGun");
		yield return new WaitForSeconds(2.38f);
		monsterAnim.GetComponent<Animation>()["attack"].speed = 0.8f;
		monsterAnim.GetComponent<Animation>().CrossFade("attack");
		yield return new WaitForSeconds(0.7f);
		blackScreenFade.CrossFadeAlpha(1f, 0.1f, false);
		yield return new WaitForSeconds(2f);
		GameOverText.SetActive(true);
		GameOverTextFade.CrossFadeAlpha(1f, 0.5f, false);
		yield return new WaitForSeconds(5f);
		GameOverTextFade.CrossFadeAlpha(0f, 3f, false);
		yield return new WaitForSeconds(6f);
		gameController.GetComponent<FetchAds>().enabled = true;
		gameController.GetComponent<FetchAds>().toMainMenu();
	}

	public virtual IEnumerator startGameOverScene3()
	{
		backgroundSoundInside.GetComponent<backgroundSound>().fadeUp = true;
		backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
		granny.GetComponent<EnemyAIGranny>().disableHeadFollow();
		granpa.GetComponent<EnemyAIGrandpa>().disableHeadFollow();
		granny.GetComponent<EnemyAIGranny>().enabled = false;
		granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
		granny.GetComponent<NavMeshAgent>().enabled = false;
		granpa.GetComponent<NavMeshAgent>().enabled = false;
		granny.SetActive(false);
		granpa.SetActive(false);
		monster.SetActive(false);
		blackScreen.SetActive(true);
		player.SetActive(false);
		GameOverSceneSubwayScene.SetActive(true);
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
		objectPlaces.SetActive(false);
		MusicHolder.SetActive(false);
		MusicHolderNightmare.SetActive(false);
		GameOverMusic3.SetActive(true);
		navCarve.SetActive(false);
		yield return new WaitForSeconds(0.2f);
		granny.transform.position = grannyStandPointTrain.transform.position;
		granny.transform.rotation = grannyStandPointTrain.transform.rotation;
		granpa.transform.position = granpaStandPointTrain.transform.position;
		granpa.transform.rotation = granpaStandPointTrain.transform.rotation;
		granny.transform.SetParent(Train.transform);
		granpa.transform.SetParent(Train.transform);
		grannyBone.SetActive(true);
		granpaBone.SetActive(true);
		granny.SetActive(true);
		granpa.SetActive(true);
		grannySkin.GetComponent<Renderer>().enabled = true;
		granpaSkin.GetComponent<Renderer>().enabled = true;
		grannyAnim.GetComponent<Animation>().Play("idle");
		granpaAnim.GetComponent<Animation>().Play("idle");
		if (GameObject.Find("GrannyRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
		}
		if (GameObject.Find("GranpaRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
		}
		blackScreenFade.CrossFadeAlpha(0f, 1f, false);
		yield return new WaitForSeconds(6.5f);
		Train.GetComponent<Animation>().Play("TrainAway");
		yield return new WaitForSeconds(8.4f);
		granpaAnim.GetComponent<Animation>().Play("dancing");
		yield return new WaitForSeconds(3f);
		blackScreenFade.CrossFadeAlpha(1f, 0.1f, false);
		yield return new WaitForSeconds(2f);
		GameOverText.SetActive(true);
		GameOverTextFade.CrossFadeAlpha(1f, 0.5f, false);
		yield return new WaitForSeconds(5f);
		GameOverTextFade.CrossFadeAlpha(0f, 3f, false);
		yield return new WaitForSeconds(6f);
		gameController.GetComponent<FetchAds>().enabled = true;
		gameController.GetComponent<FetchAds>().toMainMenu();
	}

	public virtual IEnumerator gameOverPractice()
	{
		slendrina.SetActive(false);
		blackScreen.SetActive(true);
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
		objectPlaces.SetActive(false);
		yield return new WaitForSeconds(1.7f);
		blackScreenFade.CrossFadeAlpha(1f, 0.1f, false);
		yield return new WaitForSeconds(2f);
		GameOverText.SetActive(true);
		GameOverTextFade.CrossFadeAlpha(1f, 0.5f, false);
		yield return new WaitForSeconds(5f);
		GameOverTextFade.CrossFadeAlpha(0f, 3f, false);
		yield return new WaitForSeconds(5f);
		gameController.GetComponent<FetchAds>().enabled = true;
		gameController.GetComponent<FetchAds>().toMainMenu();
	}
}
