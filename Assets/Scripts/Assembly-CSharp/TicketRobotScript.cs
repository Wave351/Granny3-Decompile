using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class TicketRobotScript : MonoBehaviour
{
	public NavMeshAgent navComponent;

	public Transform player;

	public Transform guardPos;

	public Transform actiDoorsPos;

	public Transform actiDoorsCam;

	public GameObject granny;

	public GameObject granpa;

	public bool SeePlayer;

	public float distanceWaypoint;

	public bool AreaStop;

	public GameObject checkGround;

	public bool okGround;

	public float okGroundTimer;

	public float speed;

	public bool goingBack;

	public bool noTicket;

	public bool playerOK;

	public bool stopPatrol;

	public bool alarm;

	public bool callThem;

	public Transform noiceObj;

	public GameObject dropPoint;

	public GameObject alarmSound;

	public bool inTheNest;

	public bool RobotDead;

	public GameObject smoke1;

	public GameObject smoke2;

	public GameObject smoke3;

	public GameObject RobotHead;

	public GameObject RobotHeadLamp;

	public GameObject Eye1;

	public GameObject Eye2;

	public float timeShot;

	public GameObject robotSound;

	public GameObject checkTicketSound;

	public GameObject ticketPic;

	public bool doorsActivated;

	public bool AfterDoorsActivated;

	public float waitTimer;

	public GameObject trainDoors1;

	public GameObject trainDoors2;

	public GameObject tempCarveInTrain;

	public GameObject doorActivator;

	public GameObject doorActivatorTrain;

	public GameObject doorActivatorNoice;
}
