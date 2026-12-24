// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class PricktavlorVind
{
	public virtual void tavla1()
	{
		skjutplatta1Dead = true;
		skjutCounter += 1f;
		lamp1.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta1");
		Pricktavla1.GetComponent<Animation>().Play("Skjutplatta1Dead");
		hitSound1.SetActive(true);
		Pricktavla1.tag = "Untagged";
		if (skjutCounter == 3f)
		{
			door.tag = "innerdoorClosed";
			doorLock.GetComponent<Animation>().Play("tavelLockOpen");
			doorUnlockSound.SetActive(true);
			spawnAmmoButton.tag = "Untagged";
			plattorAnimStop();
		}
	}

	public virtual void tavla2()
	{
		skjutplatta2Dead = true;
		skjutCounter += 1f;
		lamp2.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
		Pricktavla2.GetComponent<Animation>().Stop("Skjutplatta2");
		Pricktavla2.GetComponent<Animation>().Play("Skjutplatta2Dead");
		hitSound2.SetActive(true);
		Pricktavla2.tag = "Untagged";
		if (skjutCounter == 3f)
		{
			door.tag = "innerdoorClosed";
			doorLock.GetComponent<Animation>().Play("tavelLockOpen");
			doorUnlockSound.SetActive(true);
			spawnAmmoButton.tag = "Untagged";
			plattorAnimStop();
		}
	}

	public virtual void tavla3()
	{
		skjutplatta3Dead = true;
		skjutCounter += 1f;
		lamp3.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
		Pricktavla3.GetComponent<Animation>().Stop("Skjutplatta3");
		Pricktavla3.GetComponent<Animation>().Play("Skjutplatta3Dead");
		hitSound3.SetActive(true);
		Pricktavla3.tag = "Untagged";
		if (skjutCounter == 3f)
		{
			door.tag = "innerdoorClosed";
			doorLock.GetComponent<Animation>().Play("tavelLockOpen");
			doorUnlockSound.SetActive(true);
			spawnAmmoButton.tag = "Untagged";
			plattorAnimStop();
		}
	}

	public virtual void plattorAnimStart()
	{
		if (!skjutplatta1Dead)
		{
			Pricktavla1.GetComponent<Animation>().Play("Skjutplatta1");
			skjutplattorSound.SetActive(true);
		}
		if (!skjutplatta2Dead)
		{
			Pricktavla2.GetComponent<Animation>().Play("Skjutplatta2");
			skjutplattorSound.SetActive(true);
		}
		if (!skjutplatta3Dead)
		{
			Pricktavla3.GetComponent<Animation>().Play("Skjutplatta3");
			skjutplattorSound.SetActive(true);
		}
	}

	public virtual void plattorAnimStop()
	{
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta1");
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta2");
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta3");
		skjutplattorSound.SetActive(false);
	}
}
