using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[Serializable]
public partial class shootGun : MonoBehaviour
{
	public LayerMask layerMask;

	public GameObject gameController;

	public GameObject player;

	public GameObject SeeRay1;

	public GameObject granny;

	public GameObject granpa;

	public GameObject crow;

	public GameObject crowFeathers;

	public GameObject Monster;

	public GameObject Robot;

	public GameObject Subway_window;

	public GameObject Subway_BrokenWindow;

	public GameObject playerShootAnim;

	public bool shooting;

	public GameObject shootButton;

	public int power;

	public GameObject shotgunAnim;

	public GameObject soundHolder;

	public Transform theyHearSound;

	public GameObject noiceDP;

	public Vector3 velocity;

	public float shootTimer;

	public bool readyToShoot;

	public bool shootingOnGascan;

	public Transform grannyForceRagdoll;

	public GameObject GranpaSoffa;

	public GameObject grannyGoneEasyShotText;

	public GameObject grannyGoneNormalShotText;

	public GameObject grannyGoneHardShotText;

	public GameObject grannyGoneExtremeShotText;

	public bool bulletHit;

	public GameObject muzzleSmoke;

	public GameObject shootPoint;

	public float weaponRange;

	public float shootHitTime;

	public GameObject impactSound;
}
