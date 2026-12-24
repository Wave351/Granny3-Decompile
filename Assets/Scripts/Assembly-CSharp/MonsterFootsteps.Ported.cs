// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class MonsterFootsteps
{
	private void Start()
	{

	}

	private void Update()
	{

	}

	public virtual void step()
	{
		int n = UnityEngine.Random.Range(0, footstepMonster.Length);
		GetComponent<AudioSource>().PlayOneShot(footstepMonster[n]);
	}

	public virtual void waterSplash()
	{
		GetComponent<AudioSource>().PlayOneShot(waterSplashSound);
	}

	public virtual void attackPlayer()
	{
		player.GetComponent<playerCaught>().monsterTakePlayer = true;
	}

	public virtual void attackSound()
	{
		GetComponent<AudioSource>().PlayOneShot(attackPlayerSound);
		GetComponent<AudioSource>().PlayOneShot(splashAttackSound);
	}
}
