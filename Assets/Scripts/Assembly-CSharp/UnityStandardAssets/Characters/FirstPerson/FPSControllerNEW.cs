using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Utility;

namespace UnityStandardAssets.Characters.FirstPerson
{
	[RequireComponent(typeof(CharacterController))]
	[RequireComponent(typeof(AudioSource))]
	public partial class FPSControllerNEW : MonoBehaviour
	{
		public LayerMask layerMask;

		[SerializeField]
		private bool m_IsWalking;

		[SerializeField]
		public float forwardSpeed;

		[SerializeField]
		public float backwardSpeed;

		[SerializeField]
		public float sidestepSpeed;

		[SerializeField]
		private float m_RunSpeed;

		[SerializeField]
		private MouseLook m_MouseLook;

		[SerializeField]
		private CurveControlledBob m_HeadBob;

		[SerializeField]
		private LerpControlledBob m_JumpBob;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_RunstepLenghten;

		[SerializeField]
		private float m_StepInterval;

		[SerializeField]
		private bool m_UseFovKick;

		[SerializeField]
		private FOVKick m_FovKick;

		[SerializeField]
		private float m_GravityMultiplier;

		[SerializeField]
		private float m_StickToGroundForce;

		[SerializeField]
		private bool m_UseHeadBob;

		private Vector3 m_OriginalCameraPosition;

		private CollisionFlags m_CollisionFlags;

		public Camera m_Camera;

		private Vector2 m_Input;

		public Transform cameraPivot;

		public GameObject gameController;

		private float m_StepCycle;

		private float m_NextStep;

		private AudioSource m_AudioSource;

		public float gravity;

		public float inAirMultiplier;

		public Vector2 rotationSpeed;

		private Transform thisTransform;

		private Vector3 m_MoveDir;

		private bool m_Jumping;

		private CharacterController character;

		private bool m_PreviouslyGrounded;

		private Vector3 velocity;

		public Transform playerRagdoll;

		public bool ragdollIsHere;

		private bool playerHurt;

		public GameObject footstepScriptHolder;

		public GameObject headBobAnimHolder;

		public GameObject mainCam;

		public bool playerCaught;

		public bool playerRestart;

		public bool playerCrouch;

		public bool PlayerIsGrounded;

		public bool PlayerIsFalling;

		public bool fallTimerStarted;

		public bool playerLandHard;

		public bool NotStand;

		public bool walkingWater;

		public bool haveSplashed;

		public bool landSoundPlayed;

		public float timeInAir;

		public float fallHurtBad;

		public float hitRoofDistance;

		public GameObject soundHolder;

		public GameObject FallsoundHolder;

		public GameObject huntMusicHolder;

		public GameObject huntMusicHolderNightmare;

		public GameObject Player;

		public GameObject checkGround;

		public GameObject joystickParent;

		public GameObject crouchButton;

		public GameObject crouchButtonScript;

		public GameObject lookMovement;

		public GameObject playerLandAnim;

		public GameObject monster;

		public GameObject granny;

		public GameObject granpa;

		public GameObject monsterWalkSound;

		public GameObject inGameOptionMenu;

		public int startingPitch;

		public object audio;

		public bool tempGravity;

		public bool playerEscape;

		public bool playerMoving;

		public bool onElevator;

		private float speed;

		public float mouseSens;

		public AudioClip PCaught;

		public AudioClip playerHit;

		public bool resetSwipeToZero;

		public GameObject landHardSound;

		public GameObject landHardSoundGrus;

		public bool SeeSlendrina;

		public bool canNotCrouch;

		public float fallDead;

		public bool playerInBalloon;
	}
}
