// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class playerCrawl
{
	public virtual void Start()
	{

	}

	public virtual void crouching()
	{
		if (PlayerHukarSig)
		{
			player.GetComponent<Animation>().Play("PlayerReserSig");
			if (!playerIsStuck)
			{
				player.GetComponent<FPSControllerNEW>().forwardSpeed = 6f;
				player.GetComponent<FPSControllerNEW>().backwardSpeed = 4f;
				player.GetComponent<FPSControllerNEW>().sidestepSpeed = 6f;
			}
			player.GetComponent<FPSControllerNEW>().playerCrouch = false;
			if (player.GetComponent<FPSControllerNEW>().PlayerIsGrounded)
			{
				player.GetComponent<FPSControllerNEW>().timeInAir = 0f;
			}
			playerHead.transform.localPosition = new Vector3(0f, 1.356f, 0f);
			GameObject soundHolder2 = soundHolder;
			PlayerHukarSig = false;
			soundHolder2.GetComponent<soundEffects>().standUp();
			footstepsHolder.GetComponent<Footsteps>().playerCrouching = false;
			return;
		}
		player.GetComponent<Animation>().Play("PlayerHukarSig");
		if (!playerIsStuck)
		{
			player.GetComponent<FPSControllerNEW>().forwardSpeed = 2.5f;
			player.GetComponent<FPSControllerNEW>().backwardSpeed = 2.5f;
			player.GetComponent<FPSControllerNEW>().sidestepSpeed = 2.5f;
		}
		player.GetComponent<FPSControllerNEW>().playerCrouch = true;
		if (player.GetComponent<FPSControllerNEW>().PlayerIsGrounded)
		{
			player.GetComponent<FPSControllerNEW>().timeInAir = 0f;
		}
		playerHead.transform.localPosition = new Vector3(0f, 0.506f, 0f);
		GameObject soundHolder3 = soundHolder;
		PlayerHukarSig = true;
		soundHolder3.GetComponent<soundEffects>().hukarSig();
		footstepsHolder.GetComponent<Footsteps>().playerCrouching = true;
	}

	public virtual void standUp()
	{
		player.GetComponent<Animation>().Play("PlayerReserSig");
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().playerCrouch = false;
		playerHead.transform.localPosition = new Vector3(0f, 1.356f, 0f);
		GameObject soundHolder2 = soundHolder;
		PlayerHukarSig = false;
		soundHolder2.GetComponent<soundEffects>().standUp();
		footstepsHolder.GetComponent<Footsteps>().playerCrouching = false;
	}

	public virtual void getDown()
	{
		player.GetComponent<Animation>().Play("PlayerHukarSig");
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 2.5f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 2.5f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 2.5f;
		player.GetComponent<FPSControllerNEW>().playerCrouch = true;
		playerHead.transform.localPosition = new Vector3(0f, 0.506f, 0f);
		GameObject footstepsHolder2 = footstepsHolder;
		PlayerHukarSig = true;
		footstepsHolder2.GetComponent<Footsteps>().playerCrouching = true;
	}

	public virtual void standUpFromBed()
	{
		player.GetComponent<Animation>().Play("PlayerReserSig");
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 6f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 4f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 6f;
		player.GetComponent<FPSControllerNEW>().playerCrouch = false;
		playerHead.transform.localPosition = new Vector3(0f, 1.356f, 0f);
		GameObject soundHolder2 = soundHolder;
		PlayerHukarSig = false;
		soundHolder2.GetComponent<soundEffects>().standUp();
		footstepsHolder.GetComponent<Footsteps>().playerCrouching = false;
	}
}
