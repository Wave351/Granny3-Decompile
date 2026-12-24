using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class CrowControl : MonoBehaviour
{
	public Transform target;

	public GameObject crowGone;

	public GameObject CrowAnimHolder;

	public bool isAttacking;

	public bool playerSteal;

	public bool crowDead;

	public bool crowGetShoot;

	public bool crowNotShotAgain;

	public GameObject crowShootLjud;

	public float distanceTarget;

	public float speed;

	public bool crowGetShot;

	public bool playerNear;
}
