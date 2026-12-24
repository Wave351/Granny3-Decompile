// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class PickUpSystem
{
	private void Start()
	{
		layerMask = ~layerMask;
	}

	private void Update()
	{
		Vector3 vector3 = default;
		RaycastHit hit = default;
		GameObject gatefuseText2 = default;
		AudioSource audioSource = default;
		AudioClip pickUpTeddy2 = default;
		CheckSlingshot checkSlingshot = default;
		GameObject stoneText2 = default;
		checkShotgun checkShotgun = default;
		bool flag = default;
		MonoBehaviour monoBehaviour = default;
		int n = default;
		GameObject someKindOfPedestal2 = default;
		GameObject someKindOfPedestal3 = default;
		GameObject gameObject2 = default;
		GameObject gameObject3 = default;
		GameObject gameController2 = default;
		GameObject gameObject4 = default;
		GameObject gameObject5 = default;
		GameObject gameObject6 = default;
		GameObject trainNoPowerText = default;
		GameObject balloonPart2_Glow2 = default;
		GameObject propaneTank_Glow2 = default;
		GameObject gasvalve_Glow2 = default;
		GameObject balloonPart3_Glow2 = default;
		if (Input.GetKeyDown(KeyCode.E))
		{
			if (!gameController.GetComponent<StartNewDay>().menuEnabled && readyPickUp)
			{
				pickUp = true;
			}
		}
		else if (Input.GetKeyUp(KeyCode.E))
		{
			readyPickUp = false;
			pickUp = false;
		}
		else if (Input.GetKeyDown(KeyCode.Space))
		{
			if (!gameController.GetComponent<StartNewDay>().menuEnabled)
			{
				if (!player.GetComponent<FPSControllerNEW>().canNotCrouch)
				{
					if (dropObjectButton.activeSelf)
					{
						gameController.GetComponent<InventorySystem>().DropObject();
					}
				}
			}
		}
		if (playerTaken)
		{
			return;
		}
		vector3 = SeeRay.transform.TransformDirection(Vector3.forward);
		if (player.GetComponent<FPSControllerNEW>().playerCaught)
		{
			return;
		}
		if (!Physics.Raycast(SeeRay.transform.position, vector3, out hit, 4.5f, layerMask))
		{
			if (textBort)
			{
				return;
			}
			textBort = true;
			readyPickUp = false;
			mittenRing.SetActive(false);
			balloonPart2_Glow.SetActive(false);
			propaneTank_Glow.SetActive(false);
			gasvalve_Glow.SetActive(false);
			balloonPart3_Glow.SetActive(false);
			gatefuseText.SetActive(false);
			shotgunText.SetActive(false);
			teddyText.SetActive(false);
			matchesText.SetActive(false);
			firewoodText.SetActive(false);
			bridgecrankText.SetActive(false);
			lockpickText.SetActive(false);
			plankaText.SetActive(false);
			safekeyText.SetActive(false);
			slingshotText.SetActive(false);
			stoneText.SetActive(false);
			ammoText.SetActive(false);
			vasText.SetActive(false);
			shedkeyText.SetActive(false);
			padlockkeyText.SetActive(false);
			gencableText.SetActive(false);
			coconutText.SetActive(false);
			weaponkeyText.SetActive(false);
			coinText.SetActive(false);
			electricswitchText.SetActive(false);
			trainkeyText.SetActive(false);
			acceleratorText.SetActive(false);
			dooractivatorText.SetActive(false);
			trainTicketText.SetActive(false);
			crowbarText.SetActive(false);
			gasvalveText.SetActive(false);
			propaneText.SetActive(false);
			HotAirBalloonPartsText.SetActive(false);
			return;
		}
		if (hit.collider.gameObject.tag == "gatefuse")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			gatefuseText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handgatefuse = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				gatefuse.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = gatefuseText;
				goto LAB_10314329;
			}
			goto LAB_10314329_e3;
		}
		else if (hit.collider.gameObject.tag == "shotgun")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			shotgunText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handshotgun = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				shotgun.SetActive(true);
				shotgunButton.SetActive(true);
				gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = false;
				dropObjectButton.SetActive(true);
				gatefuseText2 = shotgunText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.tag == "shotgungranpa")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			shotgunText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handshotgun = true;
				hit.collider.gameObject.SetActive(false);
				shotgun.SetActive(true);
				shotgunButton.SetActive(true);
				gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = false;
				dropObjectButton.SetActive(true);
				gatefuseText2 = shotgunText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.name == "ShotgunBed")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			shotgunText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handshotgun = true;
				hit.collider.gameObject.SetActive(false);
				shotgun.SetActive(true);
				shotgunButton.SetActive(true);
				gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = false;
				dropObjectButton.SetActive(true);
				gatefuseText2 = shotgunText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.tag == "teddy")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			teddyText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handteddy = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				teddy.SetActive(true);
				granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = true;
				dropObjectButton.SetActive(true);
				teddyText.SetActive(false);
				mittenRing.SetActive(false);
				audioSource = GetComponent<AudioSource>();
				pickUpTeddy2 = pickUpTeddy;
				goto LAB_10314372;
			}
		}
		else if (hit.collider.gameObject.tag == "matches")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			matchesText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handmatches = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				matches.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = matchesText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.tag == "firewood")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			firewoodText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handfirewood = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				firewood.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = firewoodText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.tag == "bridgecrank")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			bridgecrankText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handbridgecrank = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				bridgecrank.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = bridgecrankText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.name == "Lockpick")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			lockpickText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				LockpickHolder.GetComponent<LockpickDoor>().haveFoundLockpick = true;
				readyPickUp = false;
				lockpickText.SetActive(false);
				lockpickImage.SetActive(true);
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				goto LAB_10314341;
			}
		}
		else if (hit.collider.gameObject.tag == "planka")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			plankaText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handplanka = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				planka.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = plankaText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.tag == "safekey")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			safekeyText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handsafekey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				safekey.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = safekeyText;
				goto LAB_10314329;
			}
		}
		else if (hit.collider.gameObject.tag == "slingshot")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			slingshotText.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				gameController.GetComponent<InventorySystem>().CheckInventory();
				gameController.GetComponent<InventorySystem>().handslingshot = true;
				gameController.GetComponent<CheckSlingshot>().reloadPickup();
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				slingshotButton.SetActive(true);
				slingshot.SetActive(true);
				dropObjectButton.SetActive(true);
				gatefuseText2 = slingshotText;
				goto LAB_10314329;
			}
		}
		else
		{
			if (hit.collider.gameObject.tag == "stone")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				stoneText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					if (gameController.GetComponent<CheckSlingshot>().HowMuchStones < 3f)
					{
						checkSlingshot = gameController.GetComponent<CheckSlingshot>();
						checkSlingshot.HowMuchStones += 1f;
						UnityEngine.Object.Destroy(hit.collider.gameObject);
						GetComponent<AudioSource>().PlayOneShot(plockaUppObject);
						stoneText2 = stoneText;
					}
					else
					{
						closeTexts();
						CantCarryMoreText.SetActive(true);
						gameController.GetComponent<disableText>().newText();
						stoneText2 = stoneText;
					}
					goto LAB_10312d5e;
				}
				goto LAB_10312d5e_e1;
			}
			else if (hit.collider.gameObject.tag == "ammo")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				ammoText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					if (!gameController.GetComponent<InventorySystem>().handshotgun)
					{
						closeTexts();
						needShotgunText.SetActive(true);
						gameController.GetComponent<disableText>().newText();
					}
					else if (gameController.GetComponent<checkShotgun>().HowMuchAmmo < 2f)
					{
						checkShotgun = gameController.GetComponent<checkShotgun>();
						checkShotgun.HowMuchAmmo += 1f;
						UnityEngine.Object.Destroy(hit.collider.gameObject);
						GetComponent<AudioSource>().PlayOneShot(ammoSound);
					}
					else
					{
						closeTexts();
						shotgunLoadedText.SetActive(true);
						gameController.GetComponent<disableText>().newText();
					}
					stoneText2 = ammoText;
					goto LAB_10312d5e;
				}
			}
			else if (hit.collider.gameObject.tag == "vas")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				vasText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handvas = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					vas.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = vasText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "vas2")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				vasText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handvas2 = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					vas2.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = vasText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.name == "Vas1_InPlace")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handvas = true;
					gameController.GetComponent<PedistalsController>().vas1InPlace = false;
					hit.collider.gameObject.SetActive(false);
					vas.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = vasText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.name == "Vas2_InPlace")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handvas2 = true;
					gameController.GetComponent<PedistalsController>().vas2InPlace = false;
					hit.collider.gameObject.SetActive(false);
					vas2.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = vasText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "shedkey")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				shedkeyText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handshedkey = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					shedkey.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = shedkeyText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "padlockkey")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				padlockkeyText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handpadlockkey = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					padlockkey.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = padlockkeyText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "generatorcable")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				gencableText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handgencable = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					gencable.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = gencableText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "coconut")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				coconutText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handcoconut = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					coconut.SetActive(true);
					dropObjectButton.SetActive(true);
					coconutText.SetActive(false);
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(plockaUppObject, 0f);
					if (!somethingTextOK)
					{
						somethingTextOK = true;
						gameController.GetComponent<disableText>().startCoconutText();
					}
				}
			}
			else if (hit.collider.gameObject.tag == "weaponkey")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				weaponkeyText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handweaponkey = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					weaponkey.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = weaponkeyText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "coin")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				coinText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handcoin = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					coin.SetActive(true);
					dropObjectButton.SetActive(true);
					coinText.SetActive(false);
					mittenRing.SetActive(false);
					audioSource = GetComponent<AudioSource>();
					pickUpTeddy2 = pickUpCoin;
					goto LAB_10314372;
				}
			}
			else if (hit.collider.gameObject.tag == "electricswitch")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				electricswitchText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handelectricswitch = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					electricSwitch.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = electricswitchText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "trainkey")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				trainkeyText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handtrainkey = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					trainKey.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = trainkeyText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "accelerator")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				acceleratorText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handaccelerator = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					accelerator.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = acceleratorText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "dooractivator")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				dooractivatorText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handdooractivator = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					doorActivator.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = dooractivatorText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.name == "Subway_TrainTicket")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				trainTicketText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					ticketRobot.GetComponent<TicketRobotScript>().noTicket = false;
					gatefuseText2 = ticketPick;
					flag = true;
					goto LAB_10314338;
				}
			}
			else if (hit.collider.gameObject.name == "CrowbarInPlace")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				crowbarText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handcrowbar = true;
					ticketRoomDoor.tag = "innerdoorclosed";
					navCarve.SetActive(false);
					granny.GetComponent<EnemyAIGranny>().playerHiding = false;
					granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
					granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
					granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					crowbar.SetActive(true);
					dropObjectButton.SetActive(true);
					crowbarText.SetActive(false);
					mittenRing.SetActive(false);
					audioSource = GetComponent<AudioSource>();
					pickUpTeddy2 = plockaUppCrowbar;
					goto LAB_10314372;
				}
			}
			else if (hit.collider.gameObject.tag == "crowbar")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				crowbarText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handcrowbar = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					crowbar.SetActive(true);
					dropObjectButton.SetActive(true);
					crowbarText.SetActive(false);
					mittenRing.SetActive(false);
					audioSource = GetComponent<AudioSource>();
					pickUpTeddy2 = plockaUppCrowbar;
					goto LAB_10314372;
				}
			}
			else if (hit.collider.gameObject.tag == "gasvalve")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				gasvalveText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handgasvalve = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					gasvalve.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = gasvalveText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "propane")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				propaneText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handpropane = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					propane.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = propaneText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "balloonbox1")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				HotAirBalloonPartsText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handballoonbox1 = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					balloonbox1.SetActive(true);
					balloonbox1MarkPlace.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = HotAirBalloonPartsText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "balloonbox2")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				HotAirBalloonPartsText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handballoonbox2 = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					balloonbox2.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = HotAirBalloonPartsText;
					goto LAB_10314329;
				}
			}
			else if (hit.collider.gameObject.tag == "balloonbox3")
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				HotAirBalloonPartsText.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					gameController.GetComponent<InventorySystem>().CheckInventory();
					gameController.GetComponent<InventorySystem>().handballoonbox3 = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					balloonbox3.SetActive(true);
					dropObjectButton.SetActive(true);
					gatefuseText2 = HotAirBalloonPartsText;
					goto LAB_10314329;
				}
			}
			else
			{
				readyPickUp = false;
				mittenRing.SetActive(false);
				closeObjTexts();
			}
			goto LAB_10312d5e_e2;
		LAB_10312d5e:;
			stoneText2.SetActive(false);
			mittenRing.SetActive(false);
		LAB_10312d5e_e1:;
		LAB_10312d5e_e2:;
		}
		goto LAB_10314329_e4;
	LAB_10314329:;
		flag = false;
	LAB_10314338:;
		gatefuseText2.SetActive(flag);
	LAB_10314341:;
		mittenRing.SetActive(false);
		audioSource = GetComponent<AudioSource>();
		pickUpTeddy2 = plockaUppObject;
	LAB_10314372:;
		audioSource.PlayOneShot(pickUpTeddy2);
	LAB_10314329_e3:;
	LAB_10314329_e4:;
		if (hit.collider.gameObject.name == "BridgeCrankColl")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handbridgecrank)
				{
					closeTexts();
					NeedBridgeCrankText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					dropObjectButton.SetActive(false);
					bridgecrankInPlace.SetActive(true);
					bridgecrank.SetActive(false);
					gameController.GetComponent<InventorySystem>().handbridgecrank = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					UnityEngine.Object.Destroy(hit.collider.gameObject);
				}
			}
		}
		else if (hit.collider.gameObject.name == "Stolpe")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "BridgeCrankInPlace" && !bridgeIsDown)
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				bridgeIsDown = true;
				readyPickUp = false;
				mittenRing.SetActive(false);
				bridgecrankInPlace.GetComponent<Animation>().CrossFade("BridgeCrankAnim");
				bridge.GetComponent<Animation>().CrossFade("BryggaNer");
				bridgeSound.SetActive(true);
				bridgeCrankSound.SetActive(true);
			}
		}
		if (hit.collider.gameObject.name == "FusePlaceColl")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handgatefuse)
				{
					closeTexts();
					NeedFuseText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					dropObjectButton.SetActive(false);
					gatefuseInPlace.SetActive(true);
					gatefuse.SetActive(false);
					fuseInPlace = true;
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handgatefuse = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					UnityEngine.Object.Destroy(hit.collider.gameObject);
				}
			}
		}
		if (hit.collider.gameObject.name == "CamMonitorButton")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				hit.collider.gameObject.GetComponent<Animation>().Play("PressCamButton");
				GetComponent<AudioSource>().PlayOneShot(buttonLjud);
				if (!fuseInPlace)
				{
					closeTexts();
					ItNotWorkText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else if (!gameController.GetComponent<generatorController>().generatorOn)
				{
					closeTexts();
					NoElectricityText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					escapeStop.SetActive(false);
					escapeTrigger.SetActive(true);
					Lamp.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
					MonitorScreen.GetComponent<Renderer>().material.mainTexture = gateOpenTexture;
					gate.GetComponent<Animation>().Play("GrindOpenLittle");
					gateUnlockedSound.SetActive(true);
					gate.tag = "gateclosed";
					gateLock.GetComponent<Animation>().Play("GrindUnLocked");
				}
			}
		}
		else if (hit.collider.gameObject.name == "CamMonitor")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "FirewoodPlaceColl")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handfirewood)
				{
					closeTexts();
					NeedFirewoodText.SetActive(true);
					firewoodInPlaceGlow.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					dropObjectButton.SetActive(false);
					firewoodInPlace.SetActive(true);
					firewood.SetActive(false);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					firewoodInPlaceGlow.SetActive(false);
					gameController.GetComponent<InventorySystem>().handfirewood = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					UnityEngine.Object.Destroy(hit.collider.gameObject);
				}
			}
		}
		else if (hit.collider.gameObject.name == "PL2_Fireplace.002")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "FirewoodInPlace")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handmatches)
				{
					closeTexts();
					NeedMatchesText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					FireplaceHolder.GetComponent<FireplaceTimer>().fireIsStarted = true;
					Fire.SetActive(true);
					Crow.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(LightFireSound);
				}
			}
		}
		else if (hit.collider.gameObject.name == "PL2_Fireplace.002")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "Safedoor")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handsafekey)
				{
					if (safekeyInPlace.activeSelf)
					{
						goto LAB_10315859;
					}
					closeTexts();
					NeedSafekeyText.SetActive(true);
					GetComponent<AudioSource>().PlayOneShot(safeLockedLjud);
					monoBehaviour = gameController.GetComponent<disableText>();
					n = 4;
				}
				else
				{
					dropObjectButton.SetActive(false);
					safekeyInPlace.SetActive(true);
					safekey.SetActive(false);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handsafekey = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					monoBehaviour = gameController.GetComponent<InventorySystem>();
					n = 6;
				}
				if (n == 6)
				{
					((InventorySystem)monoBehaviour).safeUnlocked();
				}
				else if (n == 4)
				{
					((disableText)monoBehaviour).newText();
				}
			}
		}
		else if (hit.collider.gameObject.name == "Safe")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
	LAB_10315859:;
		if (hit.collider.gameObject.name == "ShedLock")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handshedkey)
				{
					closeTexts();
					NeedShedKeyText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					hit.collider.gameObject.GetComponent<Rigidbody>().isKinematic = false;
					hit.collider.gameObject.name = "ShedLockOpen";
					shedDoor.tag = "innerdoorclosed";
				}
			}
		}
		if (hit.collider.gameObject.tag == "innerdoorlocked")
		{
			goto LAB_10315b4c;
		}
		else if (hit.collider.gameObject.tag == "floor")
		{
			goto LAB_10315b4c;
		}
		goto LAB_10315b4c_e5;
	LAB_10315b4c:;
		readyPickUp = false;
		mittenRing.SetActive(false);
	LAB_10315b4c_e5:;
		if (hit.collider.gameObject.name == "PedistalLock")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handpadlockkey)
				{
					closeTexts();
					NeedPadlockKeyText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					hit.collider.gameObject.GetComponent<Rigidbody>().isKinematic = false;
					hit.collider.gameObject.name = "PedistalLockOpen";
					pedistalLucka.name = "PedistalLuckaUnlocked";
				}
			}
		}
		else
		{
			if (hit.collider.gameObject.name != "PedistalObjectHolder")
			{
				if (hit.collider.gameObject.name != "PedistalLucka")
				{
					if (hit.collider.gameObject.tag != "grus")
					{
						goto LAB_10315ec7;
					}
				}
			}
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
	LAB_10315ec7:;
		if (hit.collider.gameObject.name == "PedColl1")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handvas)
				{
					if (!gameController.GetComponent<PedistalsController>().vas1InPlace)
					{
						closeTexts();
						someKindOfPedestal2 = someKindOfPedestal;
						goto LAB_1031622c;
					}
					goto LAB_1031622c_e6;
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handvas = false;
					gameController.GetComponent<PedistalsController>().vas1InPlace = true;
					vas.SetActive(false);
					vas1InPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					if (!gameController.GetComponent<PedistalsController>().vas1Water)
					{
						closeTexts();
						someKindOfPedestal2 = needsToBeHeavier;
						goto LAB_1031622c;
					}
				}
				goto LAB_1031622c_e7;
			LAB_1031622c:;
				someKindOfPedestal2.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			LAB_1031622c_e6:;
			LAB_1031622c_e7:;
			}
		}
		else if (hit.collider.gameObject.name == "Pedistal1")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "PedColl2")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handvas2)
				{
					if (!gameController.GetComponent<PedistalsController>().vas2InPlace)
					{
						closeTexts();
						someKindOfPedestal3 = someKindOfPedestal;
						goto LAB_10316612;
					}
					goto LAB_10316612_e8;
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handvas2 = false;
					gameController.GetComponent<PedistalsController>().vas2InPlace = true;
					vas2.SetActive(false);
					vas2InPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					if (!gameController.GetComponent<PedistalsController>().vas2Water)
					{
						closeTexts();
						someKindOfPedestal3 = needsToBeHeavier;
						goto LAB_10316612;
					}
				}
				goto LAB_10316612_e9;
			LAB_10316612:;
				someKindOfPedestal3.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			LAB_10316612_e8:;
			LAB_10316612_e9:;
			}
		}
		else if (hit.collider.gameObject.name == "Pedistal1")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "GeneratorCable_InPlaceCollider")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handgencable)
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handgencable = false;
					gameController.GetComponent<generatorController>().cableOK = true;
					gencable.SetActive(false);
					gencableInPlace.SetActive(true);
					gencableInPlaceGlow.SetActive(false);
					dropObjectButton.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameObject2 = hit.collider.gameObject;
					goto LAB_103169f0;
				}
				closeTexts();
				cantStartGenYet.SetActive(false);
				somethingMissingHere.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "Generator")
			{
				readyPickUp = false;
				gameObject2 = mittenRing;
				goto LAB_103169f0;
			}
			goto LAB_103169f0_e10;
		}
		goto LAB_103169f0_e11;
	LAB_103169f0:;
		gameObject2.SetActive(false);
	LAB_103169f0_e10:;
	LAB_103169f0_e11:;
		if (hit.collider.gameObject.tag == "giljocutarea")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handcoconut)
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handcoconut = false;
					giljotinTrigger.GetComponent<giljotinTrigger>().coconutInPlace = true;
					coconut.SetActive(false);
					coconutInPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameObject3 = hit.collider.gameObject;
					goto LAB_10316d36;
				}
				closeTexts();
				YouCanCutThingsText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "Giljotin")
			{
				readyPickUp = false;
				gameObject3 = mittenRing;
				goto LAB_10316d36;
			}
			goto LAB_10316d36_e12;
		}
		goto LAB_10316d36_e13;
	LAB_10316d36:;
		gameObject3.SetActive(false);
	LAB_10316d36_e12:;
	LAB_10316d36_e13:;
		if (hit.collider.gameObject.tag == "water")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handvas)
				{
					if (!gameController.GetComponent<InventorySystem>().handvas2)
					{
						closeTexts();
						barrelFullWaterText.SetActive(true);
						gameController2 = gameController;
						goto override_prt_1031719f_744e7a81;
					}
					else
					{
						readyPickUp = false;
						mittenRing.SetActive(false);
						if (!gameController.GetComponent<PedistalsController>().vas2Water)
						{
							gameController.GetComponent<PedistalsController>().vas2Water = true;
							GetComponent<AudioSource>().PlayOneShot(waterFill);
							closeTexts();
							VaseFullWaterText.SetActive(true);
							gameController2 = gameController;
							goto override_prt_1031719f_744e7a81;
						}
					}
					goto override_prt_1031719f_744e7a81_e28;
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					if (!gameController.GetComponent<PedistalsController>().vas1Water)
					{
						gameController.GetComponent<PedistalsController>().vas1Water = true;
						GetComponent<AudioSource>().PlayOneShot(waterFill);
						closeTexts();
						VaseFullWaterText.SetActive(true);
						gameController2 = gameController;
						goto override_prt_1031719f_744e7a81;
					}
				}
				goto override_prt_1031719f_744e7a81_e29;
			override_prt_1031719f_744e7a81:;
				gameController2.GetComponent<disableText>().newText();
			override_prt_1031719f_744e7a81_e28:;
			override_prt_1031719f_744e7a81_e29:;
			}
		}
		else if (hit.collider.gameObject.name == "Tunna")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "VallgravWater" && !haveCheckedWater)
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handvas)
				{
					if (!gameController.GetComponent<InventorySystem>().handvas2)
					{
						closeTexts();
						DisgustingWaterText.SetActive(true);
						gameController.GetComponent<disableText>().newText();
						goto LAB_10317455;
					}
				}
				readyPickUp = false;
				mittenRing.SetActive(false);
				gameController.GetComponent<disableText>().waterFromVallgrav();
				haveCheckedWater = true;
			}
		}
	LAB_10317455:;
		if (hit.collider.gameObject.name == "Vagga")
		{
			if (!slendrina.GetComponent<EnemyAISlendrina>().teddyInVagga && !haveCheckedVagga)
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
				textBort = false;
				if (pickUp)
				{
					pickUp = false;
					readyPickUp = false;
					mittenRing.SetActive(false);
					haveCheckedVagga = true;
					hit.collider.gameObject.GetComponent<Animation>().Play("Vaggan");
					vaggaSound.SetActive(true);
					closeTexts();
					OldCribText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
			}
		}
		if (hit.collider.gameObject.name == "WeaponDoor")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handweaponkey)
				{
					closeTexts();
					NeedWeaponKeyText.SetActive(true);
					GetComponent<AudioSource>().PlayOneShot(safeLockedLjud);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					dropObjectButton.SetActive(false);
					weaponKeyInPlace.SetActive(true);
					weaponkey.SetActive(false);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handweaponkey = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					Slingshot.tag = "slingshot";
					weaponDoor.name = "WeapondoorUnlocked";
				}
			}
		}
		else if (hit.collider.gameObject.name == "WeaponLocker")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "ActivateDoors")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			textBort = false;
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handdooractivator)
				{
					closeTexts();
					someKindOfSensorText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(DoorActivate);
					trainDoors1.GetComponent<Animation>().Play("TrainPairOpen");
					trainDoors2.GetComponent<Animation>().Play("TrainPairOpen2");
					trainDoors1.GetComponent<OpenCloseTrainDoors>().granny_granpaCanOpen = true;
					trainDoors2.GetComponent<OpenCloseTrainDoors2>().granny_granpaCanOpen = true;
					ticketRobot.GetComponent<TicketRobotScript>().AfterDoorsActivated = true;
					tempCarveInTrain.SetActive(false);
					hit.collider.gameObject.name = "ActivateDoorsOK";
				}
			}
		}
		else if (hit.collider.gameObject.name == "Subway_Train")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "CoinInput")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handcoin)
				{
					closeTexts();
					NeedAcoinText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					ticketPaid = true;
					dropObjectButton.SetActive(false);
					coin.SetActive(false);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handcoin = false;
					GetComponent<AudioSource>().PlayOneShot(CoinInMachine);
					hit.collider.gameObject.name = "CoinInputOK";
				}
			}
		}
		else if (hit.collider.gameObject.name == "Subway_TicketAutomat")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "Subway_TicketAutomatButton")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!ticketPaid)
				{
					closeTexts();
					ItNotWorkText.SetActive(true);
					GetComponent<AudioSource>().PlayOneShot(buttonLjud);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					Ticket.SetActive(true);
					GetComponent<AudioSource>().PlayOneShot(buttonLjud);
					GetComponent<AudioSource>().PlayOneShot(ticketSound);
					hit.collider.gameObject.name = "Subway_TicketAutomatButtonOK";
				}
			}
		}
		else if (hit.collider.gameObject.name == "Subway_TicketAutomat")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "ElectricSwitchPlace")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handelectricswitch)
				{
					electricSwitch.SetActive(false);
					electricSwitchInPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handelectricswitch = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameObject4 = hit.collider.gameObject;
					goto LAB_1031860a;
				}
				closeTexts();
				somethingMissingHere.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "Subway_ElectricityBox")
			{
				readyPickUp = false;
				gameObject4 = mittenRing;
				goto LAB_1031860a;
			}
			goto LAB_1031860a_e14;
		}
		goto LAB_1031860a_e15;
	LAB_1031860a:;
		gameObject4.SetActive(false);
	LAB_1031860a_e14:;
	LAB_1031860a_e15:;
		if (hit.collider.gameObject.name == "TrainKeyPlace")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handtrainkey)
				{
					trainKey.SetActive(false);
					trainKeyInPlace.SetActive(true);
					gameController.GetComponent<CheckExitDoors>().TrainKeyOK();
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handtrainkey = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameObject5 = hit.collider.gameObject;
					goto LAB_1031894a;
				}
				closeTexts();
				needTrainKeyText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "Subway_Train")
			{
				readyPickUp = false;
				gameObject5 = mittenRing;
				goto LAB_1031894a;
			}
			goto LAB_1031894a_e16;
		}
		goto LAB_1031894a_e17;
	LAB_1031894a:;
		gameObject5.SetActive(false);
	LAB_1031894a_e16:;
	LAB_1031894a_e17:;
		if (hit.collider.gameObject.name == "AcceleratorPlace")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handaccelerator)
				{
					accelerator.SetActive(false);
					acceleratorInPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					gameController.GetComponent<InventorySystem>().handaccelerator = false;
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameObject6 = hit.collider.gameObject;
					goto LAB_10318c39;
				}
				closeTexts();
				needAcceleratorText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "Subway_Train")
			{
				readyPickUp = false;
				gameObject6 = mittenRing;
				goto LAB_10318c39;
			}
			goto LAB_10318c39_e18;
		}
		goto LAB_10318c39_e19;
	LAB_10318c39:;
		gameObject6.SetActive(false);
	LAB_10318c39_e18:;
	LAB_10318c39_e19:;
		if (hit.collider.gameObject.name == "Accelerator_InPlace")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<CheckExitDoors>().trainHasPower)
				{
					closeTexts();
					trainNoPowerText = TrainNoPowerText;
				}
				else if (!gameController.GetComponent<CheckExitDoors>().trainKeyIsOK)
				{
					closeTexts();
					trainNoPowerText = needTrainKeyText;
				}
				else
				{
					if (!trainDoors1.GetComponent<OpenCloseTrainDoors>().DoorOpen)
					{
						if (!trainDoors2.GetComponent<OpenCloseTrainDoors2>().DoorOpen)
						{
							gameController.GetComponent<CheckExitDoors>().CheckTrainEscape();
							dropObjectButton.SetActive(false);
							readyPickUp = false;
							mittenRing.SetActive(false);
							GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
							hit.collider.gameObject.name = "Accelerator_Forward";
							goto LAB_10319089;
						}
					}
					closeTexts();
					trainNoPowerText = NeedCloseDoorsText;
				}
				trainNoPowerText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else if (hit.collider.gameObject.name == "Subway_Train")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
	LAB_10319089:;
		if (hit.collider.gameObject.name == "BlockSkiva")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handcrowbar)
				{
					closeTexts();
					NeedCrowbarText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(BreakWoodSound);
					hit.collider.gameObject.GetComponent<Rigidbody>().isKinematic = false;
					hit.collider.gameObject.name = "BlockSkivaOK";
				}
			}
		}
		else if (hit.collider.gameObject.tag == "floor")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "BreakBoxLock")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handcrowbar)
				{
					closeTexts();
					NeedCrowbarText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					readyPickUp = false;
					mittenRing.SetActive(false);
					hit.collider.GetComponent<Animation>().Play("BreakWoodLock");
					GetComponent<AudioSource>().PlayOneShot(BreakWoodSound);
					hit.collider.gameObject.name = "BreakBoxLockOK";
				}
			}
		}
		else if (hit.collider.gameObject.tag == "floor")
		{
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
		if (hit.collider.gameObject.name == "PlaceKorgHere")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handballoonbox1)
				{
					balloonbox1.SetActive(false);
					balloonbox1InPlace.SetActive(true);
					balloonbox1MarkPlace.SetActive(false);
					dropObjectButton.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameController.GetComponent<InventorySystem>().handballoonbox1 = false;
				}
			}
		}
		else
		{
			if (hit.collider.gameObject.tag != "floor")
			{
				if (hit.collider.gameObject.tag != "grus")
				{
					goto LAB_1031980f;
				}
			}
			readyPickUp = false;
			mittenRing.SetActive(false);
		}
	LAB_1031980f:;
		if (hit.collider.gameObject.name == "AirballonPart2_Collider")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			balloonPart2_Glow.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handballoonbox2)
				{
					balloonbox2.SetActive(false);
					balloonbox2InPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					hit.collider.gameObject.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameController.GetComponent<InventorySystem>().handballoonbox2 = false;
					balloonPart2_Glow2 = balloonPart2_Glow;
					goto LAB_10319ae0;
				}
				closeTexts();
				NeedHotAirBalloonPart2Text.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "AirballonPart1_InPlace")
			{
				readyPickUp = false;
				balloonPart2_Glow2 = mittenRing;
				goto LAB_10319ae0;
			}
			goto LAB_10319ae0_e20;
		}
		goto LAB_10319ae0_e21;
	LAB_10319ae0:;
		balloonPart2_Glow2.SetActive(false);
	LAB_10319ae0_e20:;
	LAB_10319ae0_e21:;
		if (hit.collider.gameObject.name == "PropaneTank_Collider")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			propaneTank_Glow.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handpropane)
				{
					propane.SetActive(false);
					propaneInPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					hit.collider.gameObject.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameController.GetComponent<InventorySystem>().handpropane = false;
					propaneTank_Glow2 = propaneTank_Glow;
					goto LAB_10319dc6;
				}
				closeTexts();
				NeedPropaneText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "AirballonPart1_InPlace")
			{
				readyPickUp = false;
				propaneTank_Glow2 = mittenRing;
				goto LAB_10319dc6;
			}
			goto LAB_10319dc6_e22;
		}
		goto LAB_10319dc6_e23;
	LAB_10319dc6:;
		propaneTank_Glow2.SetActive(false);
	LAB_10319dc6_e22:;
	LAB_10319dc6_e23:;
		if (hit.collider.gameObject.name == "GasValve_Collider")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			gasvalve_Glow.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handgasvalve)
				{
					gasvalve.SetActive(false);
					gasvalveInPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					hit.collider.gameObject.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameController.GetComponent<InventorySystem>().handgasvalve = false;
					gasvalve_Glow2 = gasvalve_Glow;
					goto LAB_1031a0ac;
				}
				closeTexts();
				NeedGasValveText.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "AirballonPart1_InPlace")
			{
				readyPickUp = false;
				gasvalve_Glow2 = mittenRing;
				goto LAB_1031a0ac;
			}
			goto LAB_1031a0ac_e24;
		}
		goto LAB_1031a0ac_e25;
	LAB_1031a0ac:;
		gasvalve_Glow2.SetActive(false);
	LAB_1031a0ac_e24:;
	LAB_1031a0ac_e25:;
		if (hit.collider.gameObject.name == "BalloonCollider")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			balloonPart3_Glow.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (gameController.GetComponent<InventorySystem>().handballoonbox3)
				{
					balloonbox3.SetActive(false);
					balloonbox3InPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					hit.collider.gameObject.SetActive(false);
					readyPickUp = false;
					mittenRing.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(PlaceObjects);
					gameController.GetComponent<InventorySystem>().handballoonbox3 = false;
					balloonPart3_Glow2 = balloonPart3_Glow;
					goto LAB_1031a392;
				}
				closeTexts();
				NeedHotAirBalloonPart3Text.SetActive(true);
				gameController.GetComponent<disableText>().newText();
			}
		}
		else
		{
			if (hit.collider.gameObject.name == "AirballonPart1_InPlace")
			{
				readyPickUp = false;
				balloonPart3_Glow2 = mittenRing;
				goto LAB_1031a392;
			}
			goto LAB_1031a392_e26;
		}
		goto LAB_1031a392_e27;
	LAB_1031a392:;
		balloonPart3_Glow2.SetActive(false);
	LAB_1031a392_e26:;
	LAB_1031a392_e27:;
		if (hit.collider.gameObject.name == "GasValve_InPlace")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (balloonbox2InPlace.activeSelf)
				{
					if (!gasvalveIsOnTimer)
					{
						gasvalveIsOnTimer = true;
						StartCoroutine(TurnOnOffGasValve());
					}
				}
				else
				{
					closeTexts();
					NeedMoreBallonPartsText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
			}
		}
		if (hit.collider.gameObject.name == "TurnOnFlameCollider")
		{
			readyPickUp = true;
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!gameController.GetComponent<InventorySystem>().handmatches)
				{
					closeTexts();
					NeedMatchesText.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else if (!gasvalveIsOn)
				{
					closeTexts();
					NeedTurnOnGasFirst.SetActive(true);
					gameController.GetComponent<disableText>().newText();
				}
				else
				{
					flamethrower.SetActive(true);
					balloonFillController.StartFilling();
				}
			}
		}
		if (hit.collider.gameObject.tag != "floor")
		{
			if (hit.collider.gameObject.tag != "drawerout")
			{
				if (hit.collider.gameObject.tag != "grus")
				{
					if (hit.collider.gameObject.tag != "matta")
					{
						if (hit.collider.gameObject.name != "Mathiss")
						{
							if (hit.collider.gameObject.name != "MathissPlatform")
							{
								if (hit.collider.gameObject.name != "Tunna")
								{
									if (hit.collider.gameObject.name != "PedistalObjectHolder")
									{
										if (hit.collider.gameObject.name != "PedistalLockSnurrskiva")
										{
											if (hit.collider.gameObject.name != "HouseWallsPL2")
											{
												if (hit.collider.gameObject.name != "PL2_InnerwallPL2")
												{
													textBort = false;
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		if (textBort)
		{
			return;
		}
		textBort = true;
		readyPickUp = false;
		mittenRing.SetActive(false);
		balloonPart2_Glow.SetActive(false);
		propaneTank_Glow.SetActive(false);
		gasvalve_Glow.SetActive(false);
		balloonPart3_Glow.SetActive(false);
		gatefuseText.SetActive(false);
		shotgunText.SetActive(false);
		teddyText.SetActive(false);
		matchesText.SetActive(false);
		firewoodText.SetActive(false);
		bridgecrankText.SetActive(false);
		lockpickText.SetActive(false);
		plankaText.SetActive(false);
		safekeyText.SetActive(false);
		slingshotText.SetActive(false);
		stoneText.SetActive(false);
		ammoText.SetActive(false);
		vasText.SetActive(false);
		shedkeyText.SetActive(false);
		padlockkeyText.SetActive(false);
		gencableText.SetActive(false);
		coconutText.SetActive(false);
		weaponkeyText.SetActive(false);
		coinText.SetActive(false);
		electricswitchText.SetActive(false);
		trainkeyText.SetActive(false);
		acceleratorText.SetActive(false);
		dooractivatorText.SetActive(false);
		trainTicketText.SetActive(false);
		crowbarText.SetActive(false);
		gasvalveText.SetActive(false);
		propaneText.SetActive(false);
		NeedHotAirBalloonPart2Text.SetActive(false);
		NeedHotAirBalloonPart3Text.SetActive(false);
		NeedMoreBallonPartsText.SetActive(false);
		NeedTurnOnGasFirst.SetActive(false);
	}

	public virtual IEnumerator TurnOnOffGasValve()
	{
		if (!gasvalveIsOn)
		{
			gasvalveIsOn = true;
			gasvalveInPlace.GetComponent<Animation>().Play("TurnOnGas");
			gasSound.SetActive(true);
		}
		else
		{
			gasvalveIsOn = false;
			gasvalveInPlace.GetComponent<Animation>().Play("TurnOffGas");
			flamethrower.SetActive(false);
			gasSound.SetActive(false);
			balloonFillController.StopFilling();
		}
		yield return new WaitForSeconds(1f);
		gasvalveIsOnTimer = false;
	}

	public virtual void closeTexts()
	{
		NeedBridgeCrankText.SetActive(false);
		ItNotWorkText.SetActive(false);
		NeedFuseText.SetActive(false);
		NeedFirewoodText.SetActive(false);
		NeedMatchesText.SetActive(false);
		NeedSafekeyText.SetActive(false);
		CantCarryMoreText.SetActive(false);
		shotgunLoadedText.SetActive(false);
		needShotgunText.SetActive(false);
		NeedShedKeyText.SetActive(false);
		NeedPadlockKeyText.SetActive(false);
		someKindOfPedestal.SetActive(false);
		needsToBeHeavier.SetActive(false);
		somethingMissingHere.SetActive(false);
		YouCanCutThingsText.SetActive(false);
		barrelFullWaterText.SetActive(false);
		VaseFullWaterText.SetActive(false);
		DisgustingWaterText.SetActive(false);
		OldCribText.SetActive(false);
		NeedWeaponKeyText.SetActive(false);
		someKindOfSensorText.SetActive(false);
		NeedAcoinText.SetActive(false);
		needTrainKeyText.SetActive(false);
		needAcceleratorText.SetActive(false);
		TrainNoPowerText.SetActive(false);
		NeedCloseDoorsText.SetActive(false);
		NeedCrowbarText.SetActive(false);
		NeedGasValveText.SetActive(false);
		NeedPropaneText.SetActive(false);
		NeedHotAirBalloonPart2Text.SetActive(false);
		NeedHotAirBalloonPart3Text.SetActive(false);
		NeedMoreBallonPartsText.SetActive(false);
		NeedTurnOnGasFirst.SetActive(false);
	}

	public virtual void closeObjTexts()
	{
		if (!textBort)
		{
			textBort = true;
			readyPickUp = false;
			mittenRing.SetActive(false);
			balloonPart2_Glow.SetActive(false);
			propaneTank_Glow.SetActive(false);
			gasvalve_Glow.SetActive(false);
			balloonPart3_Glow.SetActive(false);
			gatefuseText.SetActive(false);
			shotgunText.SetActive(false);
			teddyText.SetActive(false);
			matchesText.SetActive(false);
			firewoodText.SetActive(false);
			bridgecrankText.SetActive(false);
			lockpickText.SetActive(false);
			plankaText.SetActive(false);
			safekeyText.SetActive(false);
			slingshotText.SetActive(false);
			stoneText.SetActive(false);
			ammoText.SetActive(false);
			vasText.SetActive(false);
			shedkeyText.SetActive(false);
			padlockkeyText.SetActive(false);
			gencableText.SetActive(false);
			coconutText.SetActive(false);
			weaponkeyText.SetActive(false);
			coinText.SetActive(false);
			electricswitchText.SetActive(false);
			trainkeyText.SetActive(false);
			acceleratorText.SetActive(false);
			dooractivatorText.SetActive(false);
			trainTicketText.SetActive(false);
			crowbarText.SetActive(false);
			gasvalveText.SetActive(false);
			propaneText.SetActive(false);
			HotAirBalloonPartsText.SetActive(false);
		}
	}
}
