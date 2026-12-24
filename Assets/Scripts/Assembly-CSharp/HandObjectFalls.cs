using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[Serializable]
public partial class HandObjectFalls : MonoBehaviour
{
	public GameObject granny;

	public Transform spawnObject;

	public AudioClip ObjectLjud;

	public AudioClip waterSplash;

	public Transform objectResetPos;

	public Transform objectResetPosVallgrav;

	private bool noSound;

	private bool noicePlayed;
}
