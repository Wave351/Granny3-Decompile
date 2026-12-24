// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class PlayerFreeze
{
	private void Start()
	{
		FreezeScreen.canvasRenderer.SetAlpha(0f);
		timerCount = 10f;
	}

	private void Update()
	{
		if (playerStuckTimer)
		{
			float num = timerCount - Time.deltaTime;
			timerCount = num;
			if (num <= 0f)
			{
				playerStuckTimer = false;
				freezeOFF = true;
				timerCount = 10f;
				playerFreezeFree();
			}
		}
		if (freezeON)
		{
			FreezeScreen.CrossFadeAlpha(1f, 4f, false);
			if (0.9f < FreezeScreen.canvasRenderer.GetAlpha())
			{
				freezeON = false;
			}
		}
		if (freezeOFF)
		{
			FreezeScreen.CrossFadeAlpha(0f, 2f, false);
			if (FreezeScreen.canvasRenderer.GetAlpha() < 0.1f)
			{
				freezeOFF = false;
				FreezeScreen.canvasRenderer.SetAlpha(0f);
			}
		}
	}

	public virtual void playerFreezeStuck()
	{
		GameObject granny = Granny;
		playerStuckTimer = true;
		granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
		if (!Granny.GetComponent<EnemyAIGranny>().hitByGun)
		{
			if (GrannyEye.activeSelf)
			{
				GrannyEye.GetComponent<EnemyEye>().seeRange = 200f;
			}
		}
		player.GetComponent<FPSControllerNEW>().forwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().backwardSpeed = 0f;
		player.GetComponent<FPSControllerNEW>().sidestepSpeed = 0f;
		Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		joystick.SetActive(false);
		crawlButtonParent.SetActive(false);
		allBedButtons.SetActive(false);
		doorRay.SetActive(false);
		pickUpRay.SetActive(false);
		freezeON = true;
	}

	public virtual void playerFreezeFree()
	{
		if (!Granny.GetComponent<EnemyAIGranny>().playerGetCaught)
		{
			joystick.SetActive(true);
			crawlButtonParent.SetActive(true);
			allBedButtons.SetActive(true);
			iceBreakSoundHolder.GetComponent<deactivateIceBreakSound>().playIceBreak();
			GameObject player2 = player;
			if (player.GetComponent<CharacterController>().height == 2.76f)
			{
				player2.GetComponent<FPSControllerNEW>().forwardSpeed = 5f;
				player.GetComponent<FPSControllerNEW>().backwardSpeed = 4f;
				player.GetComponent<FPSControllerNEW>().sidestepSpeed = 5f;
			}
			else if (player2.GetComponent<CharacterController>().height == 1.8f)
			{
				player.GetComponent<FPSControllerNEW>().forwardSpeed = 1f;
				player.GetComponent<FPSControllerNEW>().backwardSpeed = 1f;
				player.GetComponent<FPSControllerNEW>().sidestepSpeed = 1f;
			}
		}
		doorRay.SetActive(true);
		pickUpRay.SetActive(true);
	}
}
