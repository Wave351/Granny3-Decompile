// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class BalloonFillController
{
	private void Start()
	{
		if (balloonAnimation == null)
		{
			balloonAnimation = GetComponentInParent<Animation>();
		}
		if (balloonRenderer != null)
		{
			int n = balloonRenderer.sharedMesh.GetBlendShapeIndex(blendShapeName);
			blendShapeIndex = n;
			if (n != -1)
			{
				currentBlendShape = balloonRenderer.GetBlendShapeWeight(n);
			}
		}
	}

	private void Update()
	{
		if (isFilling && blendShapeIndex != -1)
		{
			float num = currentBlendShape;
			if (0f < num && !balloonDestroyed)
			{
				float num2 = num - Time.deltaTime * fillSpeed;
				if (num2 < 0f)
				{
					num2 = 0f;
				}
				else if (100f < num2)
				{
					num2 = 100f;
				}
				currentBlendShape = num2;
				balloonRenderer.SetBlendShapeWeight(blendShapeIndex, num2);
				if (currentBlendShape <= 0f && !hasTakenOff && !balloonDestroyed)
				{
					hasTakenOff = true;
					isFilling = false;
					GasValveInPlace.GetComponent<SphereCollider>().enabled = false;
					AirBalloon.name = "BalloonEscape";
					if (balloonAnimation != null)
					{
						balloonAnimation.Play(takeOffAnimation);
						StartCoroutine(playerEscapeBalloonTimer());
					}
				}
			}
		}
	}

	public void StartFilling()
	{
		isFilling = true;
	}

	public void StopFilling()
	{
		isFilling = false;
	}

	public virtual IEnumerator playerEscapeBalloonTimer()
	{
		CapsuleCollider capsuleCollider = default;
		bool flag = !playerInBalloon;
		if (flag)
		{
			capsuleCollider = propaneGasCollider.GetComponent<CapsuleCollider>();
		}
		else
		{
			capsuleCollider = propaneGasCollider.GetComponent<CapsuleCollider>();
		}
		capsuleCollider.enabled = !flag;
		yield return new WaitForSeconds(10f);
		propaneGasCollider.GetComponent<CapsuleCollider>().enabled = false;
		yield return new WaitForSeconds(5f);
		if (!playerInBalloon)
		{
			if (!balloonDestroyed)
			{
				yield return new WaitForSeconds(30f);
				if (!playerInBalloon && !balloonDestroyed)
				{
					airBallonParent.SetActive(false);
				}
			}
			else
			{
				airBallonParent.SetActive(false);
				airBallonDestroyedOnGround.SetActive(true);
				yield return new WaitForSeconds(30f);
				if (!playerInBalloon && !balloonDestroyed)
				{
					airBallonParent.SetActive(false);
				}
			}
		}
		else if (balloonDestroyed)
		{
			if (playerInBalloon)
			{
				yield return new WaitForSeconds(30f);
				if (!playerInBalloon && !balloonDestroyed)
				{
					airBallonParent.SetActive(false);
				}
			}
			else if (!balloonDestroyed)
			{
				yield return new WaitForSeconds(30f);
				if (!playerInBalloon && !balloonDestroyed)
				{
					airBallonParent.SetActive(false);
				}
			}
			else
			{
				airBallonParent.SetActive(false);
				airBallonDestroyedOnGround.SetActive(true);
				yield return new WaitForSeconds(30f);
				if (!playerInBalloon && !balloonDestroyed)
				{
					airBallonParent.SetActive(false);
				}
			}
		}
		else
		{
			gameController.GetComponent<CheckExitDoors>().CheckBalloonEscape();
			playerSilhouette.SetActive(true);
			yield return new WaitForSeconds(30f);
			if (!playerInBalloon && !balloonDestroyed)
			{
				airBallonParent.SetActive(false);
			}
		}
	}

	public BalloonFillController()
	{
		blendShapeName = "DinBlendShapeHär";
		fillSpeed = 10f;
		blendShapeIndex = -1;
		takeOffAnimation = "BalloonUp";
	}
}
