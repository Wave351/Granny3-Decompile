// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class shootGun
{
	public virtual void Start()
	{
		layerMask = ~layerMask;
	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		if (Input.GetMouseButtonDown(0))
		{
			if (gameController.GetComponent<InventorySystem>().handshotgun)
			{
				if (!gameController.GetComponent<StartNewDay>().menuEnabled)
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
		if (shooting)
		{
			GameObject gameController2 = gameController;
			shooting = false;
			if (gameController2.GetComponent<checkShotgun>().HowMuchAmmo < 1f)
			{
				soundHolder.GetComponent<soundEffects>().emptyShotgun();
				readyToShoot = false;
			}
			else if (1f <= gameController.GetComponent<checkShotgun>().HowMuchAmmo)
			{
				if (!readyToShoot)
				{
					GameObject gameController3 = gameController;
					readyToShoot = true;
					bulletHit = true;
					checkShotgun checkShotgun = gameController3.GetComponent<checkShotgun>();
					checkShotgun.HowMuchAmmo -= 1f;
					gameController.GetComponent<checkShotgun>().haveShot = true;
					soundHolder.GetComponent<soundEffects>().GunShoot();
					shotgunAnim.GetComponent<Animation>().Play("shotgunShootAnim");
					playerShootAnim.GetComponent<Animation>().Play("playerShootNew");
					UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(muzzleSmoke, shootPoint.transform.position, shootPoint.transform.rotation), 2f);
					UnityEngine.Object.Instantiate(theyHearSound, noiceDP.transform.position, noiceDP.transform.rotation);
				}
				else
				{
					shooting = false;
				}
			}
		}
		if (bulletHit)
		{
			Vector3 vector3 = SeeRay1.transform.TransformDirection(Vector3.forward);
			float num = Time.deltaTime + shootHitTime;
			shootHitTime = num;
			if (0.15f < num)
			{
				if (Physics.Raycast(SeeRay1.transform.position, vector3, out hit, weaponRange, layerMask))
				{
					if (hit.rigidbody)
					{
						hit.rigidbody.AddForceAtPosition(vector3 * (float)power, hit.point);
					}
					if (hit.collider.gameObject.tag == "gascan" && !shootingOnGascan)
					{
						shootingOnGascan = true;
						hit.collider.gameObject.GetComponent<explode>().explodeNow();
						StartCoroutine(ResetShootingOnGascan());
					}
					if (hit.collider.gameObject.tag == "granny")
					{
						granny.GetComponent<EnemyAIGranny>().hitByGun = true;
					}
					if (hit.collider.gameObject.tag == "granpa")
					{
						granpa.GetComponent<EnemyAIGrandpa>().hitByGun = true;
					}
					if (hit.collider.gameObject.tag == "granpasoffa")
					{
						granpa.GetComponent<EnemyAIGrandpa>().hitByGun = true;
						gameController.GetComponent<granpaKilledSleep>().granpaHitByGun();
					}
					if (hit.collider.gameObject.tag == "crownest")
					{
						crow.SetActive(false);
						gameController.GetComponent<FireplaceTimer>().crowDead = true;
						crowFeathers.SetActive(true);
						granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = true;
					}
					if (hit.collider.gameObject.tag == "monster")
					{
						Monster.GetComponent<MoatMonsterControls>().hitByGun = true;
					}
					if (hit.collider.gameObject.tag == "robot")
					{
						Robot.GetComponent<TicketRobotScript>().RobotGetShot();
					}
					if (hit.collider.gameObject.name == "Subway_TicketRoomWindow")
					{
						Subway_window.SetActive(false);
						Subway_BrokenWindow.SetActive(true);
					}
					if (hit.collider.gameObject.name == "BlockSkiva")
					{
						hit.collider.gameObject.GetComponent<Rigidbody>().isKinematic = false;
						hit.collider.gameObject.GetComponent<GrannyOrGranpaBreakWood>().enabled = false;
					}
					if (hit.collider.gameObject.tag == "rat")
					{
						hit.collider.gameObject.GetComponent<ratController>().getShoot();
					}
					if (hit.collider.gameObject.tag == "propane" && !shootingOnGascan)
					{
						shootingOnGascan = true;
						hit.collider.gameObject.GetComponent<explode>().explodeNow();
						StartCoroutine(ResetShootingOnGascan());
					}
					if (hit.collider.gameObject.tag == "propaneinplace" && !shootingOnGascan)
					{
						shootingOnGascan = true;
						hit.collider.gameObject.GetComponent<explodeBalloon>().explodeNow();
						StartCoroutine(ResetShootingOnGascan());
					}
					UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(impactSound, hit.point, Quaternion.identity), 2f);
					shootHitTime = 0f;
					bulletHit = false;
				}
			}
		}
	}

	private IEnumerator ResetShootingOnGascan()
	{
		yield return new WaitForSeconds(5f);
		shootingOnGascan = false;
	}

	public shootGun()
	{
		weaponRange = 50f;
		power = 500;
	}
}
