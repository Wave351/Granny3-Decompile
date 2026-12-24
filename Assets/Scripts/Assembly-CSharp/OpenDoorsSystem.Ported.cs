// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class OpenDoorsSystem
{
	private void Start()
	{
		layerMask = ~layerMask;
	}

	private void Update()
	{
		RaycastHit hit = default;
		GameObject openDoorButton2 = default;
		if (!playerTaken)
		{
			if (Input.GetKeyDown(KeyCode.E))
			{
				if (!gameController.GetComponent<StartNewDay>().menuEnabled)
				{
					if (openDoorButton.activeSelf)
					{
						openTheDoor = true;
						playSound = false;
					}
				}
			}
			Vector3 vector3 = doorRay.transform.TransformDirection(Vector3.forward);
			if (player.GetComponent<FPSControllerNEW>().playerCaught)
			{
				if (buttonBort)
				{
					return;
				}
				buttonBort = true;
				openDoorButton.SetActive(false);
				openTheDoor = false;
				pressEText.SetActive(false);
				return;
			}
			if (!Physics.Raycast(doorRay.transform.position, vector3, out hit, 4.5f, layerMask))
			{
				if (buttonBort)
				{
					return;
				}
				buttonBort = true;
				openDoorButton.SetActive(false);
				openTheDoor = false;
				pressEText.SetActive(false);
				return;
			}
			if (hit.collider.gameObject.tag == "innerdoorclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
				return;
			}
			if (hit.collider.gameObject.tag == "innerdooropen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorClose");
				return;
			}
			if (hit.collider.gameObject.tag == "innerdoorlocked")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				if (playSound)
				{
					return;
				}
				playSound = true;
				hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorLocked");
				return;
			}
			if (hit.collider.gameObject.tag == "innerdoorblocked")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				if (playSound)
				{
					return;
				}
				playSound = true;
				hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorLocked");
				if (blockingTextShowed)
				{
					return;
				}
				blockingTextShowed = true;
				closeTexts();
				pickUpHolder.GetComponent<PickUpSystem>().closeTexts();
				somethingBlockinDoorText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				return;
			}
			if (hit.collider.gameObject.tag == "lockpickcollider")
			{
				if (!lockpickHolder.GetComponent<LockpickDoor>().haveFoundLockpick)
				{
					openDoorButton.SetActive(true);
					buttonBort = false;
					if (!openTheDoor)
					{
						return;
					}
					if (playSound)
					{
						return;
					}
					playSound = true;
					hit.collider.gameObject.GetComponent<lockHealth>().doorLocked();
					return;
				}
			}
			if (hit.collider.gameObject.tag == "gardeclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("openGardedoor");
				return;
			}
			if (hit.collider.gameObject.tag == "gardeopen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("closeGardedoor");
				return;
			}
			if (hit.collider.gameObject.tag == "luckalclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("luckaLopen");
				return;
			}
			if (hit.collider.gameObject.tag == "luckalopen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("luckaLclose");
				return;
			}
			if (hit.collider.gameObject.tag == "luckarclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("luckaRopen");
				return;
			}
			if (hit.collider.gameObject.tag == "luckaropen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("luckaRclose");
				return;
			}
			if (hit.collider.gameObject.tag == "drawerInne")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("lodaUt");
				return;
			}
			if (hit.collider.gameObject.tag == "drawerUte")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("lodaIn");
				return;
			}
			if (hit.collider.gameObject.tag == "drawerLitenInne")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("litenLodaUt");
				return;
			}
			if (hit.collider.gameObject.tag == "drawerLitenUte")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("litenLodaIn");
				return;
			}
			if (hit.collider.gameObject.tag == "drawerHallInne")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("lodaHallOut");
				return;
			}
			if (hit.collider.gameObject.tag == "drawerHallUte")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("lodaHallIn");
				return;
			}
			if (hit.collider.gameObject.tag == "lodaoldinne")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("lodaOldOut");
				return;
			}
			if (hit.collider.gameObject.tag == "lodaoldute")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("lodaOldIn");
				return;
			}
			if (hit.collider.gameObject.tag == "gateclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("GrindOpenEscape");
				hit.collider.gameObject.tag = "Untagged";
				gateOpenSound.SetActive(true);
				return;
			}
			if (hit.collider.gameObject.tag == "crownest")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject crow = Crow;
				openTheDoor = false;
				crow.GetComponent<CrowControl>().playerSteal = true;
				StartCoroutine(crowAttack());
				return;
			}
			if (hit.collider.gameObject.tag == "giljotinspak")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				if (playSound)
				{
					return;
				}
				playSound = true;
				Giljotin.GetComponent<Animation>().Play("giljotinOn");
				GetComponent<AudioSource>().PlayOneShot(giljotinLjud);
				openDoorButton.SetActive(false);
				hit.collider.gameObject.tag = "Untagged";
				return;
			}
			if (hit.collider.gameObject.name == "SafedoorUnlocked")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("safeDoorOpen");
				GetComponent<AudioSource>().PlayOneShot(safeOpenLjud);
				hit.collider.gameObject.name = "Untagged";
				return;
			}
			if (hit.collider.gameObject.name == "MathissButton")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				openDoorButton.SetActive(false);
				GameObject gameController2 = gameController;
				if (PlayerPrefs.GetInt("DifficultyData") == 0)
				{
					gameController2.GetComponent<MathissControls>().pressHissButton();
				}
				else
				{
					if (gameController2.GetComponent<generatorController>().generatorOn)
					{
						gameController.GetComponent<MathissControls>().pressHissButton();
						hit.collider.gameObject.GetComponent<Animation>().Play("KlickMathissButton");
						GetComponent<AudioSource>().PlayOneShot(klickButton);
						return;
					}
					NoElectricityText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("KlickMathissButton");
				GetComponent<AudioSource>().PlayOneShot(klickButton);
				return;
			}
			if (hit.collider.gameObject.name == "PedistalLucka")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				openDoorButton.SetActive(false);
				GetComponent<AudioSource>().PlayOneShot(lockedLjud);
				return;
			}
			if (hit.collider.gameObject.name == "PedistalLuckaUnlocked")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				hit.collider.gameObject.GetComponent<Animation>().Play("PedistalLuckaOpen");
				hit.collider.gameObject.name = "PedistalLuckaOpen";
				GetComponent<AudioSource>().PlayOneShot(luckaOpen);
				openDoorButton.SetActive(false);
				return;
			}
			if (hit.collider.gameObject.name == "GeneratorButton")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject gameController3 = gameController;
				openTheDoor = false;
				gameController3.GetComponent<generatorController>().startGenerator();
				hit.collider.gameObject.GetComponent<Animation>().Play("generatorButton");
				GetComponent<AudioSource>().PlayOneShot(klickButton);
				openDoorButton.SetActive(false);
				return;
			}
			if (hit.collider.gameObject.tag == "gatelocked")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				if (playSound)
				{
					return;
				}
				playSound = true;
				hit.collider.gameObject.GetComponent<Animation>().Play("GateLocked");
				GetComponent<AudioSource>().PlayOneShot(gateLocked);
				return;
			}
			if (hit.collider.gameObject.name == "Spola")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				if (playSound)
				{
					return;
				}
				playSound = true;
				GetComponent<AudioSource>().PlayOneShot(spolaLjud);
				GrannyHearSound.SetActive(true);
				return;
			}
			if (hit.collider.gameObject.name == "WeapondoorUnlocked")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("weaponDoorOpen");
				GetComponent<AudioSource>().PlayOneShot(safeOpenLjud);
				hit.collider.gameObject.name = "Untagged";
				return;
			}
			if (hit.collider.gameObject.name == "BakluckaClose")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("openBaklucka");
				GetComponent<AudioSource>().PlayOneShot(bakluckaOpenLjud);
				return;
			}
			if (hit.collider.gameObject.name == "BakluckaOpen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("closeBaklucka");
				GetComponent<AudioSource>().PlayOneShot(bakluckaCloseLjud);
				return;
			}
			if (hit.collider.gameObject.name == "PianoLucka")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				hit.collider.gameObject.GetComponent<Animation>().Play("PianoOpen");
				GetComponent<AudioSource>().PlayOneShot(pianoOpenLjud);
				hit.collider.gameObject.name = "PianoLuckaOpen";
				return;
			}
			if (hit.collider.gameObject.name == "PlayPianoColl")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				GetComponent<AudioSource>().PlayOneShot(playPianoLjud);
				GrannyHearPianoSound.SetActive(true);
				return;
			}
			if (hit.collider.gameObject.tag == "trainpairclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject ticketRobot2 = ticketRobot;
				openTheDoor = false;
				if (!ticketRobot2.GetComponent<TicketRobotScript>().AfterDoorsActivated)
				{
					closeTexts();
					ItNotWorkText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					trainDoorPair1.GetComponent<Animation>().Play("TrainPairOpen");
				}
				GetComponent<AudioSource>().PlayOneShot(klickButton);
				return;
			}
			if (hit.collider.gameObject.tag == "trainpairopen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject ticketRobot3 = ticketRobot;
				openTheDoor = false;
				if (ticketRobot3.GetComponent<TicketRobotScript>().AfterDoorsActivated)
				{
					trainDoorPair1.GetComponent<Animation>().Play("TrainPairClose");
					GetComponent<AudioSource>().PlayOneShot(klickButton);
					return;
				}
				closeTexts();
				ItNotWorkText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				GetComponent<AudioSource>().PlayOneShot(klickButton);
				return;
			}
			if (hit.collider.gameObject.tag == "trainpairclosed2")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject ticketRobot4 = ticketRobot;
				openTheDoor = false;
				if (ticketRobot4.GetComponent<TicketRobotScript>().AfterDoorsActivated)
				{
					trainDoorPair2.GetComponent<Animation>().Play("TrainPairOpen2");
					GetComponent<AudioSource>().PlayOneShot(klickButton);
					return;
				}
				closeTexts();
				ItNotWorkText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				GetComponent<AudioSource>().PlayOneShot(klickButton);
				return;
			}
			if (hit.collider.gameObject.tag == "trainpairopen2")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject ticketRobot5 = ticketRobot;
				openTheDoor = false;
				if (ticketRobot5.GetComponent<TicketRobotScript>().AfterDoorsActivated)
				{
					trainDoorPair2.GetComponent<Animation>().Play("TrainPairClose2");
					GetComponent<AudioSource>().PlayOneShot(klickButton);
					return;
				}
				closeTexts();
				ItNotWorkText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				GetComponent<AudioSource>().PlayOneShot(klickButton);
				return;
			}
			if (hit.collider.gameObject.tag == "traindoorclosed")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				GameObject ticketRobot6 = ticketRobot;
				openTheDoor = false;
				if (ticketRobot6.GetComponent<TicketRobotScript>().AfterDoorsActivated)
				{
					hit.collider.GetComponent<Animation>().Play("TrainDoorOpen");
					return;
				}
				closeTexts();
				ItNotWorkText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				return;
			}
			if (hit.collider.gameObject.tag == "traindooropen")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				hit.collider.GetComponent<Animation>().Play("TrainDoorClose");
				return;
			}
			if (hit.collider.gameObject.name == "Subway_ElectricityBoxDoor")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				hit.collider.GetComponent<Rigidbody>().isKinematic = false;
				hit.collider.gameObject.name = "Subway_Station";
				return;
			}
			if (hit.collider.gameObject.name == "ElectricalLeverOff")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				hit.collider.GetComponent<Animation>().Play("ElectricSwitch");
				hit.collider.gameObject.name = "ElectricalLeverOn";
				float num = electricSwitchCount + 1f;
				electricSwitchCount = num;
				if (num != 3f)
				{
					return;
				}
				gameController.GetComponent<CheckExitDoors>().ElectricTrainON();
				return;
			}
			if (hit.collider.gameObject.name == "Subway_TicketRoomWindow")
			{
				openDoorButton.SetActive(true);
				buttonBort = false;
				if (!openTheDoor)
				{
					return;
				}
				openTheDoor = false;
				closeTexts();
				pickUpHolder.GetComponent<PickUpSystem>().closeTexts();
				MaybeBrakeGlassText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				return;
			}
			if (hit.collider.gameObject.tag == "brokenwindow")
			{
				openDoorButton2 = openDoorButton;
				if (!checkPcrouch.GetComponent<playerCrawl>().PlayerHukarSig && canJumpIn)
				{
					openDoorButton2.SetActive(true);
					pressEText.SetActive(true);
					if (!openTheDoor)
					{
						return;
					}
					if (playSound)
					{
						return;
					}
					GameObject winController2 = winController;
					playSound = true;
					winController2.GetComponent<PlayerWindowController>().jumpIn();
					openDoorButton.SetActive(false);
					canJumpIn = false;
					pressEText.SetActive(false);
					canJumpInCollider.SetActive(false);
					return;
				}
			}
			else
			{
				if (hit.collider.gameObject.name == "AirballonPart1_InPlace")
				{
					openDoorButton.SetActive(true);
					buttonBort = false;
					if (!openTheDoor)
					{
						return;
					}
					openTheDoor = false;
					FPSControllerNEW fPSControllerNEW = player.GetComponent<FPSControllerNEW>();
					CharacterController characterController = player.GetComponent<CharacterController>();
					if (fPSControllerNEW.playerInBalloon)
					{
						characterController.enabled = false;
						player.transform.SetParent(null);
						player.transform.position = PlayerOutBallon_Point.transform.position;
						player.transform.rotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
						fPSControllerNEW.playerInBalloon = false;
						characterController.enabled = true;
						gameController.GetComponent<BalloonFillController>().playerInBalloon = false;
						playerInBalloon = false;
						return;
					}
					characterController.enabled = false;
					player.transform.position = PlayerInBallon_Point.transform.position;
					player.transform.rotation = Quaternion.Euler(Vector3.zero);
					player.transform.SetParent(PlayerTempParentObjekt.transform);
					fPSControllerNEW.playerInBalloon = true;
					characterController.enabled = true;
					player.GetComponent<FPSControllerNEW>().stopWalkSound();
					gameController.GetComponent<BalloonFillController>().playerInBalloon = true;
					playerInBalloon = true;
					return;
				}
				if (hit.collider.gameObject.tag != "floor")
				{
					if (hit.collider.gameObject.tag != "grus")
					{
						if (buttonBort)
						{
							return;
						}
						buttonBort = true;
						openDoorButton.SetActive(false);
						openTheDoor = false;
						pressEText.SetActive(false);
						return;
					}
				}
				openDoorButton2 = openDoorButton;
			}
			openDoorButton2.SetActive(false);
		}
		else
		{
			if (buttonBort)
			{
				return;
			}
			buttonBort = true;
			openDoorButton.SetActive(false);
			openTheDoor = false;
		}
		pressEText.SetActive(false);
	}

	public virtual IEnumerator crowAttack()
	{
		CrowAttackSound.SetActive(true);
		yield return new WaitForSeconds(0.3f);
		CrowAttackBlood.SetActive(true);
	}

	public virtual void closeTexts()
	{
		someKindOfSensorText.SetActive(false);
		MaybeBrakeGlassText.SetActive(false);
		somethingBlockinDoorText.SetActive(false);
	}
}
