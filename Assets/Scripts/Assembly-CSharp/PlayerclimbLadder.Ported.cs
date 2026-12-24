// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class PlayerclimbLadder
{
	private void Start()
	{

	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		Transform transform2 = default;
		Transform transform3 = default;
		if (playerGetCaught)
		{
			if (reset)
			{
				return;
			}
			reset = true;
			seeLadder = false;
			playerclimbing = false;
			climbSound.SetActive(false);
			NotSeeAndNotClimb = false;
			climbButton.SetActive(false);
			player.GetComponent<FPSControllerNEW>().enabled = true;
			playerNotClimbing();
			return;
		}
		if (Physics.Raycast(eyeToLadder.transform.position, transform.TransformDirection(Vector3.forward), out hit, 1f))
		{
			if (hit.collider.gameObject.tag == "ladder")
			{
				seeLadder = true;
			}
			else if (hit.collider.gameObject.tag == "noLadder")
			{
				seeLadder = false;
			}
		}
		else
		{
			seeLadder = false;
		}
		if (!playerclimbing)
		{
			if (!seeLadder)
			{
				if (NotSeeAndNotClimb)
				{
					NotSeeAndNotClimb = false;
					climbButton.SetActive(false);
					crouchButton.SetActive(true);
					goto LAB_10320fab;
				}
				goto LAB_10320fc6;
			}
			if (playerclimbing)
			{
				goto LAB_10320f74;
			}
			if (seeLadder)
			{
				return;
			}
		}
		else
		{
			if (!seeLadder)
			{
				if (!playerclimbing)
				{
					if (!seeLadder)
					{
						if (NotSeeAndNotClimb)
						{
							NotSeeAndNotClimb = false;
							climbButton.SetActive(false);
							crouchButton.SetActive(true);
							goto LAB_10320fab;
						}
						goto LAB_10320fc6;
					}
					if (playerclimbing)
					{
						goto LAB_10320f74;
					}
					if (seeLadder)
					{
						return;
					}
					playerStartclimbing = false;
					player.GetComponent<FPSControllerNEW>().enabled = true;
					climbSound.SetActive(false);
					return;
				}
				goto LAB_10320f74;
			}
			else
			{
				climbButton.SetActive(true);
				crouchButton.SetActive(false);
				NotSeeAndNotClimb = true;
			}
			goto LAB_10320f74_e7;
		}
		goto LAB_10320f74_e8;
	LAB_10320f74:;
		if (!seeLadder)
		{
			climbButton.SetActive(false);
			crouchButton.SetActive(true);
			NotSeeAndNotClimb = true;
			goto LAB_10320fab;
		}
		goto LAB_10320fab_e9;
	LAB_10320fab:;
		climbSound.SetActive(false);
	LAB_10320fab_e9:;
	LAB_10320f74_e7:;
	LAB_10320fc6:;
		if (!playerclimbing)
		{
			if (seeLadder)
			{
				return;
			}
			playerStartclimbing = false;
			player.GetComponent<FPSControllerNEW>().enabled = true;
			climbSound.SetActive(false);
			return;
		}
		if (seeLadder && playerStartclimbing)
		{
			player.GetComponent<FPSControllerNEW>().enabled = false;
			transform2 = chController.transform;
			transform2.position = transform2.position + Vector3.up / climbingSpeed * Time.deltaTime;
			climbSound.SetActive(true);
		}
		if (!playerclimbing)
		{
			if (seeLadder)
			{
				return;
			}
			playerStartclimbing = false;
			player.GetComponent<FPSControllerNEW>().enabled = true;
			climbSound.SetActive(false);
			return;
		}
		if (seeLadder)
		{
			if (playerclimbing)
			{
				return;
			}
			if (seeLadder)
			{
				return;
			}
			playerStartclimbing = false;
			player.GetComponent<FPSControllerNEW>().enabled = true;
			climbSound.SetActive(false);
			return;
		}
		if (playerStartclimbing)
		{
			if (playerIsUp)
			{
				player.GetComponent<FPSControllerNEW>().enabled = false;
				transform3 = chController.transform;
				transform3.position = transform3.position + Vector3.forward / walkOffLadderSpeed * Time.deltaTime;
				climbSound.SetActive(false);
				return;
			}
			if (!playerclimbing)
			{
				if (seeLadder)
				{
					return;
				}
				playerStartclimbing = false;
				player.GetComponent<FPSControllerNEW>().enabled = true;
				climbSound.SetActive(false);
				return;
			}
			if (seeLadder)
			{
				if (playerclimbing)
				{
					return;
				}
				if (seeLadder)
				{
					return;
				}
				playerStartclimbing = false;
				player.GetComponent<FPSControllerNEW>().enabled = true;
				climbSound.SetActive(false);
				return;
			}
		}
	LAB_10320f74_e8:;
		playerStartclimbing = false;
		player.GetComponent<FPSControllerNEW>().enabled = true;
		climbSound.SetActive(false);
	}

	public virtual void playerClimbing()
	{
		climbButton.SetActive(true);
		crouchButton.SetActive(false);
	}

	public virtual void playerNotClimbing()
	{
		climbButton.SetActive(false);
		crouchButton.SetActive(true);
	}

	public virtual void climbButtonPressed()
	{
		playerStartclimbing = true;
	}
}
