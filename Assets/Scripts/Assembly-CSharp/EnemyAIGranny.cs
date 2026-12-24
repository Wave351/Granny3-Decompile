using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

[Serializable]
public partial class EnemyAIGranny : MonoBehaviour
{
	public GameObject boneController;

	public GameObject gameController;

	public Transform myTransform;

	public Transform grannyEye;

	public Transform target;

	public GameObject granpa;

	public bool granpaGetPlayer;

	public bool monsterGetPlayer;

	public bool slendrinaGetPlayer;

	public Transform bedtargetTemp1;

	public Transform bedtargetTemp2;

	public Transform bedtargetTemp3;

	public float walkSpeed;

	public float walkAnimSpeed;

	public float grannysFollowSpeed;

	public float grannysAnimFollowSpeed;

	public GameObject bedCam1;

	public bool hidingUnderBed1;

	public GameObject bedCam2;

	public bool hidingUnderBed2;

	public GameObject bedCam3;

	public bool hidingUnderBed3;

	public bool playerHiding;

	public bool playerHidingNotTouch;

	public Transform player;

	public GameObject Player;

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

	public Transform nav10;

	public Transform nav11;

	public Transform nav12;

	public Transform nav13;

	public Transform nav14;

	public Transform nav15;

	public Transform nav16;

	public bool seePlayer;

	public bool seePlayerTimer;

	public float offScreenDot;

	public bool waypointStop;

	public bool waypointStart;

	public float distanceWaypoint;

	public float distance;

	public float attackDistance;

	public bool waypointWaitTime;

	public bool timerOnOff;

	public float timer;

	public float timerSee;

	public float timerSearch;

	public float timerBed;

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

	public GameObject animationHolder;

	public bool startWalk;

	public bool stopWalk;

	public bool startAttack;

	public bool grannyHearPlayer;

	public bool grannyHearObject;

	public bool playerHidingUnderBed;

	public bool grannyLookUnderBed;

	public GameObject allBedButtons;

	public bool playerGetCaught;

	public bool checkInstansName;

	public bool playerFallDeath;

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

	public GameObject bearTrap;

	public GameObject bearTrapNightmare;

	public Transform bearTrapSP;

	public bool droppingBeartrap;

	public bool soundPlaying;

	public GameObject soundHolder1;

	public GameObject soundHolder2;

	public GameObject soundHolder3;

	public GameObject playerSounds;

	public GameObject grannySounds;

	public GameObject[] NPoints;

	public bool seeStairs;

	public bool hitByGun;

	public bool getStunned;

	public bool grannyIsStunned;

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

	public bool grannyEyeColorTimerOn;

	public float grannyEyeColorTimer;

	public GameObject grannyEyeColor;

	public GameObject teddyMusicHolder;

	public GameObject GrannyHuntMusicHolder;

	public GameObject GrannyHuntMusicHolderNightmare;

	public GameObject ObjectHolder;

	public GameObject grannyCloseTrigger;

	public bool tempRotate;

	public bool PlayerEscaped;

	public bool PlayerDead;

	public bool walkingWater;

	public bool playerHaveTeddy;

	public float beforeHitTimer;

	public float howLongFollow;

	public bool playerStandBed;

	public GameObject hitPlayerSoundHolder;
}
