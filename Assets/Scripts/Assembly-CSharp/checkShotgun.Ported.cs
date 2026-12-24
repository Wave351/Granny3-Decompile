// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class checkShotgun
{
	private void Start()
	{
		HowMuchAmmo = (float)UnityEngine.Random.Range(1, 3);
	}

	private void Update()
	{
		GameObject ammo2Pic2 = default;
		bool flag = default;
		float num = HowMuchAmmo;
		if (num == 0f)
		{
			ammo1Pic.SetActive(false);
			ammo2Pic2 = ammo2Pic;
			flag = false;
		}
		else
		{
			if (num == 1f)
			{
				ammo1Pic.SetActive(true);
				ammo2Pic.SetActive(false);
				if (haveShot)
				{
					float num2 = Time.deltaTime + shootAgainTimer;
					shootAgainTimer = num2;
					if (0.7f < num2 && HowMuchAmmo == 1f && !reload)
					{
						GameObject soundHolder2 = soundHolder;
						reload = true;
						soundHolder2.GetComponent<soundEffects>().loadShotgun();
					}
					if (1.5f < shootAgainTimer)
					{
						gunHolder.GetComponent<shootGun>().readyToShoot = false;
						haveShot = false;
						reload = false;
						shootAgainTimer = 0f;
					}
				}
				return;
			}
			if (num != 2f)
			{
				if (haveShot)
				{
					float num3 = Time.deltaTime + shootAgainTimer;
					shootAgainTimer = num3;
					if (0.7f < num3 && HowMuchAmmo == 1f && !reload)
					{
						GameObject soundHolder3 = soundHolder;
						reload = true;
						soundHolder3.GetComponent<soundEffects>().loadShotgun();
					}
					if (1.5f < shootAgainTimer)
					{
						gunHolder.GetComponent<shootGun>().readyToShoot = false;
						haveShot = false;
						reload = false;
						shootAgainTimer = 0f;
					}
				}
				return;
			}
			ammo1Pic.SetActive(true);
			ammo2Pic2 = ammo2Pic;
			flag = true;
		}
		ammo2Pic2.SetActive(flag);
		if (haveShot)
		{
			float num4 = Time.deltaTime + shootAgainTimer;
			shootAgainTimer = num4;
			if (0.7f < num4 && HowMuchAmmo == 1f && !reload)
			{
				GameObject soundHolder4 = soundHolder;
				reload = true;
				soundHolder4.GetComponent<soundEffects>().loadShotgun();
			}
			if (1.5f < shootAgainTimer)
			{
				gunHolder.GetComponent<shootGun>().readyToShoot = false;
				haveShot = false;
				reload = false;
				shootAgainTimer = 0f;
			}
		}
	}
}
