using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class MoatMonsterControls : MonoBehaviour
{
	public float walkSpeed;

	public float huntingSpeed;

	public NavMeshAgent navComponent;

	public Transform target;

	public float speed;

	public float distanceTarget;

	public GameObject animationHolder;

	public GameObject StartanimationHolder;

	public GameObject player;

	public Transform playerPos;

	public Transform nav1;

	public bool huntPlayer;

	public bool huntingPlayer;

	public bool isDead;

	public bool playerDead;

	public bool startAnimPlayed;

	public bool GameOverScenePlay;

	public GameObject playerHukaKnapp;

	public GameObject playerHukaKnappParent;

	public GameObject GrannyHuntMusicHolder;

	public GameObject granny;

	public GameObject granpa;

	public bool havePlayedWakeupSound;

	public GameObject wakeUpSound;

	public GameObject walkingSound;

	public bool hitByGun;

	public float hitByGunTimer;

	public bool animPlayed;

	public GameObject getHitSound;
}
