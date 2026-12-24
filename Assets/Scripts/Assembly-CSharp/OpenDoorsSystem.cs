using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class OpenDoorsSystem : MonoBehaviour
{
	public LayerMask layerMask;

	public GameObject gameController;

	public GameObject player;

	public GameObject granny;

	public GameObject granpa;

	public GameObject doorRay;

	public GameObject pickUpHolder;

	public bool playerTaken;

	public GameObject openDoorButton;

	public bool openTheDoor;

	public bool playSound;

	public GameObject GrannyHearSound;

	public GameObject GrannyHearPianoSound;

	public float textTimer;

	public bool textTimerOnOff;

	public GameObject Crow;

	public GameObject CrowAttackSound;

	public GameObject CrowAttackBlood;

	public AudioClip draiSpakLjud;

	public GameObject Giljotin;

	public AudioClip giljotinLjud;

	public AudioClip safeOpenLjud;

	public AudioClip klickButton;

	public AudioClip lockedLjud;

	public AudioClip luckaOpen;

	public AudioClip gateLocked;

	public AudioClip spolaLjud;

	public AudioClip bakluckaOpenLjud;

	public AudioClip bakluckaCloseLjud;

	public AudioClip pianoOpenLjud;

	public AudioClip playPianoLjud;

	public GameObject gateOpenSound;

	public GameObject lockpickHolder;

	public GameObject NoElectricityText;

	public GameObject MaybeBrakeGlassText;

	public GameObject somethingBlockinDoorText;

	public bool blockingTextShowed;

	public bool buttonBort;

	public GameObject trainDoorPair1;

	public GameObject trainDoorPair2;

	public float electricSwitchCount;

	public GameObject ticketRobot;

	public GameObject ItNotWorkText;

	public GameObject someKindOfSensorText;

	public GameObject pressEText;

	public bool canJumpIn;

	public GameObject checkPcrouch;

	public GameObject winController;

	public GameObject canJumpInCollider;

	public Transform PlayerInBallon_Point;

	public Transform PlayerOutBallon_Point;

	public Transform PlayerTempParentObjekt;

	public bool playerInBalloon;
}
