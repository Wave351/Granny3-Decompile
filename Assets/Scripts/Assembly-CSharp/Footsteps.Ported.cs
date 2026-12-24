// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class Footsteps
{
	public virtual void step()
	{
		int n = default;
		AudioSource audioSource = default;
		AudioClip[] footstepConcreteSticky2 = default;
		if (isWalking)
		{
			if ((!walkGrus && !walkWater) || walkConcrete)
			{
				if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
				{
					n = UnityEngine.Random.Range(0, footstepConcreteSticky.Length);
					audioSource = GetComponent<AudioSource>();
					footstepConcreteSticky2 = footstepConcreteSticky;
				}
				else
				{
					n = UnityEngine.Random.Range(0, footstepConcrete.Length);
					audioSource = GetComponent<AudioSource>();
					footstepConcreteSticky2 = footstepConcrete;
				}
			}
			else if (!walkGrus)
			{
				if (!walkWater)
				{
					return;
				}
				n = UnityEngine.Random.Range(0, footstepWater.Length);
				audioSource = GetComponent<AudioSource>();
				footstepConcreteSticky2 = footstepWater;
			}
			else
			{
				n = UnityEngine.Random.Range(0, footstepGrus.Length);
				audioSource = GetComponent<AudioSource>();
				footstepConcreteSticky2 = footstepGrus;
			}
			audioSource.PlayOneShot(footstepConcreteSticky2[n]);
		}
	}

	public virtual void walk()
	{
		Animation animation = default;
		string text = default;
		if (headBob.GetComponent<Animation>().IsPlaying("PlayerHurtNY"))
		{
			return;
		}
		if (isWalking)
		{
			if (!hurt || PlayerPrefs.GetInt("limpingOnOff") != 0)
			{
				if (!morehurt || PlayerPrefs.GetInt("limpingOnOff") != 0)
				{
					headBob.GetComponent<Animation>().Play("HeadbobNY");
					if (!playerCrouching)
					{
						headBob.GetComponent<Animation>()["HeadbobNY"].speed = 1f;
						return;
					}
					animation = headBob.GetComponent<Animation>();
					text = "HeadbobNY";
				}
				else
				{
					headBob.GetComponent<Animation>().Play("Headbob3NY");
					if (!playerCrouching)
					{
						headBob.GetComponent<Animation>()["Headbob3NY"].speed = 1f;
						return;
					}
					animation = headBob.GetComponent<Animation>();
					text = "Headbob3NY";
				}
			}
			else
			{
				headBob.GetComponent<Animation>().Play("Headbob2NY");
				if (!playerCrouching)
				{
					headBob.GetComponent<Animation>()["Headbob2NY"].speed = 1f;
					return;
				}
				animation = headBob.GetComponent<Animation>();
				text = "Headbob2NY";
			}
			animation[text].speed = 0.6f;
			return;
		}
		headBob.GetComponent<Animation>().Play("playerIdleNY");
		headBob.GetComponent<Animation>().Stop("Headbob2NY");
		headBob.GetComponent<Animation>().Stop("Headbob3NY");
		headBob.GetComponent<Animation>().Stop("HeadbobNY");
	}

	public virtual void stopwalk()
	{
		GetComponent<AudioSource>().Stop();
		if (!headBob.GetComponent<Animation>().IsPlaying("playerHurt"))
		{
			headBob.GetComponent<Animation>().Play("playerIdleNY");
		}
		headBob.GetComponent<Animation>().Stop("Headbob2NY");
		headBob.GetComponent<Animation>().Stop("Headbob3NY");
		headBob.GetComponent<Animation>().Stop("HeadbobNY");
	}

	public virtual void playerCaughtSound()
	{
		GetComponent<AudioSource>().PlayOneShot(PCaught);
	}

	public virtual void playerGetHit()
	{
		GetComponent<AudioSource>().PlayOneShot(playerHit);
	}

	public Footsteps()
	{
		isWalking = true;
	}
}
