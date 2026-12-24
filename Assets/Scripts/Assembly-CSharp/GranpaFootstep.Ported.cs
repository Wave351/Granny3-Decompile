// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class GranpaFootstep
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			hitAccMin = -0.1f;
		}
		else
		{
			if (PlayerPrefs.GetInt("DifficultyData") != 1)
			{
				if (PlayerPrefs.GetInt("DifficultyData") == 2)
				{
					hitAccMin = -0.9f;
					hitAccMax = 0.3f;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 3)
				{
					hitAccMin = -1.2f;
					hitAccMax = 0.2f;
				}
				Inaccuracy = UnityEngine.Random.Range(hitAccMin, hitAccMax);
				return;
			}
			hitAccMin = -0.5f;
		}
		hitAccMax = 0.4f;
		Inaccuracy = UnityEngine.Random.Range(hitAccMin, hitAccMax);
	}

	public virtual void Update()
	{
		Vector3 position = default;
		float num = default;
		float num2 = default;
		float num3 = default;
		RaycastHit hit = default;
		if (shoot)
		{
			bulletHit = true;
			muzzleFlash.SetActive(true);
			position = shootPoint.transform.position;
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(muzzleSmoke, position, shootPoint.transform.rotation), 2f);
			shoot = false;
		}
		if (!bulletHit)
		{
			return;
		}
		float num4 = Time.deltaTime + shootHitTime;
		shootHitTime = num4;
		if (num4 <= 0.15f)
		{
			return;
		}
		Vector3 forward = transform.forward;
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		float num5 = Inaccuracy;
		float num6 = num5 * position.x + forward.x;
		float num7 = num5 * insideUnitCircle.y + forward.y;
		float num8 = num5 * 0f + forward.z;
		if (Inaccuracy <= 0f)
		{
			Vector3 position2 = shootPoint.transform.position;
			num = position2.x;
			num2 = position2.y;
			num3 = position2.z;
			Vector3 position3 = playerHitpoint.transform.position;
			Vector3 position4 = shootPoint.transform.position;
			num6 = position3.x - position4.x;
			num7 = position3.y - position4.y;
			num8 = position3.z - position4.z;
		}
		else
		{
			if (0f < Inaccuracy)
			{
				if (granpa.GetComponent<EnemyAIGrandpa>().distance < 8f)
				{
					if (Physics.Raycast(shootPoint.transform.position, playerHitpoint.transform.position - shootPoint.transform.position, out hit, weaponRange))
					{
						if (hit.collider.gameObject.tag == "Player")
						{
							player.GetComponent<playerCaught>().playerIsShot = true;
							granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = true;
							granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = true;
						}
						if (hit.collider.gameObject.tag == "granny")
						{
							granny.GetComponent<EnemyAIGranny>().hitByGun = true;
						}
						UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(impactSound, hit.point, Quaternion.identity), 2f);
						shootHitTime = 0f;
						bulletHit = false;
						Inaccuracy = UnityEngine.Random.Range(hitAccMin, hitAccMax);
					}
					return;
				}
			}
			if (Inaccuracy <= 0f)
			{
				return;
			}
			Vector3 position5 = shootPoint.transform.position;
			num = position5.x;
			num2 = position5.y;
			num3 = position5.z;
		}
		if (Physics.Raycast(new Vector3(num, num2, num3), new Vector3(num6, num7, num8), out hit, weaponRange))
		{
			if (hit.collider.gameObject.tag == "Player")
			{
				player.GetComponent<playerCaught>().playerIsShot = true;
				granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = true;
				granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = true;
			}
			if (hit.collider.gameObject.tag == "granny")
			{
				granny.GetComponent<EnemyAIGranny>().hitByGun = true;
			}
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(impactSound, hit.point, Quaternion.identity), 2f);
			shootHitTime = 0f;
			bulletHit = false;
			Inaccuracy = UnityEngine.Random.Range(hitAccMin, hitAccMax);
		}
	}

	public virtual void step()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			return;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			return;
		}
		if (!walkGrus)
		{
			if (!walkWater)
			{
				int n = UnityEngine.Random.Range(0, footstepGranny.Length);
				GetComponent<AudioSource>().PlayOneShot(footstepGranny[n]);
				return;
			}
			if (!walkGrus)
			{
				if (!walkWater)
				{
					return;
				}
				int n2 = UnityEngine.Random.Range(0, footstepGrusGranny.Length);
				GetComponent<AudioSource>().PlayOneShot(footstepWaterGranny[n2]);
				return;
			}
		}
		int n3 = UnityEngine.Random.Range(0, footstepGrusGranny.Length);
		GetComponent<AudioSource>().PlayOneShot(footstepGrusGranny[n3]);
	}

	public virtual void granpaShoot()
	{
		shoot = true;
	}

	public virtual void granpaNoRotate()
	{
		granpa.GetComponent<EnemyAIGrandpa>().noRotate = true;
	}

	public virtual void granpaRotate()
	{
		granpa.GetComponent<EnemyAIGrandpa>().noRotate = false;
	}

	public GranpaFootstep()
	{
		weaponRange = 50f;
	}
}
