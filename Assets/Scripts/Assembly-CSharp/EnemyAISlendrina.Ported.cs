// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class EnemyAISlendrina
{
	private void Start()
	{
		if (!NotInGame)
		{
			myTransform = transform;
			Rigidbody rigidbody = gameObject.GetComponent<Rigidbody>();
			myRigidbody = rigidbody;
			rigidbody.freezeRotation = true;
			Teleportaway();
			if (isSlender)
			{
				InvokeRepeating("TeleportEnemy", teleportStart, teleportRepeating * 1.3f);
				GameObject gameObject2 = GameObject.Find("Player");
				if (gameObject2)
				{
					target = gameObject2.transform;
				}
				if (!target)
				{
					target = GameObject.Find("Player").transform;
				}
			}
		}
		shader1 = Shader.Find("Legacy Shaders/Transparent/Diffuse");
		shader2 = Shader.Find("Mobile/Diffuse");
	}

	private void Awake()
	{
		if (!NotInGame)
		{
			if (isGrounded)
			{
				myRigidbody.linearVelocity = desiredVelocity;
			}
			transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, target.position - transform.position, Time.deltaTime * speed, 0f));
		}
	}

	private void FixedUpdate()
	{
		sqrDist = Vector3.Distance(target.position, transform.position);
		if (isSlender && !waitToTeleport)
		{
			SlenderDecisions();
		}
		if (!NotInGame && playerIsDead && !goHide)
		{
			goHide = true;
			SlendrinaParent.SetActive(false);
			SlendrinaParent.transform.position = slendrinaHidePos.position;
			SlendrinaParent.SetActive(true);
			slendrinaActive = false;
		}
		if (teddyInVagga)
		{
			if (!slendrinaVagga)
			{
				Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
				slendrinaTexture.GetComponent<Renderer>().material.color = new Color(color.r, color.g, color.b, 0f);
				Color color2 = hairTexture.GetComponent<Renderer>().material.color;
				hairTexture.GetComponent<Renderer>().material.color = new Color(color2.r, color2.g, color2.b, 0f);
				slendrinaVagga = true;
				transform.position = slendrinaVaggaPos.position;
				transform.rotation = slendrinaVaggaPos.rotation;
				GameObject player = Player;
				slendrinaActive = false;
				player.GetComponent<playerCaught>().SlendrinaSeeTimer = 0f;
				Player.GetComponent<playerCaught>().faceSlendrinaTime = 0f;
				Player.GetComponent<FPSControllerNEW>().enableMouse();
				gameController.GetComponent<EndDay>().FadingBlood = false;
				playerCam.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				playerCam.GetComponent<Animation>().enabled = true;
				PlayerAnim.GetComponent<Animation>().Stop("LookAtSlendrina");
			}
			if (!slendrinaIsGone)
			{
				float num = Time.deltaTime + timerCount;
				timerCount = num;
				if (num < 5f)
				{
					if (slendrinaTexture.GetComponent<Renderer>().material.color.a < 0.4f)
					{
						Color color3 = slendrinaTexture.GetComponent<Renderer>().material.color;
						slendrinaTexture.GetComponent<Renderer>().material.color = new Color(color3.r, color3.g, color3.b, Time.deltaTime * 0.3f + slendrinaTexture.GetComponent<Renderer>().material.color.a);
					}
					if (hairTexture.GetComponent<Renderer>().material.color.a < 0.5f)
					{
						Color color4 = hairTexture.GetComponent<Renderer>().material.color;
						hairTexture.GetComponent<Renderer>().material.color = new Color(color4.r, color4.g, color4.b, Time.deltaTime * 0.3f + hairTexture.GetComponent<Renderer>().material.color.a);
					}
				}
				if (7f < timerCount)
				{
					Color color5 = slendrinaTexture.GetComponent<Renderer>().material.color;
					slendrinaTexture.GetComponent<Renderer>().material.color = new Color(color5.r, color5.g, color5.b, slendrinaTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.15f);
					Color color6 = hairTexture.GetComponent<Renderer>().material.color;
					hairTexture.GetComponent<Renderer>().material.color = new Color(color6.r, color6.g, color6.b, hairTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.15f);
					if (slendrinaTexture.GetComponent<Renderer>().material.color.a < 0f)
					{
						if (!NotInGame)
						{
							gameController.GetComponent<disableText>().startSlendrinaGoneText();
						}
						keyDropPosition.SetActive(true);
						SlendrinaParent.transform.position = slendrinaHidePos.position;
						gameObject.SetActive(false);
						slendrinaIsGone = true;
					}
				}
			}
		}
		if (!NotInGame)
		{
			myTransform.LookAt(new Vector3(target.position.x, myTransform.position.y, target.position.z));
			Vector3 linearVelocity = myRigidbody.linearVelocity;
			bool waitToTeleport2 = waitToTeleport;
			desiredVelocity = new Vector3(0f, (float)(int)(uint)linearVelocity.y, 0f);
			if (waitToTeleport2)
			{
				float num2 = timeWaitTeleport;
				float deltaTime = Time.deltaTime;
				timeWaitTeleport = deltaTime + num2;
				if (40f < deltaTime + num2)
				{
					waitToTeleport = false;
					timeWaitTeleport = 0f;
				}
			}
		}
	}

	private void MakeSomeDecisions()
	{
		if (!NotInGame)
		{
			bool isNpcChasing2 = isNpcChasing;
			if (maximumRangeSqr < sqrDist || sqrDist < middleRangeSqr)
			{
				if (!isNpcChasing2)
				{
					myState = NPC.FreeRoam;
					return;
				}
			}
			else
			{
				if (sqrDist < minimumRangeSqr)
				{
					int n = 0;
					if (!isNpcChasing2)
					{
						n = 3;
					}
					myState = (NPC)n;
					return;
				}
				if (!isNpcChasing2)
				{
					myState = NPC.RunningAway;
					return;
				}
			}
			myState = NPC.Chasing;
		}
	}

	private void TeleportEnemy()
	{
		RaycastHit hit = default;
		if (!NotInGame && !playerIsDead && !slendrinaPassive && !teddyInVagga && !waitToTeleport)
		{
			CheckIfVisible();
			if (!slendrinaSeePlayer)
			{
				if (Physics.Raycast(target.localPosition + target.forward * SlendrinaTeleportPos * minimumRangeSqr, transform.TransformDirection(-Vector3.up), out hit, Mathf.Infinity))
				{
					if (hit.collider.gameObject.tag != "grus")
					{
						if (hit.collider.gameObject.tag != "floor")
						{
							return;
						}
					}
					Vector3 point = hit.point;
					myTransform.localPosition = new Vector3(point.x + 0f, point.y + playerCheckPos.localPosition.y / 6f, point.z + 0f);
					slendrinaActive = true;
				}
			}
		}
	}

	private void SlenderDecisions()
	{
		RaycastHit hit = default;
		if (NotInGame)
		{
			return;
		}
		CheckIfVisible();
		if (!isVisible)
		{
			if (playerIsDead)
			{
				hasPlayedSeenSound = false;
				hasPlayedSeenSoundFar = false;
				return;
			}
		}
		else
		{
			if (playerIsDead)
			{
				hasPlayedSeenSound = false;
				hasPlayedSeenSoundFar = false;
				return;
			}
			if (slendrinaActive && !slendrinaPassive)
			{
				if (!teddyInVagga)
				{
					if (maximumRangeSqr < sqrDist)
					{
						if (!Physics.Linecast(myTransform.position, target.position, out hit))
						{
							return;
						}
						if (hit.collider.gameObject.tag != "Player")
						{
							return;
						}
						myState = NPC.Idle;
						return;
					}
					if (sqrDist <= middleRangeSqr)
					{
						if (!Physics.Linecast(slendrinaRight.position, playerRight.position, out hit))
						{
							if (!Physics.Linecast(slendrinaLeft.position, playerLeft.position, out hit))
							{
								myState = NPC.Chasing;
								Player.GetComponent<playerCaught>().faceSlendrinaTime = 0f;
								return;
							}
						}
						if (hit.collider.gameObject.tag == "Player")
						{
							GameObject player = Player;
							myState = NPC.Idle;
							player.GetComponent<playerCaught>().faceSlendrina();
							gameController.GetComponent<EndDay>().FadingBlood = true;
							slendrinaSeePlayer = true;
							if (!hasPlayedSeenSound)
							{
								SeeSound.GetComponent<soundEffects>().seePlayerNear();
								hasPlayedSeenSound = true;
							}
						}
					}
					else
					{
						if (sqrDist <= middleRangeSqr)
						{
							return;
						}
						if (maximumRangeSqr <= sqrDist)
						{
							return;
						}
						if (!Physics.Linecast(slendrinaRight.position, playerRight.position, out hit))
						{
							if (!Physics.Linecast(slendrinaLeft.position, playerLeft.position, out hit))
							{
								myState = NPC.Chasing;
								Player.GetComponent<playerCaught>().faceSlendrinaTime = 0f;
								return;
							}
						}
						if (hit.collider.gameObject.tag == "Player")
						{
							myState = NPC.Idle;
							if (sqrDist < maximumRangeSqr)
							{
								Player.GetComponent<playerCaught>().faceSlendrina();
								gameController.GetComponent<EndDay>().FadingBlood = true;
								slendrinaSeePlayer = true;
							}
							if (!hasPlayedSeenSoundFar)
							{
								SeeSound.GetComponent<soundEffects>().seePlayerFar();
								hasPlayedSeenSoundFar = true;
							}
						}
					}
					if (hit.collider.gameObject.tag == "Player")
					{
						return;
					}
					GameObject player2 = Player;
					myState = NPC.Chasing;
					player2.GetComponent<playerCaught>().faceSlendrinaTime = 0f;
					Teleportaway();
					return;
				}
				if (playerIsDead)
				{
					hasPlayedSeenSound = false;
					hasPlayedSeenSoundFar = false;
					return;
				}
				if (!teddyInVagga)
				{
					if (sqrDist < middleRangeSqr && hasPlayedSeenSound)
					{
						Teleportaway();
						waitToTeleport = true;
					}
					if (sqrDist < maximumRangeSqr && hasPlayedSeenSoundFar)
					{
						Teleportaway();
						waitToTeleport = true;
					}
					int n = 0;
					if (minimumRangeSqr <= sqrDist)
					{
						n = 2;
					}
					myState = (NPC)n;
				}
				hasPlayedSeenSound = false;
				hasPlayedSeenSoundFar = false;
				return;
			}
		}
		if (!teddyInVagga)
		{
			if (sqrDist < middleRangeSqr && hasPlayedSeenSound)
			{
				Teleportaway();
				waitToTeleport = true;
			}
			if (sqrDist < maximumRangeSqr && hasPlayedSeenSoundFar)
			{
				Teleportaway();
				waitToTeleport = true;
			}
			int n2 = 0;
			if (minimumRangeSqr <= sqrDist)
			{
				n2 = 2;
			}
			myState = (NPC)n2;
		}
		hasPlayedSeenSound = false;
		hasPlayedSeenSoundFar = false;
	}

	private void CheckIfVisible()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		if (!NotInGame)
		{
			Vector3 forward = target.forward;
			Vector3 position = slendrinaEyes.position;
			Vector3 position2 = targetSeePoint.position;
			float num4 = position.x - position2.x;
			float num5 = position.y - position2.y;
			float num6 = position.z - position2.z;
			float num7 = Mathf.Sqrt((float)(double)(num4 * num4 + num5 * num5 + num6 * num6));
			if (1e-05f < num7)
			{
				num = num6 / num7;
				num2 = num4 / num7;
				num3 = num5 / num7;
			}
			else
			{
				num2 = 0f;
				num3 = 0f;
				num = 0f;
			}
			if (offScreenDot < num3 * forward.y + num2 * forward.x + num * forward.z)
			{
				isVisible = true;
				return;
			}
			isVisible = false;
			slendrinaSeePlayer = false;
		}
	}

	private void ReduceDistance()
	{
		if (!NotInGame)
		{
			minimumRangeSqr -= reduceDistanceAmount;
			moveSpeed = increaseSpeedAmount + moveSpeed;
		}
	}

	private void Moving(Vector3 lookDirection)
	{
		RaycastHit hit = default;
		if (NotInGame)
		{
			return;
		}
		Vector3 position = myTransform.position;
		Vector3 right = myTransform.right;
		float num = position.z + right.z * 0.2f;
		float num2 = position.y + right.y * 0.2f;
		float num3 = position.x + right.x * 0.2f;
		if (!Physics.Raycast(myTransform.position - myTransform.right * 0.2f, myTransform.forward, out hit, rayDistance))
		{
			if (!Physics.Raycast(new Vector3(num3, num2, num), myTransform.forward, out hit, rayDistance))
			{
				Vector3 forward = myTransform.forward;
				float num4 = moveSpeed;
				desiredVelocity = forward * num4;
				desiredVelocity.y = myRigidbody.linearVelocity.y;
				return;
			}
		}
		if (hit.collider.gameObject.tag == "grus")
		{
			if (hit.collider.gameObject.tag == "floor")
			{
				Vector3 forward2 = myTransform.forward;
				float num5 = moveSpeed;
				desiredVelocity = forward2 * num5;
				desiredVelocity.y = myRigidbody.linearVelocity.y;
				return;
			}
		}
		Vector3 forward3 = myTransform.forward;
		float num6 = moveSpeed;
		desiredVelocity = forward3 * num6;
		desiredVelocity.y = myRigidbody.linearVelocity.y;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.gameObject.tag != "grus")
		{
			if (collision.collider.gameObject.tag != "floor")
			{
				return;
			}
		}
		isGrounded = true;
	}

	private void OnCollisionStay(Collision collision)
	{
		if (collision.collider.gameObject.tag != "grus")
		{
			if (collision.collider.gameObject.tag != "floor")
			{
				return;
			}
		}
		isGrounded = true;
	}

	private void OnCollisionExit(Collision collision)
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!NotInGame)
		{
			if (other.gameObject.tag != "Player")
			{
				if (other.gameObject.tag != "granny")
				{
					if (other.gameObject.tag != "granpa")
					{
						return;
					}
				}
			}
			Teleportaway();
		}
	}

	public void Teleportaway()
	{
		if (!NotInGame)
		{
			if (!playerIsDead && !teddyInVagga)
			{
				waitToTeleport = true;
				SlendrinaParent.transform.position = slendrinaHidePos.position;
				GameObject player = Player;
				slendrinaActive = false;
				player.GetComponent<playerCaught>().SlendrinaSeeTimer = 0f;
				Player.GetComponent<playerCaught>().faceSlendrinaTime = 0f;
				Player.GetComponent<FPSControllerNEW>().enableMouse();
				gameController.GetComponent<EndDay>().FadingBlood = false;
				playerCam.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				PlayerAnim.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				target.transform.localRotation = Quaternion.Euler(0f, target.transform.localEulerAngles.y, 0f);
				playerCam.GetComponent<Animation>().enabled = true;
			}
			PlayerAnim.GetComponent<Animation>().Stop("LookAtSlendrina");
		}
	}

	public virtual IEnumerator startSlendrina()
	{
		if (!NotInGame)
		{
			yield return new WaitForSeconds(20f);
			playerIsDead = false;
			goHide = false;
		}
	}

	public void waitForTeleport()
	{
		waitToTeleport = true;
	}

	public EnemyAISlendrina()
	{
		moveSpeed = 6f;
		turnSpeed = 2f;
		rotateSpeed = 2f;
		rayDistance = 20f;
		isNpcChasing = true;
		float num = Vector3.forward.y;
		float num2 = Vector3.forward.z;
		calcDir = new Vector3(Vector3.forward.x, num, num2);
		isSlender = true;
		offScreenDot = 0.8f;
		increaseSpeedAmount = 0.2f;
	}
}
