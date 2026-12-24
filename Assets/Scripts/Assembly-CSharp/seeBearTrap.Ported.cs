// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class seeBearTrap
{
	public virtual void Start()
	{
		layerMask = ~layerMask;
	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		if (playerTaken)
		{
			return;
		}
		if (Physics.Raycast(SeeRay.transform.position, SeeRay.transform.TransformDirection(Vector3.forward), out hit, 5f, layerMask))
		{
			if (hit.collider.gameObject.tag == "BearTrapActivated")
			{
				button.enabled = true;
				UnityEngine.UI.Image button2 = button;
				seeTrap = true;
				button2.GetComponent<removeBeartrap>().seeTrap = true;
				if (!destroyTrap)
				{
					return;
				}
				UnityEngine.UI.Image removeBar2 = removeBar;
				removeBar2.fillAmount = Time.deltaTime * 0.5f + removeBar2.fillAmount;
				if (removeBar.fillAmount != 1f)
				{
					return;
				}
				removeBar.fillAmount = 0f;
				if (hit.collider.gameObject.tag != "BearTrapActivated")
				{
					return;
				}
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				GameObject player2 = player;
				if (!crouchButton.GetComponent<playerCrawl>().PlayerHukarSig)
				{
					player2.GetComponent<FPSControllerNEW>().forwardSpeed = 6f;
					player.GetComponent<FPSControllerNEW>().backwardSpeed = 4f;
					player.GetComponent<FPSControllerNEW>().sidestepSpeed = 6f;
				}
				else
				{
					player2.GetComponent<FPSControllerNEW>().forwardSpeed = 2.5f;
					player.GetComponent<FPSControllerNEW>().backwardSpeed = 2.5f;
					player.GetComponent<FPSControllerNEW>().sidestepSpeed = 2.5f;
				}
				button.GetComponent<removeBeartrap>().seeTrap = false;
				button.enabled = false;
				GameObject crouchButton2 = crouchButton;
				destroyTrap = false;
				crouchButton2.GetComponent<playerCrawl>().playerIsStuck = false;
				if (PlayerPrefs.GetInt("NightMareOnOff") != 0)
				{
					GetComponent<AudioSource>().PlayOneShot(removeBeartrapOrganicSound);
					return;
				}
				GetComponent<AudioSource>().PlayOneShot(removeBeartrapSound);
				return;
			}
			if (hit.collider.gameObject.tag == "floor" && seeTrap)
			{
				UnityEngine.UI.Image button3 = button;
				seeTrap = false;
				button3.GetComponent<removeBeartrap>().seeTrap = false;
				button.enabled = false;
				destroyTrap = false;
			}
			if (hit.collider.gameObject.tag == "grus" && seeTrap)
			{
				UnityEngine.UI.Image button4 = button;
				seeTrap = false;
				button4.GetComponent<removeBeartrap>().seeTrap = false;
				button.enabled = false;
				destroyTrap = false;
			}
			if (hit.collider.gameObject.tag == "BearTrapActivated")
			{
				return;
			}
		}
		if (!seeTrap)
		{
			return;
		}
		UnityEngine.UI.Image button5 = button;
		seeTrap = false;
		button5.GetComponent<removeBeartrap>().seeTrap = false;
		button.enabled = false;
		destroyTrap = false;
	}
}
