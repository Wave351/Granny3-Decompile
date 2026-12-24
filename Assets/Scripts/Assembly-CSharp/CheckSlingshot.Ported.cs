// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class CheckSlingshot
{
	private void Update()
	{
		RaycastHit hit = default;
		GameObject shootButton2 = default;
		bool flag = default;
		Vector3 vector3 = shootPoint.transform.TransformDirection(Vector3.forward);
		if (Input.GetMouseButtonDown(0))
		{
			if (GameController.GetComponent<InventorySystem>().handslingshot && 1f <= HowMuchStones)
			{
				if (!GameController.GetComponent<StartNewDay>().menuEnabled)
				{
					if (!player.GetComponent<FPSControllerNEW>().canNotCrouch)
					{
						if (!player.GetComponent<FPSControllerNEW>().playerCaught)
						{
							shooting = true;
						}
					}
				}
			}
		}
		if (shooting && !haveShot)
		{
			animPlayed = false;
			if (1f <= HowMuchStones)
			{
				haveShot = true;
				shooting = false;
				if (shootPoint != null)
				{
					UnityEngine.Object.Instantiate(stone, shootPoint.transform.position, shootPoint.transform.rotation);
				}
				HowMuchStones -= 1f;
				if (!animPlayed)
				{
					animPlayed = true;
					slingshotAnim.GetComponent<Animation>().Play("slingshotShoot");
					soundHolder.GetComponent<soundEffects>().shootSlinshot();
					if (Physics.Raycast(shootPoint.transform.position, vector3, out hit, 15f))
					{
						if (hit.collider.gameObject.name == "Subway_TicketRoomWindow")
						{
							Subway_window.GetComponent<breakGlass>().glassBreak();
						}
					}
				}
			}
		}
		float num = HowMuchStones;
		if (num == 0f)
		{
			SlingshotReady.SetActive(false);
			SlingshotNotReady.SetActive(true);
			stone1Pic.SetActive(false);
			stone2Pic.SetActive(false);
			stone3Pic.SetActive(false);
			shootButton2 = shootButton;
			flag = false;
		}
		else if (num == 1f)
		{
			if (!haveShot)
			{
				SlingshotReady.SetActive(true);
				SlingshotNotReady.SetActive(false);
			}
			stone1Pic.SetActive(true);
			stone2Pic.SetActive(false);
			stone3Pic.SetActive(false);
			if (animPlayed)
			{
				if (haveShot)
				{
					shootAgainTimer = Time.deltaTime + shootAgainTimer;
					SlingshotReady.SetActive(false);
					SlingshotNotReady.SetActive(true);
					if (0.7f < shootAgainTimer && 1f <= HowMuchStones && !reload)
					{
						GameObject soundHolder2 = soundHolder;
						reload = true;
						soundHolder2.GetComponent<soundEffects>().loadSlingshot();
						slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
						animPlayed = false;
					}
					if (1f < shootAgainTimer)
					{
						GameObject slingshotReady = SlingshotReady;
						haveShot = false;
						reload = false;
						shootAgainTimer = 0f;
						slingshotReady.SetActive(true);
						SlingshotNotReady.SetActive(false);
						animPlayed = false;
					}
				}
				return;
			}
			GameObject gameController = GameController;
			animPlayed = true;
			if (!gameController.GetComponent<InventorySystem>().handslingshot)
			{
				if (haveShot)
				{
					shootAgainTimer = Time.deltaTime + shootAgainTimer;
					SlingshotReady.SetActive(false);
					SlingshotNotReady.SetActive(true);
					if (0.7f < shootAgainTimer && 1f <= HowMuchStones && !reload)
					{
						GameObject soundHolder3 = soundHolder;
						reload = true;
						soundHolder3.GetComponent<soundEffects>().loadSlingshot();
						slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
						animPlayed = false;
					}
					if (1f < shootAgainTimer)
					{
						GameObject slingshotReady2 = SlingshotReady;
						haveShot = false;
						reload = false;
						shootAgainTimer = 0f;
						slingshotReady2.SetActive(true);
						SlingshotNotReady.SetActive(false);
						animPlayed = false;
					}
				}
				return;
			}
			slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
			soundHolder.GetComponent<soundEffects>().loadSlingshot();
			shootButton2 = shootButton;
			flag = true;
		}
		else
		{
			if (num == 2f)
			{
				if (!haveShot)
				{
					SlingshotReady.SetActive(true);
					SlingshotNotReady.SetActive(false);
				}
				stone1Pic.SetActive(true);
				stone2Pic.SetActive(true);
				stone3Pic.SetActive(false);
				if (haveShot)
				{
					shootAgainTimer = Time.deltaTime + shootAgainTimer;
					SlingshotReady.SetActive(false);
					SlingshotNotReady.SetActive(true);
					if (0.7f < shootAgainTimer && 1f <= HowMuchStones && !reload)
					{
						GameObject soundHolder4 = soundHolder;
						reload = true;
						soundHolder4.GetComponent<soundEffects>().loadSlingshot();
						slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
						animPlayed = false;
					}
					if (1f < shootAgainTimer)
					{
						GameObject slingshotReady3 = SlingshotReady;
						haveShot = false;
						reload = false;
						shootAgainTimer = 0f;
						slingshotReady3.SetActive(true);
						SlingshotNotReady.SetActive(false);
						animPlayed = false;
					}
				}
				return;
			}
			if (num != 3f)
			{
				if (haveShot)
				{
					shootAgainTimer = Time.deltaTime + shootAgainTimer;
					SlingshotReady.SetActive(false);
					SlingshotNotReady.SetActive(true);
					if (0.7f < shootAgainTimer && 1f <= HowMuchStones && !reload)
					{
						GameObject soundHolder5 = soundHolder;
						reload = true;
						soundHolder5.GetComponent<soundEffects>().loadSlingshot();
						slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
						animPlayed = false;
					}
					if (1f < shootAgainTimer)
					{
						GameObject slingshotReady4 = SlingshotReady;
						haveShot = false;
						reload = false;
						shootAgainTimer = 0f;
						slingshotReady4.SetActive(true);
						SlingshotNotReady.SetActive(false);
						animPlayed = false;
					}
				}
				return;
			}
			if (!haveShot)
			{
				SlingshotReady.SetActive(true);
				SlingshotNotReady.SetActive(false);
			}
			stone1Pic.SetActive(true);
			stone2Pic.SetActive(true);
			shootButton2 = stone3Pic;
			flag = true;
		}
		shootButton2.SetActive(flag);
		if (haveShot)
		{
			shootAgainTimer = Time.deltaTime + shootAgainTimer;
			SlingshotReady.SetActive(false);
			SlingshotNotReady.SetActive(true);
			if (0.7f < shootAgainTimer && 1f <= HowMuchStones && !reload)
			{
				GameObject soundHolder6 = soundHolder;
				reload = true;
				soundHolder6.GetComponent<soundEffects>().loadSlingshot();
				slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
				animPlayed = false;
			}
			if (1f < shootAgainTimer)
			{
				GameObject slingshotReady5 = SlingshotReady;
				haveShot = false;
				reload = false;
				shootAgainTimer = 0f;
				slingshotReady5.SetActive(true);
				SlingshotNotReady.SetActive(false);
				animPlayed = false;
			}
		}
	}

	private void SpawnVFX()
	{
		if (shootPoint != null)
		{
			UnityEngine.Object.Instantiate(stone, shootPoint.transform.position, shootPoint.transform.rotation);
		}
	}

	public void reloadPickup()
	{
		if (GameController.GetComponent<InventorySystem>().handslingshot && 1f <= HowMuchStones)
		{
			slingshotAnim.GetComponent<Animation>().Play("slingshotReload");
			soundHolder.GetComponent<soundEffects>().loadSlingshot();
			shootButton.SetActive(true);
			animPlayed = false;
		}
	}
}
