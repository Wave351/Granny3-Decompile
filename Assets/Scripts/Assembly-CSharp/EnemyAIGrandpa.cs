using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

[Serializable]
public partial class EnemyAIGrandpa : MonoBehaviour
{
	public GameObject boneController;

	public GameObject gameController;

	public GameObject animationHolder;

	public float walkSpeed;

	public float walkAnimSpeed;

	public float grannysFollowSpeed;

	public float grannysAnimFollowSpeed;

	public Transform myTransform;

	public Transform granpaEye;

	public GameObject granny;

	public GameObject SleepingGranpa;

	public bool granpaSleeping;

	public Transform target;

	public bool grannyGetPlayer;

	public bool monsterGetPlayer;

	public bool slendrinaGetPlayer;

	public Transform bedtargetTemp1;

	public GameObject bedCam1;

	public bool hidingUnderBed1;

	public Transform bedtargetTemp2;

	public GameObject bedCam2;

	public bool hidingUnderBed2;

	public Transform bedtargetTemp3;

	public GameObject bedCam3;

	public bool hidingUnderBed3;

	public bool playerHiding;

	public bool playerHidingNotTouch;

	public Transform playerSeePoint;

	public GameObject player;

	public Transform playerPos;

	public NavMeshAgent navComponent;

	public float number;

	public float speed;

	public Transform nav1;

	public Transform nav2;

	public Transform nav3;

	public Transform nav4;

	public Transform nav5;

	public Transform nav6;

	public Transform nav7;

	public Transform nav8;

	public Transform nav9;

	public bool seePlayer;

	public bool seePlayerTimer;

	public float offScreenDot;

	public bool waypointStop;

	public bool waypointStart;

	public float distanceWaypoint;

	public float distance;

	public float attackDistance;

	public float shootDistance;

	public bool waypointWaitTime;

	public bool timerOnOff;

	public float timer;

	public float timerSee;

	public float timerSearch;

	public float timerBed;

	public float Sleepingtimer;

	public float Sleepingtime;

	public bool wakeUp;

	public float safeTimer;

	public float safeTimerStandStill;

	public bool resetSafeTimer;

	public bool startTimerSearch;

	public bool GrannySearching;

	public bool GrannySearch;

	public bool GrannyMoving;

	public bool attackingPlayer;

	public bool huntPlayer;

	public bool grannyIsFollow;

	public bool startWalk;

	public bool stopWalk;

	public bool startAttack;

	public bool grannyHearPlayer;

	public bool grannyHearObject;

	public bool playerHidingUnderBed;

	public bool grannyLookUnderBed;

	public bool granpaWillShoot;

	public GameObject allBedButtons;

	public GameObject soundHolder1;

	public GameObject soundHolder2;

	public GameObject soundHolder3;

	public bool playerGetCaught;

	public bool checkInstansName;

	public bool dontHitPlayer;

	public GameObject doorRay;

	public GameObject checkGround;

	public float seeClosedDoorTimer;

	public bool grannySeeDoor;

	public bool grannyNOTSeeDoor;

	public bool grannySeeLockedDoor;

	public bool stopSeeLockedDoor;

	public bool playerCaughtLastTime;

	public GameObject playerHukaKnapp;

	public GameObject playerHukaKnappParent;

	public bool soundPlaying;

	public GameObject playerSounds;

	public GameObject grannySounds;

	public GameObject[] NPoints;

	public bool ragdollSpawn;

	public Transform grannyRagdoll;

	public Transform grannyForceRagdoll;

	public GameObject grannyDisaper;

	public GameObject grannyGoneEasyShotText;

	public GameObject grannyGoneNormalShotText;

	public GameObject grannyGoneHardShotText;

	public GameObject grannyGoneExtremeShotText;

	public float grannysVarSpeed;

	public bool turnFacePlayer;

	public bool playerNearGranny;

	public bool GrannyGonnaSmack;

	public GameObject GrannyHuntMusicHolder;

	public GameObject GrannyHuntMusicHolderNightmare;

	public GameObject teddyMusicHolder;

	public GameObject ObjectHolder;

	public GameObject grannyCloseTrigger;

	public bool grannyEyeColorTimerOn;

	public float grannyEyeColorTimer;

	public GameObject redEyes;

	public GameObject shotgunHand;

	public bool granpaSeeSound;

	public bool hitByGun;

	public bool getStunned;

	public bool granpaIsStunned;

	public bool PlayerEscaped;

	public bool PlayerDead;

	public bool walkingWater;

	public bool playerHaveTeddy;

	public bool noRotate;

	public float beforeShootTimer;

	public float beforeShootTime;

	public float beforeHitTimer;

	public float howLongFollow;

	public bool playerStandBed;

	public GameObject hitPlayerSoundHolder;
}
