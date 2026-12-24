using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class playerDead : MonoBehaviour
{
	public GameObject gameController;

	public GameObject blackScreen;

	public Image blackScreenFade;

	public GameObject player;

	public GameObject granny;

	public GameObject granpa;

	public GameObject grannyBone;

	public GameObject granpaBone;

	public GameObject grannySkin;

	public GameObject granpaSkin;

	public GameObject grannyAnim;

	public GameObject granpaAnim;

	public GameObject slendrina;

	public GameObject grannyRagdoll;

	public GameObject granpaRagdoll;

	public GameObject monster;

	public GameObject monsterBody;

	public GameObject monsterAnim;

	public GameObject GameOverText;

	public Image GameOverTextFade;

	public bool endSceneRunning;

	public bool testGameOverScene;

	public bool testOK;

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

	public GameObject objectPlaces;

	public GameObject bloodscreen;

	public GameObject backgroundSoundInside;

	public GameObject backgroundSoundOutside;

	public GameObject MusicHolder;

	public GameObject MusicHolderNightmare;

	public GameObject GameOverMusic;

	public GameObject GameOverMusic2;

	public GameObject GameOverMusic3;

	public GameObject GameOverSceneCarScene;

	public GameObject playerEyeCam;

	public Transform grannyStandPoint;

	public Transform granpaStandPoint;

	public GameObject CamOutsideCar;

	public GameObject Explosion;

	public GameObject dynamite;

	public GameObject GameOverSceneRoofScene;

	public GameObject playerEyeCamRoof;

	public Transform grannyStandPointRoof;

	public Transform granpaStandPointRoof;

	public Transform monsterStandPointRoof;

	public Transform monsterBodyStandPointRoof;

	public GameObject monsterSound;

	public GameObject GameOverSceneSubwayScene;

	public GameObject playerEyeCamSubway;

	public GameObject Train;

	public Transform grannyStandPointTrain;

	public Transform granpaStandPointTrain;

	public GameObject navCarve;
}
