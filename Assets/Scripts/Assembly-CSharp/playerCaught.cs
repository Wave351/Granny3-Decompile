using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class playerCaught : MonoBehaviour
{
	public float playerLife;

	public bool grannyTakePlayer;

	public bool granpaTakePlayer;

	public bool monsterTakePlayer;

	public bool slendrinaTakePlayer;

	public bool playerIsShot;

	public bool playerFallDead;

	public bool explodingPlayer;

	public bool playerLostLife;

	public Transform granny;

	public Transform granpa;

	public Transform grannyEye;

	public Transform granpaEye;

	public Transform playerEye;

	public Transform monsterEye;

	public Transform slendrinaEye;

	public Transform PlayerNeck;

	public float speed;

	public float speedTurnSlendrina;

	public GameObject monster;

	public GameObject slendrina;

	public GameObject joystick;

	public GameObject swipe;

	public GameObject duckaKnapp;

	public GameObject playerHukaKnapp;

	public GameObject optionButton;

	public GameObject pickUpButton;

	public GameObject OpenDoorButton;

	public GameObject ShootButton;

	public GameObject mittenring;

	public GameObject footstepScriptHolder;

	public GameObject player;

	public GameObject dooropener;

	public GameObject seeHolder;

	public GameObject playerStop;

	public GameObject MainCam;

	public GameObject allBedButtons;

	public GameObject bedButton1;

	public GameObject bedButton2;

	public GameObject bedButton3;

	public GameObject lockpickButton;

	public GameObject beartrapButton;

	public bool stopFOV;

	public bool startFOV;

	public float timer;

	public GameObject soundHolder;

	public bool soundPlaying;

	public GameObject gameController;

	public float SlendrinaSeeTimer;

	public float faceSlendrinaTime;

	public float faceSlendrinaDiffTime;

	public float SlendrinaLetGo;

	public bool FadingBlood;

	public float offScreenDot;

	public GameObject playerSeeSlendrinaAnim;

	public Image bloodScreenSlendrina;

	public bool testFacingSlendrina;

	public bool teddyInVagga;

	public AudioClip splashAttackSound;

	public bool testKillPlayer;
}
