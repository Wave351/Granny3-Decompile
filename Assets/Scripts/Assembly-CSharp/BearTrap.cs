using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

[Serializable]
public partial class BearTrap : MonoBehaviour
{
	public bool beartrapOn;

	public bool beartrapShot;

	public GameObject Granny;

	public Transform spawnObject;

	public GameObject crouchButton;

	public AudioClip ObjectLjud;

	public AudioClip BeartrapOnFloor;

	public GameObject footstepScriptHolder;

	public GameObject player;

	public GameObject playerHead;

	public GameObject GrannyEye;

	public float timer;

	public bool timerStart;

	public bool playerStuck;

	public GameObject gameController;

	public bool beartrapSounded;

	private FPSControllerNEW fpsController;

	private EnemyAIGranny grannyController;

	private Footsteps footstepsController;

	private playerCrawl crawlController;

	private playerInBeartrap playerBeartrapController;

	private Rigidbody trapRigidbody;

	private Animation trapAnimation;

	private AudioSource trapAudioSource;
}
