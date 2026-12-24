// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class disableText
{
	private void Update()
	{
		if (textPickUpOn)
		{
			float num = Time.deltaTime + texttimer1;
			texttimer1 = num;
			if (3f < num)
			{
				textPickUpOn = false;
				textTimer1();
			}
		}
	}

	public virtual void newText()
	{
		textPickUpOn = true;
		texttimer1 = 0f;
	}

	public virtual void newText2()
	{
		textOpenDoorOn = true;
		texttimer2 = 0f;
	}

	public virtual void textTimer1()
	{
		texttimer1 = 0f;
		nothingToUnlockText.SetActive(false);
		NeedBridgeCrankText.SetActive(false);
		ItNotWorkText.SetActive(false);
		NeedFuseText.SetActive(false);
		NeedFirewoodText.SetActive(false);
		NeedMatchesText.SetActive(false);
		NeedSafekeyText.SetActive(false);
		CantCarryMoreText.SetActive(false);
		shotgunLoadedText.SetActive(false);
		needShotgunText.SetActive(false);
		needShedKeyText.SetActive(false);
		needPadlockKeyText.SetActive(false);
		someKindOfPedestal.SetActive(false);
		needsToBeHeavier.SetActive(false);
		somethingMissingHere.SetActive(false);
		gencableInPlaceGlow.SetActive(false);
		cantStartGenYet.SetActive(false);
		YouCanCutThingsText.SetActive(false);
		barrelFullWaterText.SetActive(false);
		VaseFullWaterText.SetActive(false);
		NoElectricityText.SetActive(false);
		DisgustingWaterText.SetActive(false);
		OldCribText.SetActive(false);
		NeedWeaponKeyText.SetActive(false);
		firewoodInPlaceGlow.SetActive(false);
		someKindOfSensorText.SetActive(false);
		NeedAcoinText.SetActive(false);
		needTrainKeyText.SetActive(false);
		needAcceleratorText.SetActive(false);
		TrainNoPowerText.SetActive(false);
		NeedCloseDoorsText.SetActive(false);
		MaybeBrakeGlassText.SetActive(false);
		somethingBlockinDoorText.SetActive(false);
		NeedCrowbarText.SetActive(false);
		NeedGasValveText.SetActive(false);
		NeedPropaneText.SetActive(false);
		NeedHotAirBalloonPart2Text.SetActive(false);
		NeedHotAirBalloonPart3Text.SetActive(false);
		NeedMoreBallonPartsText.SetActive(false);
		NeedTurnOnGasFirst.SetActive(false);
	}

	public virtual void closeAllObjectsTexts()
	{
		FuseText.SetActive(false);
		ShotgunText.SetActive(false);
		TeddyText.SetActive(false);
		MatchesText.SetActive(false);
		firewoodText.SetActive(false);
		bridgecrankText.SetActive(false);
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
		trainKeyText.SetActive(false);
		acceleratorText.SetActive(false);
		doorActivatorText.SetActive(false);
		crowbarText.SetActive(false);
		balloonPart2_Glow.SetActive(false);
		propaneTank_Glow.SetActive(false);
		gasvalve_Glow.SetActive(false);
		balloonPart3_Glow.SetActive(false);
		gasvalveText.SetActive(false);
		propaneText.SetActive(false);
		HotAirBalloonPartsText.SetActive(false);
	}

	public virtual void startCoconutText()
	{
		StartCoroutine(CoconutInHand());
	}

	public virtual IEnumerator CoconutInHand()
	{
		yield return new WaitForSeconds(1f);
		somethingInsideCoconut.SetActive(true);
		yield return new WaitForSeconds(3f);
		somethingInsideCoconut.SetActive(false);
	}

	public virtual void startSlendrinaGoneText()
	{
		StartCoroutine(slendrinaGone());
	}

	public virtual IEnumerator slendrinaGone()
	{
		yield return new WaitForSeconds(3f);
		SlendrinaGoneText.SetActive(true);
		yield return new WaitForSeconds(3f);
		SlendrinaGoneText.SetActive(false);
	}

	public virtual void waterFromVallgrav()
	{
		if (!toDangerousTextOK)
		{
			toDangerousTextOK = true;
			StartCoroutine(tooDangerous());
		}
	}

	public virtual IEnumerator tooDangerous()
	{
		yield return new WaitForSeconds(0.2f);
		monsterSound.SetActive(true);
		yield return new WaitForSeconds(3f);
		itsTooDangerous.SetActive(true);
	}
}
