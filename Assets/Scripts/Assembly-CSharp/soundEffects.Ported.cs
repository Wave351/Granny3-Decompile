// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class soundEffects
{
	public virtual void Start()
	{

	}

	public virtual void playerCaught()
	{
		GetComponent<AudioSource>().PlayOneShot(PCaught);
	}

	public virtual void playerCaughtNightmare()
	{
		GetComponent<AudioSource>().PlayOneShot(PCaught);
		GetComponent<AudioSource>().PlayOneShot(PCaughtNightmare);
	}

	public virtual void openExitDoor()
	{
		GetComponent<AudioSource>().PlayOneShot(exitDoorOpen);
	}

	public virtual void playerGetHit()
	{
		GetComponent<AudioSource>().PlayOneShot(playerHit);
	}

	public virtual void hukarSig()
	{
		GetComponent<AudioSource>().PlayOneShot(hukaSig);
	}

	public virtual void standUp()
	{
		GetComponent<AudioSource>().PlayOneShot(stand);
	}

	public virtual void underBed()
	{
		GetComponent<AudioSource>().PlayOneShot(bedNer);
	}

	public virtual void fromBed()
	{
		GetComponent<AudioSource>().PlayOneShot(bedUpp);
	}

	public virtual void CrossbowShoot()
	{
		GetComponent<AudioSource>().PlayOneShot(taserGunShoot);
	}

	public virtual void CrossbowLoad()
	{
		GetComponent<AudioSource>().PlayOneShot(taserGunLoad);
	}

	public virtual void CoffinIn()
	{
		GetComponent<AudioSource>().PlayOneShot(inCoffin);
	}

	public virtual void CoffinUt()
	{
		GetComponent<AudioSource>().PlayOneShot(OutCoffin);
	}

	public virtual void playerLandSound()
	{
		GetComponent<AudioSource>().PlayOneShot(landSound);
	}

	public virtual void playerLandBRSound()
	{
		GetComponent<AudioSource>().PlayOneShot(landBRSound);
	}

	public virtual void playerLandJumpSound()
	{
		GetComponent<AudioSource>().PlayOneShot(landJumpSound);
	}

	public virtual void playerFallFloor()
	{
		GetComponent<AudioSource>().PlayOneShot(fallFloor);
	}

	public virtual void GunShoot()
	{
		GetComponent<AudioSource>().PlayOneShot(gunShot, 0.5f);
	}

	public virtual void GunShootOpen()
	{
		GetComponent<AudioSource>().PlayOneShot(gunShotOpen);
	}

	public virtual void loadShotgun()
	{
		GetComponent<AudioSource>().PlayOneShot(shotgunLoad);
	}

	public virtual void emptyShotgun()
	{
		GetComponent<AudioSource>().PlayOneShot(shotgunEmpty);
	}

	public virtual void loadedPickup()
	{
		GetComponent<AudioSource>().PlayOneShot(pickUpLoaded);
	}

	public virtual void clickStartButton()
	{
		GetComponent<AudioSource>().PlayOneShot(ClickStartButton);
	}

	public virtual void landInWater()
	{
		GetComponent<AudioSource>().PlayOneShot(plaskljud);
	}

	public virtual void seePlayerNear()
	{
		GetComponent<AudioSource>().PlayOneShot(seeplayerNear);
	}

	public virtual void seePlayerFar()
	{
		GetComponent<AudioSource>().PlayOneShot(seeplayerFar);
	}

	public virtual void shootSlinshot()
	{
		GetComponent<AudioSource>().PlayOneShot(shotslingshot);
	}

	public virtual void loadSlingshot()
	{
		GetComponent<AudioSource>().PlayOneShot(loadslingshot);
	}
}
