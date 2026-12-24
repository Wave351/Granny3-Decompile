using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class InventorySystem : MonoBehaviour
{
	public GameObject gameController;

	public GameObject player;

	public GameObject granny;

	public GameObject granpa;

	public GameObject dropObjectButton;

	public GameObject dropPoint;

	public GameObject throwPoint;

	public GameObject pickUpButton;

	public GameObject mittenRing;

	private Transform dropObject;

	private Rigidbody objectRB;

	public float dropForce;

	public bool objectInHand;

	public GameObject gatefuseHand;

	public Transform newgatefuse;

	public bool handgatefuse;

	public GameObject shotgunHand;

	public Transform newshotgun;

	public bool handshotgun;

	public GameObject shotgunButton;

	public GameObject teddyHand;

	public Transform newteddy;

	public bool handteddy;

	public GameObject matchesHand;

	public Transform newmatches;

	public bool handmatches;

	public GameObject firewoodHand;

	public Transform newfirewood;

	public bool handfirewood;

	public GameObject bridgecrankHand;

	public Transform newbridgecrank;

	public bool handbridgecrank;

	public GameObject plankaHand;

	public Transform newplanka;

	public bool handplanka;

	public GameObject plankaInPlace;

	public GameObject safekeyHand;

	public Transform newsafekey;

	public bool handsafekey;

	public GameObject safeDoor;

	public GameObject slingshotHand;

	public Transform newslingshot;

	public bool handslingshot;

	public GameObject slingshotButton;

	public GameObject vasHand;

	public Transform newvas;

	public bool handvas;

	public GameObject vas2Hand;

	public Transform newvas2;

	public bool handvas2;

	public GameObject shedkeyHand;

	public Transform newshedkey;

	public bool handshedkey;

	public GameObject padlockkeyHand;

	public Transform newpadlockkey;

	public bool handpadlockkey;

	public GameObject gencableHand;

	public Transform newgencable;

	public bool handgencable;

	public GameObject coconutHand;

	public Transform newcoconut;

	public bool handcoconut;

	public GameObject weaponkeyHand;

	public Transform newweaponkey;

	public bool handweaponkey;

	public GameObject coinHand;

	public Transform newcoin;

	public bool handcoin;

	public GameObject electricswitchHand;

	public Transform newelectricswitch;

	public bool handelectricswitch;

	public GameObject trainkeyHand;

	public Transform newtrainkey;

	public bool handtrainkey;

	public GameObject acceleratorHand;

	public Transform newaccelerator;

	public bool handaccelerator;

	public GameObject dooractivatorHand;

	public Transform newdooractivator;

	public bool handdooractivator;

	public GameObject crowbarHand;

	public Transform newcrowbar;

	public bool handcrowbar;

	public GameObject gasvalveHand;

	public Transform newgasvalve;

	public bool handgasvalve;

	public GameObject propaneHand;

	public Transform newpropane;

	public bool handpropane;

	public GameObject balloonbox1Hand;

	public Transform newballoonbox1;

	public bool handballoonbox1;

	public GameObject balloonbox1MarkPlace;

	public GameObject balloonbox2Hand;

	public Transform newballoonbox2;

	public bool handballoonbox2;

	public GameObject balloonbox3Hand;

	public Transform newballoonbox3;

	public bool handballoonbox3;
}
