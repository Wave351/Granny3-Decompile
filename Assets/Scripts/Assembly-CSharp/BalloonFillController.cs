using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class BalloonFillController : MonoBehaviour
{
	public SkinnedMeshRenderer balloonRenderer;

	public string blendShapeName;

	public float fillSpeed;

	private int blendShapeIndex;

	private bool isFilling;

	private float currentBlendShape;

	public Animation balloonAnimation;

	public string takeOffAnimation;

	private bool hasTakenOff;

	public GameObject airBallonParent;

	public GameObject airBallonDestroyedOnGround;

	public GameObject GasValveInPlace;

	public GameObject AirBalloon;

	public GameObject gameController;

	public GameObject propaneGasCollider;

	public GameObject playerSilhouette;

	public bool playerInBalloon;

	public bool balloonDestroyed;
}
