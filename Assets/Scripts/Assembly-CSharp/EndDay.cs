using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public partial class EndDay : MonoBehaviour
{
	public Image bloodScreenTexture;

	public bool FadingBlood;

	public bool FadingBloodStart;

	public bool FadingBloodStop;

	public bool fadeUpMusic;

	public bool fadeDownMusic;

	public GameObject gameController;

	public GameObject boneControllerGranny;

	public GameObject boneControllerGranpa;

	public GameObject granny;

	public GameObject granpa;

	public GameObject monster;

	public GameObject slendrina;

	public GameObject grannyEye;

	public GameObject granpaEye;

	public GameObject mainCam;

	public GameObject footstepsHolder;

	public bool enDayStart;

	public GameObject[] NPoints;

	public Image blackScreenTexture;

	public GameObject gameOverScreen;

	public GameObject daysCountHolder;

	public GameObject Player;

	public Transform grannyStartPos1;

	public Transform granpaStartPos1;

	public Transform monsterStartPos1;

	public Transform playerCam;

	public Transform playerHead;

	public GameObject swipe;

	public float playerRandomSpawn;

	public Transform PlayerSpawnPosition_1;

	public GameObject shootButtonHolder;

	public GameObject fadeMusicHolder;

	public GameObject fadeMusicHolderNightmare;

	public GameObject backgroundSound;

	public GameObject backgroundSoundOutside;

	public GameObject teddyMusicHolder;

	public GameObject PickUpHolder;

	public GameObject DoorHolder;

	public GameObject playerHukarSigButton;

	public GameObject granpaWeapon;

	public GameObject FireplaceHolder;

	public GameObject Fire;

	public GameObject Crow;

	public GameObject bedButton1;

	public GameObject bedButton2;

	public GameObject bedButton3;

	public bool noGranny_Granpa;
}
