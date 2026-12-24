using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public partial class CheckExitDoors : MonoBehaviour
{
	public GameObject gameController;

	public GameObject blackScreen;

	public Image blackScreenFade;

	public GameObject CongratulationsText;

	public Image CongratulationsTextFade;

	public GameObject player;

	public GameObject granny;

	public GameObject grannySkin;

	public GameObject grannyBone;

	public GameObject granpa;

	public GameObject granpaSkin;

	public GameObject granpaBone;

	public GameObject slendrina;

	public GameObject slendrinaHair;

	public GameObject slendrinaStartPos;

	public GameObject KnarrGolv;

	public GameObject ammo_1;

	public GameObject ammo_2;

	public GameObject ammo_3;

	public GameObject ammo_4;

	public GameObject electricSparkle;

	public GameObject electricSound;

	public GameObject extraCrowbarPlank;

	public GameObject joystick;

	public GameObject swipe;

	public GameObject pickUpButton;

	public GameObject openDoorButton;

	public GameObject optionButton;

	public GameObject crouchButton;

	public GameObject gunButton;

	public GameObject stoneImages;

	public GameObject handObjects;

	public GameObject lockpickPic;

	public GameObject bloodScreen;

	public GameObject dropButton;

	public GameObject FadeInBackyardSound;

	public GameObject FadeInRoofSound;

	public GameObject FadeOutSound;

	public GameObject MusicHolder;

	public GameObject MusicHolderNightmare;

	public GameObject EscapeMusic;

	public GameObject EscapeMusicSubway;

	public GameObject EscapeMusicBalloon;

	public GameObject HuntMusicHolder;

	public GameObject HuntMusicHolderNightmare;

	public bool textOn;

	public float texttimer;

	public GameObject doorIsLockedText;

	public GameObject YouCantLeaveYetText;

	public bool playerWon;

	public bool slendrinaAwake;

	public bool slendrinaGone;

	public GameObject slendrinaTexture;

	public GameObject hairTexture;

	public bool testGateEscapeEscape;

	public bool testOK;

	public GameObject grannyAnim;

	public GameObject granpaAnim;

	public Transform grannyStandPoint;

	public Transform granpaStandPoint;

	public Transform slendrinaStandPoint;

	public GameObject GateEscapeScene;

	public bool trainEscapeIsOn;

	public bool testTrainEscapeEscape;

	public bool testtrainOK;

	public bool trainHasPower;

	public bool trainKeyIsOK;

	public GameObject trainControlLamp;

	public Transform SubwaygrannyStandPoint;

	public Transform SubwaygranpaStandPoint;

	public Transform SubwayslendrinaStandPoint;

	public GameObject TrainEscapeScene;

	public GameObject Train;

	public GameObject playerHead;

	public GameObject Accelerator;

	public GameObject EndCam;

	public Transform grannyStandPointBalloon;

	public Transform granpaStandPointBalloon;

	public Transform slendrinaStandPointBalloon;

	public GameObject BalloonEscapeScene;
}
