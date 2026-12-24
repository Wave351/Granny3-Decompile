using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class EnemyAISlendrina : MonoBehaviour
{
	private enum NPC
	{
		Idle = 0,
		FreeRoam = 1,
		Chasing = 2,
		RunningAway = 3
	}

	private Rigidbody myRigidbody;

	public GameObject gameController;

	public Transform target;

	public Transform targetSeePoint;

	public Transform targetHightPoint;

	public Transform slendrinaEyes;

	public Transform playerCheckPos;

	public Transform playerCam;

	private Transform myTransform;

	public GameObject SlendrinaParent;

	public GameObject granny;

	public GameObject granpa;

	public float moveSpeed;

	public float turnSpeed;

	public float rotateSpeed;

	private Vector3 desiredVelocity;

	public bool isGrounded;

	public float rayDistance;

	public float teleportPositionXmax;

	public float teleportPositionXmin;

	public float teleportPositionY;

	public float teleportPositionZmax;

	public float teleportPositionZmin;

	public float speed;

	public bool playerIsDead;

	public bool teddyInVagga;

	public bool goHide;

	private NPC myState;

	public float minimumRangeSqr;

	public float middleRangeSqr;

	public float maximumRangeSqr;

	public bool isNpcChasing;

	private Vector3 calcDir;

	public bool isSlender;

	public bool isVisible;

	public bool slendrinaSeePlayer;

	public float offScreenDot;

	private bool hasPlayedSeenSound;

	private bool hasPlayedSeenSoundFar;

	private float reduceDistanceAmount;

	public float increaseSpeedAmount;

	public float teleportStart;

	public float teleportRepeating;

	public Transform slendrinaRight;

	public Transform slendrinaLeft;

	public Transform playerRight;

	public Transform playerLeft;

	public bool slendrinaSameY;

	public float teleportTimer;

	public bool youAreDead;

	public float SlendrinaTeleportPos;

	public float number;

	public float sqrDist;

	public GameObject SeeSound;

	public GameObject Player;

	public GameObject PlayerAnim;

	public Transform slendrinaHidePos;

	public bool slendrinaActive;

	public bool slendrinaPassive;

	public bool waitToTeleport;

	public float timeWaitTeleport;

	public bool startFade;

	public Shader shader1;

	public Shader shader2;

	public Renderer rend;

	public GameObject slendrinaTexture;

	public GameObject hairTexture;

	public float timerCount;

	public bool slendrinaVagga;

	public bool slendrinaIsGone;

	public Transform slendrinaVaggaPos;

	public GameObject keyDropPosition;

	public bool StopFadeBody;

	public bool StopFadeHair;

	public bool NotInGame;
}
