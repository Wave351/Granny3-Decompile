// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class StartNewDay
{
	public virtual IEnumerator Start()
	{
		GameObject leaf = default;
		int pref = default;
		GameObject musicHolderNightmare2 = default;
		float num = default;
		UnityEngine.Cursor.visible = false;
		UnityEngine.Screen.lockCursor = true;
		int pref2 = PlayerPrefs.GetInt("NightMareOnOff");
		if (pref2 == 1)
		{
			RenderSettings.skybox = skyMaterial_Nightmare;
			nightmareObjects.SetActive(true);
			leaf = Leaf;
		}
		else
		{
			RenderSettings.skybox = skyMaterial;
			nightmareObjects.SetActive(false);
			leaf = Leaf;
		}
		leaf.SetActive(pref2 != 1);
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			musicHolderNightmare.SetActive(true);
			pref = PlayerPrefs.GetInt("musikOnOff");
			musicHolderNightmare2 = musicHolderNightmare;
		}
		else
		{
			musicHolder.SetActive(true);
			pref = PlayerPrefs.GetInt("musikOnOff");
			musicHolderNightmare2 = musicHolder;
		}
		musicHolderNightmare2.SetActive(pref == 0);
		granny.SetActive(false);
		granpa.SetActive(false);
		Slendrina.SetActive(false);
		crouchButtonParent.SetActive(false);
		optionButton.SetActive(false);
		mittPrick.SetActive(false);
		pickUpButton.SetActive(false);
		openDoorButton.SetActive(false);
		lockpickButton.SetActive(false);
		granny.SetActive(false);
		granny.transform.position = grannyStartPos1.position;
		granpa.SetActive(false);
		granpa.transform.position = granpaStartPos1.position;
		granpa.GetComponent<EnemyAIGrandpa>().enabled = false;
		pianoLucka.transform.rotation = Quaternion.Euler(-90f, 0f, 90f);
		saveSensitivityData saveSensitivityData = savedValue.GetComponent<saveSensitivityData>();
		if (PlayerPrefs.GetInt("SensSlideData") == 0)
		{
			num = 150f;
		}
		else
		{
			num = (float)PlayerPrefs.GetInt("SensSlideData");
		}
		saveSensitivityData.sliderValue = num;
		if (PlayerPrefs.GetInt("introOnOff") == 1)
		{
			abortIntroScene = true;
			SkipIntroButton.SetActive(false);
		}
		GameObject slendrina = Slendrina;
		if (PlayerPrefs.GetInt("slendrinaOnOff") == 0)
		{
			slendrina.GetComponent<EnemyAISlendrina>().NotInGame = false;
		}
		else
		{
			slendrina.GetComponent<EnemyAISlendrina>().NotInGame = true;
		}
		yield return new WaitForSeconds(1f);
		if (!IntroSceneStop)
		{
			backgroundSoundOutside.GetComponent<backgroundSound>().fadeUp = true;
		}
		yield return new WaitForSeconds(1f);
		if (!IntroSceneStop)
		{
			startIntroScene.GetComponent<Animation>().Play("IntroAnimation");
			blackScreenTexture.CrossFadeAlpha(0f, 4f, false);
			blackScreenStartTexture.CrossFadeAlpha(0f, 2f, false);
		}
		yield return new WaitForSeconds(4f);
		if (!IntroSceneStop)
		{
			SkipIntroButton.SetActive(true);
		}
		yield return new WaitForSeconds(64f);
		if (!IntroSceneStop)
		{
			blackScreenTexture.CrossFadeAlpha(1f, 0.8f, false);
			yield return new WaitForSeconds(3f);
			SkipIntroButton.SetActive(false);
			if (!IntroSceneStop)
			{
				if (GameObject.Find("PlayerRagdoll(Clone)"))
				{
					UnityEngine.Object.Destroy(GameObject.Find("PlayerRagdoll(Clone)"));
				}
				PlayerCam.GetComponent<Footsteps>().walkWater = false;
				PlayerCam.GetComponent<Footsteps>().walkGrus = false;
				PlayerCam.GetComponent<Footsteps>().walkConcrete = false;
				Player.SetActive(false);
				Player.transform.position = PlayerSpawnPosition_1.position;
				Player.transform.rotation = PlayerSpawnPosition_1.rotation;
				Player.SetActive(true);
				IntroScene.SetActive(false);
				backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
				backgroundSoundInside.GetComponent<backgroundSound>().fadeUp = true;
				StartCoroutine(newDay());
			}
			yield break;
		}
		SkipIntroButton.SetActive(false);
		if (!IntroSceneStop)
		{
			if (GameObject.Find("PlayerRagdoll(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("PlayerRagdoll(Clone)"));
			}
			PlayerCam.GetComponent<Footsteps>().walkWater = false;
			PlayerCam.GetComponent<Footsteps>().walkGrus = false;
			PlayerCam.GetComponent<Footsteps>().walkConcrete = false;
			Player.SetActive(false);
			Player.transform.position = PlayerSpawnPosition_1.position;
			Player.transform.rotation = PlayerSpawnPosition_1.rotation;
			Player.SetActive(true);
			IntroScene.SetActive(false);
			backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
			backgroundSoundInside.GetComponent<backgroundSound>().fadeUp = true;
			StartCoroutine(newDay());
		}
	}

	public virtual void skipIntro()
	{
		abortIntroScene = true;
		SkipIntroButton.SetActive(false);
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (IntroScene.activeSelf)
			{
				skipIntro();
				UnityEngine.Cursor.visible = false;
				UnityEngine.Screen.lockCursor = true;
			}
			else if (0f < DayCounter)
			{
				if (!Player.GetComponent<FPSControllerNEW>().playerCaught)
				{
					if (!gameController.GetComponent<StartNewDay>().menuEnabled)
					{
						if (!gameController.GetComponent<CheckExitDoors>().playerWon)
						{
							Time.timeScale = 0f;
							optionMenu.SetActive(true);
							UnityEngine.Cursor.visible = true;
							UnityEngine.Screen.lockCursor = false;
							menuEnabled = true;
						}
					}
				}
			}
		}
		if (abortIntroScene)
		{
			abortIntroScene = false;
			if (!IntroSceneStop)
			{
				IntroSceneStop = true;
				StartCoroutine(skippingIntroScene());
			}
		}
	}

	public virtual IEnumerator skippingIntroScene()
	{
		blackScreenTexture.CrossFadeAlpha(1f, 0.8f, false);
		yield return new WaitForSeconds(2f);
		if (GameObject.Find("PlayerRagdoll(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("PlayerRagdoll(Clone)"));
		}
		PlayerCam.GetComponent<Footsteps>().walkWater = false;
		PlayerCam.GetComponent<Footsteps>().walkGrus = false;
		PlayerCam.GetComponent<Footsteps>().walkConcrete = false;
		Player.SetActive(false);
		Player.transform.position = PlayerSpawnPosition_1.position;
		Player.transform.rotation = PlayerSpawnPosition_1.rotation;
		Player.SetActive(true);
		IntroScene.SetActive(false);
		backgroundSoundOutside.GetComponent<backgroundSound>().fadeDown = true;
		backgroundSoundInside.GetComponent<backgroundSound>().fadeUp = true;
		Grind.GetComponent<Animation>().Play("IntroGrindClose");
		GrindLock.GetComponent<Animation>().Play("GrindLocked");
		Brygga.GetComponent<Animation>().Play("BryggaUpp");
		StartCoroutine(newDay());
	}

	public virtual IEnumerator FadeText1(float startLevel, float endLevel, float duration)
	{
		float t = default;
		t = 0f;
		float num = startLevel;
		float num2 = endLevel;
		float num3 = t;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (1f < num3)
		{
			num3 = 1f;
		}
		Color color = day1.color;
		day1.color = new Color(color.r, color.g, color.b, (num2 - num) * num3 + num);
		yield return null;
		while (true)
		{
			float num4 = Time.deltaTime * fadeTextSpeed + t;
			t = num4;
			if (1f <= num4)
			{
				yield break;
			}
			float num5 = startLevel;
			float num6 = endLevel;
			float num7 = t;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			else if (1f < num7)
			{
				num7 = 1f;
			}
			Color color2 = day1.color;
			day1.color = new Color(color2.r, color2.g, color2.b, (num6 - num5) * num7 + num5);
			yield return null;
			continue;
		}
	}

	public virtual IEnumerator FadeText2(float startLevel, float endLevel, float duration)
	{
		float t = default;
		t = 0f;
		float num = startLevel;
		float num2 = endLevel;
		float num3 = t;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (1f < num3)
		{
			num3 = 1f;
		}
		Color color = day2.color;
		day2.color = new Color(color.r, color.g, color.b, (num2 - num) * num3 + num);
		yield return null;
		while (true)
		{
			float num4 = Time.deltaTime * fadeTextSpeed + t;
			t = num4;
			if (1f <= num4)
			{
				yield break;
			}
			float num5 = startLevel;
			float num6 = endLevel;
			float num7 = t;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			else if (1f < num7)
			{
				num7 = 1f;
			}
			Color color2 = day2.color;
			day2.color = new Color(color2.r, color2.g, color2.b, (num6 - num5) * num7 + num5);
			yield return null;
			continue;
		}
	}

	public virtual IEnumerator FadeText3(float startLevel, float endLevel, float duration)
	{
		float t = default;
		t = 0f;
		float num = startLevel;
		float num2 = endLevel;
		float num3 = t;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (1f < num3)
		{
			num3 = 1f;
		}
		Color color = day3.color;
		day3.color = new Color(color.r, color.g, color.b, (num2 - num) * num3 + num);
		yield return null;
		while (true)
		{
			float num4 = Time.deltaTime * fadeTextSpeed + t;
			t = num4;
			if (1f <= num4)
			{
				yield break;
			}
			float num5 = startLevel;
			float num6 = endLevel;
			float num7 = t;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			else if (1f < num7)
			{
				num7 = 1f;
			}
			Color color2 = day3.color;
			day3.color = new Color(color2.r, color2.g, color2.b, (num6 - num5) * num7 + num5);
			yield return null;
			continue;
		}
	}

	public virtual IEnumerator FadeText4(float startLevel, float endLevel, float duration)
	{
		float t = default;
		t = 0f;
		float num = startLevel;
		float num2 = endLevel;
		float num3 = t;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (1f < num3)
		{
			num3 = 1f;
		}
		Color color = day4.color;
		day4.color = new Color(color.r, color.g, color.b, (num2 - num) * num3 + num);
		yield return null;
		while (true)
		{
			float num4 = Time.deltaTime * fadeTextSpeed + t;
			t = num4;
			if (1f <= num4)
			{
				yield break;
			}
			float num5 = startLevel;
			float num6 = endLevel;
			float num7 = t;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			else if (1f < num7)
			{
				num7 = 1f;
			}
			Color color2 = day4.color;
			day4.color = new Color(color2.r, color2.g, color2.b, (num6 - num5) * num7 + num5);
			yield return null;
			continue;
		}
	}

	public virtual IEnumerator FadeText5(float startLevel, float endLevel, float duration)
	{
		float t = default;
		t = 0f;
		float num = startLevel;
		float num2 = endLevel;
		float num3 = t;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (1f < num3)
		{
			num3 = 1f;
		}
		Color color = day5.color;
		day5.color = new Color(color.r, color.g, color.b, (num2 - num) * num3 + num);
		yield return null;
		while (true)
		{
			float num4 = Time.deltaTime * fadeTextSpeed + t;
			t = num4;
			if (1f <= num4)
			{
				yield break;
			}
			float num5 = startLevel;
			float num6 = endLevel;
			float num7 = t;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			else if (1f < num7)
			{
				num7 = 1f;
			}
			Color color2 = day5.color;
			day5.color = new Color(color2.r, color2.g, color2.b, (num6 - num5) * num7 + num5);
			yield return null;
			continue;
		}
	}

	public virtual IEnumerator newDay()
	{
		int n = default;
		float num = default;
		float num2 = default;
		GameObject bloodOnGround2 = default;
		GameObject gameObject2 = default;
		float num3 = default;
		GameObject soundHolder22 = default;
		GameObject musicHolderNightmare2 = default;
		bool flag = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		float num7 = default;
		GameObject soundHolder23 = default;
		GameObject soundHolder24 = default;
		GameObject soundHolder25 = default;
		GameObject soundHolder26 = default;
		float num8 = default;
		GameObject bloodOnGround3 = default;
		float num9 = default;
		GameObject bloodOnGround4 = default;
		float num10 = default;
		GameObject bloodOnGround5 = default;
		float num11 = default;
		GameObject bloodOnGround6 = default;
		float num12 = default;
		GameObject bloodOnGround7 = default;
		float num13 = default;
		GameObject bloodOnGround8 = default;
		float num14 = default;
		GameObject bloodOnGround9 = default;
		float num15 = default;
		GameObject bloodOnGround10 = default;
		float num16 = default;
		GameObject bloodOnGround11 = default;
		float num17 = default;
		GameObject bloodOnGround12 = default;
		float num18 = default;
		GameObject bloodOnGround13 = default;
		float num19 = default;
		GameObject bloodOnGround14 = default;
		float num20 = default;
		GameObject bloodOnGround15 = default;
		UnityEngine.Cursor.visible = false;
		UnityEngine.Screen.lockCursor = true;
		Player.GetComponent<CharacterController>().enabled = true;
		Player.GetComponent<FPSControllerNEW>().playerCaught = true;
		Player.GetComponent<FPSControllerNEW>().resetMouse();
		Player.GetComponent<FPSControllerNEW>().resetPlayerMovement();
		Player.GetComponent<FPSControllerNEW>().playerLandHard = false;
		mainCam.transform.localEulerAngles = Vector3.zero;
		Player.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		fadeMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		DayCounter += 1f;
		yield return new WaitForSeconds(1f);
		if (!objectsPlaceIsChosen)
		{
			objectsPlaceIsChosen = true;
			if (PlayerPrefs.GetInt("randomNR") == 0)
			{
				objectsPlace1.SetActive(true);
				op1_1.SetActive(true);
				op1_2.SetActive(true);
				op1_3.SetActive(true);
				safeKey_Slendrina.SetActive(true);
				Coin_Coconut.SetActive(true);
				n = 1;
			}
			else
			{
				if (PlayerPrefs.GetInt("randomNR") == 1)
				{
					objectsPlace2.SetActive(true);
					op2_1.SetActive(true);
					op2_2.SetActive(true);
					op2_3.SetActive(true);
					padlockKey_Slendrina.SetActive(true);
					Coin_Coconut.SetActive(true);
					n = 2;
				}
				else
				{
					if (PlayerPrefs.GetInt("randomNR") == 2)
					{
						objectsPlace3.SetActive(true);
						op3_1.SetActive(true);
						op3_2.SetActive(true);
						op3_3.SetActive(true);
						op3_4.SetActive(true);
						op3_5.SetActive(true);
						padlockKey_Slendrina.SetActive(true);
						safeKey_Coconut.SetActive(true);
						n = 3;
					}
					else
					{
						if (PlayerPrefs.GetInt("randomNR") == 3)
						{
							objectsPlace4.SetActive(true);
							op4_1.SetActive(true);
							op4_2.SetActive(true);
							op4_3.SetActive(true);
							padlockKey_Slendrina.SetActive(true);
							Coin_Coconut.SetActive(true);
							n = 4;
						}
						else
						{
							if (PlayerPrefs.GetInt("randomNR") == 4)
							{
								objectsPlace5.SetActive(true);
								op5_1.SetActive(true);
								op5_2.SetActive(true);
								safeKey_Slendrina.SetActive(true);
								padlockKey_Coconut.SetActive(true);
								n = 5;
							}
							else
							{
								if (PlayerPrefs.GetInt("randomNR") != 5)
								{
									num = (float)UnityEngine.Random.Range(1, 7);
									RandomObjectsStart = num;
									if (num == 1f)
									{
										objectsPlace1.SetActive(true);
										op1_1.SetActive(true);
										op1_2.SetActive(true);
										op1_3.SetActive(true);
										safeKey_Slendrina.SetActive(true);
										Coin_Coconut.SetActive(true);
									}
									else
									{
										if (num == 2f)
										{
											objectsPlace2.SetActive(true);
											op2_1.SetActive(true);
											op2_2.SetActive(true);
											op2_3.SetActive(true);
											padlockKey_Slendrina.SetActive(true);
											Coin_Coconut.SetActive(true);
											PlayerPrefs.SetInt("randomNR", 0);
											if (PlayerPrefs.GetInt("DifficultyData") == 4)
											{
												granny.GetComponent<Collider>().enabled = false;
												grannySkin.GetComponent<Renderer>().enabled = false;
												grannyBone.SetActive(false);
												granpa.GetComponent<Collider>().enabled = false;
												granpaSkin.GetComponent<Renderer>().enabled = false;
												granpaBone.SetActive(false);
											}
											if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
											{
												granpa.GetComponent<Collider>().enabled = false;
												granpaSkin.GetComponent<Renderer>().enabled = false;
												granpaBone.SetActive(false);
											}
											else
											{
												if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
												{
													granny.GetComponent<Collider>().enabled = false;
													grannySkin.GetComponent<Renderer>().enabled = false;
													grannyBone.SetActive(false);
													num2 = DayCounter;
													if (num2 == 2f)
													{
														PlayerCam.GetComponent<Footsteps>().hurt = true;
													}
													else
													{
														if (num2 == 3f)
														{
															bloodOnGround2 = bloodOnGround;
														}
														else
														{
															if (num2 != 4f)
															{
																yield return new WaitForSeconds(2f);
																goto state2;
															}
															goto state2_e22;
														}
														goto state2_e23;
													}
													goto state2_e24;
												}
												goto state2_e25;
											}
											goto state2_e26;
										}
										goto state2_e27;
									}
									goto state2_e28;
								}
								goto state2_e29;
							}
							goto state2_e30;
						}
						goto state2_e31;
					}
					goto state2_e32;
				}
				goto state2_e33;
			}
			goto state2_e34;
		}
		goto state2_e35;
	state2:;
		gameObject2 = GameObject.Find("Main Camera");
		playerStop = gameObject2;
		playerStopscript = (MonoBehaviour)gameObject2.GetComponent("CameraFollowExample");
		crouchButtonParent.SetActive(false);
		optionButton.SetActive(false);
		mittPrick.SetActive(false);
		pickUpButton.SetActive(false);
		openDoorButton.SetActive(false);
		lockpickButton.SetActive(false);
		AllStoneSpawnAreas.SetActive(true);
		soundHolder.SetActive(true);
		num3 = DayCounter;
		if (num3 == 1f)
		{
			yield return StartCoroutine(FadeText1(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			soundHolder22 = soundHolder2;
			fadeTextSpeed = 1f;
			soundHolder22.GetComponent<backgroundSound>().fadeUp = true;
			yield return StartCoroutine(FadeText1(1f, 0f, 2f));
			day1Text.SetActive(false);
			yield return new WaitForSeconds(1f);
			goto state18;
		}
		goto state18_e21;
	state18:;
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				musicHolderNightmare2 = musicHolderNightmare;
			}
			else
			{
				musicHolderNightmare2 = musicHolder;
			}
			flag = true;
		}
		else
		{
			musicHolder.SetActive(false);
			musicHolderNightmare2 = musicHolderNightmare;
			flag = false;
		}
		musicHolderNightmare2.SetActive(flag);
		PlayerCam.GetComponent<Animation>().CrossFade("PlayerRiseNy");
		yield return new WaitForSeconds(1f);
		blackScreenTexture.CrossFadeAlpha(0f, 4f, false);
		yield return new WaitForSeconds(2.8f);
		PlayerCam.GetComponent<Animation>().CrossFade("playerIdleNY");
		UnityEngine.Cursor.visible = false;
		UnityEngine.Screen.lockCursor = true;
		crouchButtonParent.SetActive(true);
		crouchButton.SetActive(true);
		optionButton.SetActive(true);
		pickUpButton.SetActive(true);
		openDoorButton.SetActive(true);
		mittPrick.SetActive(true);
		soundHolder.SetActive(false);
		lockpickButton.SetActive(true);
		allBedButtons.SetActive(true);
		beartrapButton.SetActive(true);
		Player.GetComponent<FPSControllerNEW>().playerCaught = false;
		Player.GetComponent<FPSControllerNEW>().enabled = true;
		Player.GetComponent<FPSControllerNEW>().resetPlayerMovement();
		Player.GetComponent<FPSControllerNEW>().resetMouse();
		Player.GetComponent<FPSControllerNEW>().forwardSpeed = 6f;
		Player.GetComponent<FPSControllerNEW>().backwardSpeed = 4f;
		Player.GetComponent<FPSControllerNEW>().sidestepSpeed = 6f;
		Player.GetComponent<FPSControllerNEW>().enableMouse();
		mainCam.transform.localEulerAngles = Vector3.zero;
		Player.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
		num4 = (float)UnityEngine.Random.Range(1, 4);
		RandomStartgranny = num4;
		if (num4 == 1f)
		{
			granny.transform.position = grannyStartPos1.position;
		}
		else
		{
			if (num4 == 2f)
			{
				granny.transform.position = grannyStartPos2.position;
				num5 = (float)UnityEngine.Random.Range(1, 5);
				RandomStartgranpa = num5;
				if (num5 == 1f)
				{
					granpa.transform.position = granpaStartPos1.position;
				}
				else
				{
					if (num5 == 2f)
					{
						granpa.transform.position = granpaStartPos2.position;
						granny.SetActive(true);
						granpa.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().enabled = true;
						granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
						granny.GetComponent<EnemyAIGranny>().timer = 20f;
						granny.GetComponent<EnemyAIGranny>().playerHiding = false;
						granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
						granny.GetComponent<EnemyAIGranny>().newNav();
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
						granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
						granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
						granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
						granpa.GetComponent<EnemyAIGrandpa>().newNav();
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
						gameController.GetComponent<grannyRestartReal>().playerDead = false;
						gameController.GetComponent<granpaRestartReal>().playerDead = false;
						ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
						Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
						if (!gameController.GetComponent<FireplaceTimer>().crowDead)
						{
							Crow.SetActive(true);
						}
						yield break;
					}
					if (num5 == 3f)
					{
						granpa.transform.position = granpaStartPos3.position;
						granny.SetActive(true);
						granpa.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().enabled = true;
						granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
						granny.GetComponent<EnemyAIGranny>().timer = 20f;
						granny.GetComponent<EnemyAIGranny>().playerHiding = false;
						granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
						granny.GetComponent<EnemyAIGranny>().newNav();
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
						granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
						granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
						granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
						granpa.GetComponent<EnemyAIGrandpa>().newNav();
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
						gameController.GetComponent<grannyRestartReal>().playerDead = false;
						gameController.GetComponent<granpaRestartReal>().playerDead = false;
						ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
						Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
						if (!gameController.GetComponent<FireplaceTimer>().crowDead)
						{
							Crow.SetActive(true);
						}
						yield break;
					}
					if (num5 == 4f)
					{
						granpa.transform.position = granpaStartPos4.position;
						granny.SetActive(true);
						granpa.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().enabled = true;
						granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
						granny.GetComponent<EnemyAIGranny>().timer = 20f;
						granny.GetComponent<EnemyAIGranny>().playerHiding = false;
						granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
						granny.GetComponent<EnemyAIGranny>().newNav();
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
						granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
						granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
						granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
						granpa.GetComponent<EnemyAIGrandpa>().newNav();
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
						gameController.GetComponent<grannyRestartReal>().playerDead = false;
						gameController.GetComponent<granpaRestartReal>().playerDead = false;
						ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
						Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
						if (!gameController.GetComponent<FireplaceTimer>().crowDead)
						{
							Crow.SetActive(true);
						}
						yield break;
					}
				}
				granny.SetActive(true);
				granpa.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().enabled = true;
				granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
				granny.GetComponent<EnemyAIGranny>().timer = 20f;
				granny.GetComponent<EnemyAIGranny>().playerHiding = false;
				granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
				granny.GetComponent<EnemyAIGranny>().newNav();
				granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
				granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
				granpa.GetComponent<EnemyAIGrandpa>().newNav();
				granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
				Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
				if (!gameController.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				yield break;
			}
			if (num4 == 3f)
			{
				granny.transform.position = grannyStartPos3.position;
				num6 = (float)UnityEngine.Random.Range(1, 5);
				RandomStartgranpa = num6;
				if (num6 == 1f)
				{
					granpa.transform.position = granpaStartPos1.position;
				}
				else
				{
					if (num6 == 2f)
					{
						granpa.transform.position = granpaStartPos2.position;
						granny.SetActive(true);
						granpa.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().enabled = true;
						granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
						granny.GetComponent<EnemyAIGranny>().timer = 20f;
						granny.GetComponent<EnemyAIGranny>().playerHiding = false;
						granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
						granny.GetComponent<EnemyAIGranny>().newNav();
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
						granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
						granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
						granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
						granpa.GetComponent<EnemyAIGrandpa>().newNav();
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
						gameController.GetComponent<grannyRestartReal>().playerDead = false;
						gameController.GetComponent<granpaRestartReal>().playerDead = false;
						ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
						Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
						if (!gameController.GetComponent<FireplaceTimer>().crowDead)
						{
							Crow.SetActive(true);
						}
						yield break;
					}
					if (num6 == 3f)
					{
						granpa.transform.position = granpaStartPos3.position;
						granny.SetActive(true);
						granpa.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().enabled = true;
						granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
						granny.GetComponent<EnemyAIGranny>().timer = 20f;
						granny.GetComponent<EnemyAIGranny>().playerHiding = false;
						granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
						granny.GetComponent<EnemyAIGranny>().newNav();
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
						granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
						granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
						granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
						granpa.GetComponent<EnemyAIGrandpa>().newNav();
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
						gameController.GetComponent<grannyRestartReal>().playerDead = false;
						gameController.GetComponent<granpaRestartReal>().playerDead = false;
						ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
						Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
						if (!gameController.GetComponent<FireplaceTimer>().crowDead)
						{
							Crow.SetActive(true);
						}
						yield break;
					}
					if (num6 == 4f)
					{
						granpa.transform.position = granpaStartPos4.position;
						granny.SetActive(true);
						granpa.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().enabled = true;
						granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
						granny.GetComponent<EnemyAIGranny>().timer = 20f;
						granny.GetComponent<EnemyAIGranny>().playerHiding = false;
						granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
						granny.GetComponent<EnemyAIGranny>().newNav();
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
						granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
						granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
						granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
						granpa.GetComponent<EnemyAIGrandpa>().newNav();
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
						granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
						gameController.GetComponent<grannyRestartReal>().playerDead = false;
						gameController.GetComponent<granpaRestartReal>().playerDead = false;
						ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
						Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
						if (!gameController.GetComponent<FireplaceTimer>().crowDead)
						{
							Crow.SetActive(true);
						}
						yield break;
					}
				}
				granny.SetActive(true);
				granpa.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().enabled = true;
				granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
				granny.GetComponent<EnemyAIGranny>().timer = 20f;
				granny.GetComponent<EnemyAIGranny>().playerHiding = false;
				granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
				granny.GetComponent<EnemyAIGranny>().newNav();
				granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
				granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
				granpa.GetComponent<EnemyAIGrandpa>().newNav();
				granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
				Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
				if (!gameController.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				yield break;
			}
		}
		num7 = (float)UnityEngine.Random.Range(1, 5);
		RandomStartgranpa = num7;
		if (num7 == 1f)
		{
			granpa.transform.position = granpaStartPos1.position;
		}
		else
		{
			if (num7 == 2f)
			{
				granpa.transform.position = granpaStartPos2.position;
				granny.SetActive(true);
				granpa.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().enabled = true;
				granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
				granny.GetComponent<EnemyAIGranny>().timer = 20f;
				granny.GetComponent<EnemyAIGranny>().playerHiding = false;
				granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
				granny.GetComponent<EnemyAIGranny>().newNav();
				granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
				granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
				granpa.GetComponent<EnemyAIGrandpa>().newNav();
				granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
				Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
				if (!gameController.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				yield break;
			}
			if (num7 == 3f)
			{
				granpa.transform.position = granpaStartPos3.position;
				granny.SetActive(true);
				granpa.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().enabled = true;
				granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
				granny.GetComponent<EnemyAIGranny>().timer = 20f;
				granny.GetComponent<EnemyAIGranny>().playerHiding = false;
				granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
				granny.GetComponent<EnemyAIGranny>().newNav();
				granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
				granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
				granpa.GetComponent<EnemyAIGrandpa>().newNav();
				granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
				Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
				if (!gameController.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				yield break;
			}
			if (num7 == 4f)
			{
				granpa.transform.position = granpaStartPos4.position;
				granny.SetActive(true);
				granpa.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().enabled = true;
				granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
				granny.GetComponent<EnemyAIGranny>().timer = 20f;
				granny.GetComponent<EnemyAIGranny>().playerHiding = false;
				granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
				granny.GetComponent<EnemyAIGranny>().newNav();
				granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
				granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
				granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
				granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
				granpa.GetComponent<EnemyAIGrandpa>().newNav();
				granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
				granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
				gameController.GetComponent<grannyRestartReal>().playerDead = false;
				gameController.GetComponent<granpaRestartReal>().playerDead = false;
				ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
				Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
				if (!gameController.GetComponent<FireplaceTimer>().crowDead)
				{
					Crow.SetActive(true);
				}
				yield break;
			}
		}
		granny.SetActive(true);
		granpa.SetActive(true);
		granny.GetComponent<EnemyAIGranny>().enabled = true;
		granny.GetComponent<EnemyAIGranny>().playerNearGranny = false;
		granny.GetComponent<EnemyAIGranny>().timer = 20f;
		granny.GetComponent<EnemyAIGranny>().playerHiding = false;
		granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
		granny.GetComponent<EnemyAIGranny>().newNav();
		granny.GetComponent<EnemyAIGranny>().playerGetCaught = false;
		granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
		granpa.GetComponent<EnemyAIGrandpa>().playerNearGranny = false;
		granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
		granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
		granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
		granpa.GetComponent<EnemyAIGrandpa>().newNav();
		granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = false;
		granpa.GetComponent<EnemyAIGrandpa>().stopWalk = false;
		gameController.GetComponent<grannyRestartReal>().playerDead = false;
		gameController.GetComponent<granpaRestartReal>().playerDead = false;
		ticketRobot.GetComponent<TicketRobotScript>().enabled = true;
		Slendrina.SetActive(PlayerPrefs.GetInt("slendrinaOnOff") == 0);
		if (!gameController.GetComponent<FireplaceTimer>().crowDead)
		{
			Crow.SetActive(true);
		}
		yield break;
	state18_e21:;
		if (num3 == 2f)
		{
			yield return StartCoroutine(FadeText2(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			soundHolder23 = soundHolder2;
			fadeTextSpeed = 1f;
			soundHolder23.GetComponent<backgroundSound>().fadeUp = true;
			yield return StartCoroutine(FadeText2(1f, 0f, 2f));
			day2Text.SetActive(false);
			yield return new WaitForSeconds(1f);
			goto state18;
		}
		if (num3 == 3f)
		{
			yield return StartCoroutine(FadeText3(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			soundHolder24 = soundHolder2;
			fadeTextSpeed = 1f;
			soundHolder24.GetComponent<backgroundSound>().fadeUp = true;
			yield return StartCoroutine(FadeText3(1f, 0f, 2f));
			day3Text.SetActive(false);
			yield return new WaitForSeconds(1f);
			goto state18;
		}
		if (num3 == 4f)
		{
			yield return StartCoroutine(FadeText4(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			soundHolder25 = soundHolder2;
			fadeTextSpeed = 1f;
			soundHolder25.GetComponent<backgroundSound>().fadeUp = true;
			yield return StartCoroutine(FadeText4(1f, 0f, 2f));
			day4Text.SetActive(false);
			yield return new WaitForSeconds(1f);
			goto state18;
		}
		if (num3 == 5f)
		{
			yield return StartCoroutine(FadeText5(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			soundHolder26 = soundHolder2;
			fadeTextSpeed = 1f;
			soundHolder26.GetComponent<backgroundSound>().fadeUp = true;
			yield return StartCoroutine(FadeText5(1f, 0f, 2f));
			day5Text.SetActive(false);
			yield return new WaitForSeconds(1f);
			goto state18;
		}
		yield return new WaitForSeconds(1f);
		goto state18;
	state2_e22:;
		PlayerCam.GetComponent<Footsteps>().hurt = false;
		PlayerCam.GetComponent<Footsteps>().morehurt = true;
		bloodOnGround2 = bloodDay4;
	state2_e23:;
		bloodOnGround2.SetActive(true);
	state2_e24:;
		yield return new WaitForSeconds(2f);
		goto state2;
	state2_e25:;
	state2_e26:;
		num8 = DayCounter;
		if (num8 == 2f)
		{
			PlayerCam.GetComponent<Footsteps>().hurt = true;
		}
		else
		{
			if (num8 == 3f)
			{
				bloodOnGround3 = bloodOnGround;
			}
			else
			{
				if (num8 != 4f)
				{
					yield return new WaitForSeconds(2f);
					goto state2;
				}
				PlayerCam.GetComponent<Footsteps>().hurt = false;
				PlayerCam.GetComponent<Footsteps>().morehurt = true;
				bloodOnGround3 = bloodDay4;
			}
			bloodOnGround3.SetActive(true);
		}
		yield return new WaitForSeconds(2f);
		goto state2;
	state2_e27:;
		if (num == 3f)
		{
			objectsPlace3.SetActive(true);
			op3_1.SetActive(true);
			op3_2.SetActive(true);
			op3_3.SetActive(true);
			op3_4.SetActive(true);
			op3_5.SetActive(true);
			padlockKey_Slendrina.SetActive(true);
			safeKey_Coconut.SetActive(true);
			PlayerPrefs.SetInt("randomNR", 0);
			if (PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				num9 = DayCounter;
				if (num9 == 2f)
				{
					PlayerCam.GetComponent<Footsteps>().hurt = true;
				}
				else
				{
					if (num9 == 3f)
					{
						bloodOnGround4 = bloodOnGround;
					}
					else
					{
						if (num9 != 4f)
						{
							yield return new WaitForSeconds(2f);
							goto state2;
						}
						PlayerCam.GetComponent<Footsteps>().hurt = false;
						PlayerCam.GetComponent<Footsteps>().morehurt = true;
						bloodOnGround4 = bloodDay4;
					}
					bloodOnGround4.SetActive(true);
				}
				yield return new WaitForSeconds(2f);
				goto state2;
			}
			num10 = DayCounter;
			if (num10 == 2f)
			{
				PlayerCam.GetComponent<Footsteps>().hurt = true;
			}
			else
			{
				if (num10 == 3f)
				{
					bloodOnGround5 = bloodOnGround;
				}
				else
				{
					if (num10 != 4f)
					{
						yield return new WaitForSeconds(2f);
						goto state2;
					}
					PlayerCam.GetComponent<Footsteps>().hurt = false;
					PlayerCam.GetComponent<Footsteps>().morehurt = true;
					bloodOnGround5 = bloodDay4;
				}
				bloodOnGround5.SetActive(true);
			}
			yield return new WaitForSeconds(2f);
			goto state2;
		}
		if (num == 4f)
		{
			objectsPlace4.SetActive(true);
			op4_1.SetActive(true);
			op4_2.SetActive(true);
			op4_3.SetActive(true);
			padlockKey_Slendrina.SetActive(true);
			Coin_Coconut.SetActive(true);
			PlayerPrefs.SetInt("randomNR", 0);
			if (PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				num11 = DayCounter;
				if (num11 == 2f)
				{
					PlayerCam.GetComponent<Footsteps>().hurt = true;
				}
				else
				{
					if (num11 == 3f)
					{
						bloodOnGround6 = bloodOnGround;
					}
					else
					{
						if (num11 != 4f)
						{
							yield return new WaitForSeconds(2f);
							goto state2;
						}
						PlayerCam.GetComponent<Footsteps>().hurt = false;
						PlayerCam.GetComponent<Footsteps>().morehurt = true;
						bloodOnGround6 = bloodDay4;
					}
					bloodOnGround6.SetActive(true);
				}
				yield return new WaitForSeconds(2f);
				goto state2;
			}
			num12 = DayCounter;
			if (num12 == 2f)
			{
				PlayerCam.GetComponent<Footsteps>().hurt = true;
			}
			else
			{
				if (num12 == 3f)
				{
					bloodOnGround7 = bloodOnGround;
				}
				else
				{
					if (num12 != 4f)
					{
						yield return new WaitForSeconds(2f);
						goto state2;
					}
					PlayerCam.GetComponent<Footsteps>().hurt = false;
					PlayerCam.GetComponent<Footsteps>().morehurt = true;
					bloodOnGround7 = bloodDay4;
				}
				bloodOnGround7.SetActive(true);
			}
			yield return new WaitForSeconds(2f);
			goto state2;
		}
		if (num == 5f)
		{
			objectsPlace5.SetActive(true);
			op5_1.SetActive(true);
			op5_2.SetActive(true);
			safeKey_Slendrina.SetActive(true);
			padlockKey_Coconut.SetActive(true);
			PlayerPrefs.SetInt("randomNR", 0);
			if (PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				num13 = DayCounter;
				if (num13 == 2f)
				{
					PlayerCam.GetComponent<Footsteps>().hurt = true;
				}
				else
				{
					if (num13 == 3f)
					{
						bloodOnGround8 = bloodOnGround;
					}
					else
					{
						if (num13 != 4f)
						{
							yield return new WaitForSeconds(2f);
							goto state2;
						}
						PlayerCam.GetComponent<Footsteps>().hurt = false;
						PlayerCam.GetComponent<Footsteps>().morehurt = true;
						bloodOnGround8 = bloodDay4;
					}
					bloodOnGround8.SetActive(true);
				}
				yield return new WaitForSeconds(2f);
				goto state2;
			}
			num14 = DayCounter;
			if (num14 == 2f)
			{
				PlayerCam.GetComponent<Footsteps>().hurt = true;
			}
			else
			{
				if (num14 == 3f)
				{
					bloodOnGround9 = bloodOnGround;
				}
				else
				{
					if (num14 != 4f)
					{
						yield return new WaitForSeconds(2f);
						goto state2;
					}
					PlayerCam.GetComponent<Footsteps>().hurt = false;
					PlayerCam.GetComponent<Footsteps>().morehurt = true;
					bloodOnGround9 = bloodDay4;
				}
				bloodOnGround9.SetActive(true);
			}
			yield return new WaitForSeconds(2f);
			goto state2;
		}
		if (num == 6f)
		{
			objectsPlace6.SetActive(true);
			op6_1.SetActive(true);
			op6_2.SetActive(true);
			padlockKey_Slendrina.SetActive(true);
			safeKey_Coconut.SetActive(true);
			PlayerPrefs.SetInt("randomNR", 0);
			if (PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				granpa.GetComponent<Collider>().enabled = false;
				granpaSkin.GetComponent<Renderer>().enabled = false;
				granpaBone.SetActive(false);
			}
			else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
			{
				granny.GetComponent<Collider>().enabled = false;
				grannySkin.GetComponent<Renderer>().enabled = false;
				grannyBone.SetActive(false);
				num15 = DayCounter;
				if (num15 == 2f)
				{
					PlayerCam.GetComponent<Footsteps>().hurt = true;
				}
				else
				{
					if (num15 == 3f)
					{
						bloodOnGround10 = bloodOnGround;
					}
					else
					{
						if (num15 != 4f)
						{
							yield return new WaitForSeconds(2f);
							goto state2;
						}
						PlayerCam.GetComponent<Footsteps>().hurt = false;
						PlayerCam.GetComponent<Footsteps>().morehurt = true;
						bloodOnGround10 = bloodDay4;
					}
					bloodOnGround10.SetActive(true);
				}
				yield return new WaitForSeconds(2f);
				goto state2;
			}
			num16 = DayCounter;
			if (num16 == 2f)
			{
				PlayerCam.GetComponent<Footsteps>().hurt = true;
			}
			else
			{
				if (num16 == 3f)
				{
					bloodOnGround11 = bloodOnGround;
				}
				else
				{
					if (num16 != 4f)
					{
						yield return new WaitForSeconds(2f);
						goto state2;
					}
					PlayerCam.GetComponent<Footsteps>().hurt = false;
					PlayerCam.GetComponent<Footsteps>().morehurt = true;
					bloodOnGround11 = bloodDay4;
				}
				bloodOnGround11.SetActive(true);
			}
			yield return new WaitForSeconds(2f);
			goto state2;
		}
	state2_e28:;
		PlayerPrefs.SetInt("randomNR", 0);
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			granny.GetComponent<Collider>().enabled = false;
			grannySkin.GetComponent<Renderer>().enabled = false;
			grannyBone.SetActive(false);
			granpa.GetComponent<Collider>().enabled = false;
			granpaSkin.GetComponent<Renderer>().enabled = false;
			granpaBone.SetActive(false);
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			granpa.GetComponent<Collider>().enabled = false;
			granpaSkin.GetComponent<Renderer>().enabled = false;
			granpaBone.SetActive(false);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			granny.GetComponent<Collider>().enabled = false;
			grannySkin.GetComponent<Renderer>().enabled = false;
			grannyBone.SetActive(false);
			num17 = DayCounter;
			if (num17 == 2f)
			{
				PlayerCam.GetComponent<Footsteps>().hurt = true;
			}
			else
			{
				if (num17 == 3f)
				{
					bloodOnGround12 = bloodOnGround;
				}
				else
				{
					if (num17 != 4f)
					{
						yield return new WaitForSeconds(2f);
						goto state2;
					}
					PlayerCam.GetComponent<Footsteps>().hurt = false;
					PlayerCam.GetComponent<Footsteps>().morehurt = true;
					bloodOnGround12 = bloodDay4;
				}
				bloodOnGround12.SetActive(true);
			}
			yield return new WaitForSeconds(2f);
			goto state2;
		}
		num18 = DayCounter;
		if (num18 == 2f)
		{
			PlayerCam.GetComponent<Footsteps>().hurt = true;
		}
		else
		{
			if (num18 == 3f)
			{
				bloodOnGround13 = bloodOnGround;
			}
			else
			{
				if (num18 != 4f)
				{
					yield return new WaitForSeconds(2f);
					goto state2;
				}
				PlayerCam.GetComponent<Footsteps>().hurt = false;
				PlayerCam.GetComponent<Footsteps>().morehurt = true;
				bloodOnGround13 = bloodDay4;
			}
			bloodOnGround13.SetActive(true);
		}
		yield return new WaitForSeconds(2f);
		goto state2;
	state2_e29:;
		objectsPlace6.SetActive(true);
		op6_1.SetActive(true);
		op6_2.SetActive(true);
		padlockKey_Slendrina.SetActive(true);
		safeKey_Coconut.SetActive(true);
		n = 0;
	state2_e30:;
	state2_e31:;
	state2_e32:;
	state2_e33:;
	state2_e34:;
		PlayerPrefs.SetInt("randomNR", n);
	state2_e35:;
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			granny.GetComponent<Collider>().enabled = false;
			grannySkin.GetComponent<Renderer>().enabled = false;
			grannyBone.SetActive(false);
			granpa.GetComponent<Collider>().enabled = false;
			granpaSkin.GetComponent<Renderer>().enabled = false;
			granpaBone.SetActive(false);
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			granpa.GetComponent<Collider>().enabled = false;
			granpaSkin.GetComponent<Renderer>().enabled = false;
			granpaBone.SetActive(false);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			granny.GetComponent<Collider>().enabled = false;
			grannySkin.GetComponent<Renderer>().enabled = false;
			grannyBone.SetActive(false);
			num19 = DayCounter;
			if (num19 == 2f)
			{
				PlayerCam.GetComponent<Footsteps>().hurt = true;
			}
			else
			{
				if (num19 == 3f)
				{
					bloodOnGround14 = bloodOnGround;
				}
				else
				{
					if (num19 != 4f)
					{
						yield return new WaitForSeconds(2f);
						goto state2;
					}
					PlayerCam.GetComponent<Footsteps>().hurt = false;
					PlayerCam.GetComponent<Footsteps>().morehurt = true;
					bloodOnGround14 = bloodDay4;
				}
				bloodOnGround14.SetActive(true);
			}
			yield return new WaitForSeconds(2f);
			goto state2;
		}
		num20 = DayCounter;
		if (num20 == 2f)
		{
			PlayerCam.GetComponent<Footsteps>().hurt = true;
		}
		else
		{
			if (num20 == 3f)
			{
				bloodOnGround15 = bloodOnGround;
			}
			else
			{
				if (num20 != 4f)
				{
					yield return new WaitForSeconds(2f);
					goto state2;
				}
				PlayerCam.GetComponent<Footsteps>().hurt = false;
				PlayerCam.GetComponent<Footsteps>().morehurt = true;
				bloodOnGround15 = bloodDay4;
			}
			bloodOnGround15.SetActive(true);
		}
		yield return new WaitForSeconds(2f);
		goto state2;
	}
}
