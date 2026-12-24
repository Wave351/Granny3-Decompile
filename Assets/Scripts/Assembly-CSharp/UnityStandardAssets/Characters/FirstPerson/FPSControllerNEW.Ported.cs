// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
using UnityStandardAssets.Utility;

namespace UnityStandardAssets.Characters.FirstPerson
{
	public partial class FPSControllerNEW
	{
		public virtual void Start()
		{
			layerMask = ~layerMask;
			timeInAir = 0f;
			Vector3 localPosition = m_Camera.transform.localPosition;
			m_OriginalCameraPosition = localPosition;
			Transform transform2 = GetComponent<Transform>();
			if (transform2 == null)
			{
				thisTransform = null;
			}
			else
			{
				thisTransform = transform2;
			}
			CharacterController characterController = GetComponent<CharacterController>();
			if (characterController == null)
			{
				character = null;
			}
			else
			{
				character = characterController;
			}
			MouseLook mouseLook = m_MouseLook;
			m_AudioSource = GetComponent<AudioSource>();
			mouseLook.Init(transform, m_Camera.transform);
			m_StepCycle = 0f;
			m_NextStep = 0f;
			m_Jumping = false;
			GameObject gameObject2 = GameObject.Find("PlayerSpawn");
			if (gameObject2)
			{
				thisTransform.position = gameObject2.transform.position;
			}
			MouseLook mouseLook2 = m_MouseLook;
			if (PlayerPrefs.GetFloat("MouseSens") != 0f)
			{
				mouseLook2.XSensitivity = PlayerPrefs.GetFloat("MouseSens");
				m_MouseLook.YSensitivity = PlayerPrefs.GetFloat("MouseSens");
				return;
			}
			mouseLook2.XSensitivity = 2f;
			m_MouseLook.YSensitivity = 2f;
		}

		public virtual void OnEndGame()
		{
			enabled = false;
		}

		private void Update()
		{
			RotateView();
			if (!m_PreviouslyGrounded)
			{
				if (character.isGrounded)
				{
					StartCoroutine(m_JumpBob.DoBobCycle());
					m_Jumping = false;
				}
			}
			m_PreviouslyGrounded = character.isGrounded;
			if (!playerCaught)
			{
				if (!gameController.GetComponent<StartNewDay>().menuEnabled && !canNotCrouch)
				{
					if (Input.GetKeyDown(KeyCode.C) && !NotStand)
					{
						crouchButtonScript.GetComponent<playerCrawl>().crouching();
					}
				}
				if (Input.GetKeyDown(KeyCode.Escape) && !playerEscape && !playerCaught)
				{
					if (!gameController.GetComponent<StartNewDay>().menuEnabled)
					{
						inGameOptionMenu.SetActive(true);
						Time.timeScale = 0f;
						UnityEngine.Cursor.visible = true;
						UnityEngine.Screen.lockCursor = false;
						gameController.GetComponent<StartNewDay>().menuEnabled = true;
					}
				}
			}
		}

		private void FixedUpdate()
		{
			float value = default;
			RaycastHit hit = default;
			GameObject landHardSound2 = default;
			RaycastHit hit2 = default;
			value = 0f;
			if (!playerInBalloon)
			{
				if (playerRestart && !playerCaught)
				{
					playerRestart = false;
				}
				if (tempGravity)
				{
					velocity.y = Time.deltaTime * gravity * Physics.gravity.y + velocity.y;
					PlayerIsGrounded = false;
				}
				if (!playerCaught)
				{
					if (!playerLandHard)
					{
						GetInput(out value);
						Vector3 forward = transform.forward;
						float num = m_Input.y;
						Vector3 right = transform.right;
						float num2 = m_Input.x;
						float num3 = forward.x * num + right.x * num2;
						float num4 = forward.y * num + right.y * num2;
						float num5 = forward.z * num + right.z * num2;
						float num6 = num4;
						float num7 = num3;
						float num8 = num5;
						Physics.SphereCast(transform.position, character.radius, Vector3.down, out hit, character.height * 0.5f, -1, QueryTriggerInteraction.Ignore);
						Vector3 normal = hit.normal;
						if (Mathf.Epsilon <= normal.sqrMagnitude)
						{
							float num9 = num4 * normal.y + num3 * normal.x + num5 * normal.z;
							num8 = num5 - num9 * normal.z / normal.sqrMagnitude;
							num6 = num4 - num9 * normal.y / normal.sqrMagnitude;
							num7 = num3 - num9 * normal.x / normal.sqrMagnitude;
						}
						Vector3 normalized = new Vector3(num7, num6, num8).normalized;
						m_MoveDir.x = normalized.x * value;
						m_MoveDir.z = normalized.z * value;
						MouseLook mouseLook = m_MouseLook;
						if (PlayerPrefs.GetFloat("MouseSens") == 0f)
						{
							mouseLook.XSensitivity = 2f;
							m_MouseLook.YSensitivity = 2f;
						}
						else
						{
							mouseLook.XSensitivity = PlayerPrefs.GetFloat("MouseSens", 0f);
							m_MouseLook.YSensitivity = PlayerPrefs.GetFloat("MouseSens", 0f);
						}
						if (onElevator)
						{
							character.SimpleMove(transform.forward * 0.001f);
							timeInAir = 0f;
						}
					}
					if (!PlayerIsGrounded)
					{
						float num10 = m_MoveDir.y;
						Vector3 gravity2 = Physics.gravity;
						float num11 = m_GravityMultiplier;
						float fixedDeltaTime = Time.fixedDeltaTime;
						float num12 = gravity2.z * num11 * fixedDeltaTime + m_MoveDir.z;
						m_MoveDir = new Vector3(fixedDeltaTime * (gravity2.x * num11) + m_MoveDir.x, gravity2.y * num11 * fixedDeltaTime + num10, num12);
						PlayerIsGrounded = false;
					}
					if (character.isGrounded)
					{
						if (!PlayerIsGrounded)
						{
							m_MoveDir.y = -m_StickToGroundForce;
							PlayerIsGrounded = true;
							PlayerIsFalling = false;
							Vector3 zero = Vector3.zero;
							velocity.x = zero.x;
							velocity.y = zero.y;
							float num13 = timeInAir;
							float num14 = fallHurtBad;
							float num15 = fallHurtBad;
							velocity.z = zero.z;
							if (num15 <= num13 && num13 != num14 && timeInAir < fallDead)
							{
								timeInAir = 0f;
								fallTimerStarted = false;
								forwardSpeed = 0f;
								backwardSpeed = 0f;
								sidestepSpeed = 0f;
								character.enabled = false;
								crouchButtonScript.GetComponent<playerCrawl>().standUp();
								playerLandAnim.GetComponent<Animation>().CrossFade("playerLandBad");
								GameObject footstepScriptHolder2 = footstepScriptHolder;
								playerLandHard = true;
								if (!footstepScriptHolder2.GetComponent<Footsteps>().walkGrus)
								{
									landHardSound2 = landHardSound;
								}
								else
								{
									landHardSound2 = landHardSoundGrus;
								}
								landHardSound2.SetActive(true);
								landSoundPlayed = false;
								resetSwipeToZero = true;
								fallTimerStarted = false;
								timeInAir = 0f;
								velocity = Vector3.zero;
								StartCoroutine(afterPlayerFallHurt());
								FallsoundHolder.GetComponent<playerFallingSound>().playerFallingNot();
							}
							if (fallDead < timeInAir)
							{
								PlayerLandBad();
								FallsoundHolder.GetComponent<playerFallingSound>().playerFallingNot();
							}
							if (0.1f < timeInAir && timeInAir < fallHurtBad)
							{
								if (!playerCrouch)
								{
									footstepScriptHolder.GetComponent<Animation>().Stop("walk");
									footstepScriptHolder.GetComponent<Animation>().CrossFade("playerIdleNY");
									GameObject soundHolder2 = soundHolder;
									forwardSpeed = 6f;
									backwardSpeed = 4f;
									sidestepSpeed = 6f;
									soundHolder2.GetComponent<soundEffects>().playerLandJumpSound();
									landSoundPlayed = false;
								}
								else
								{
									crouchButtonScript.GetComponent<playerCrawl>().standUp();
									footstepScriptHolder.GetComponent<Animation>().Stop("walk");
									footstepScriptHolder.GetComponent<Animation>().CrossFade("playerIdleNY");
									GameObject soundHolder3 = soundHolder;
									forwardSpeed = 6f;
									backwardSpeed = 4f;
									sidestepSpeed = 6f;
									landSoundPlayed = false;
									soundHolder3.GetComponent<soundEffects>().playerLandJumpSound();
								}
								FallsoundHolder.GetComponent<playerFallingSound>().playerFallingNot();
							}
							GameObject fallsoundHolder = FallsoundHolder;
							timeInAir = 0f;
							fallsoundHolder.GetComponent<playerFallingSound>().playerFallingNot();
						}
					}
					else
					{
						PlayerIsGrounded = false;
						if (!onElevator)
						{
							timeInAir = Time.deltaTime + timeInAir;
						}
						if (0.2f < timeInAir && !playerCaught)
						{
							FallsoundHolder.GetComponent<playerFallingSound>().playerFalling();
						}
					}
					if (m_IsWalking)
					{
						if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.up), out hit2, Mathf.Infinity, layerMask))
						{
							if (hit2.distance < hitRoofDistance && playerCrouch)
							{
								if (hit2.transform.gameObject.name != "VallgravWater")
								{
									if (hit2.transform.gameObject.name != "WaterTrigger")
									{
										crouchButton.SetActive(false);
										NotStand = true;
										m_CollisionFlags = character.Move(m_MoveDir * Time.fixedDeltaTime);
										ProgressStepCycle(speed);
										UpdateCameraPosition(speed);
										m_MouseLook.UpdateCursorLock();
										return;
									}
								}
							}
							if (hitRoofDistance < hit2.distance)
							{
								if (playerLandHard)
								{
									m_CollisionFlags = character.Move(m_MoveDir * Time.fixedDeltaTime);
									ProgressStepCycle(speed);
									UpdateCameraPosition(speed);
									m_MouseLook.UpdateCursorLock();
									return;
								}
								if (!playerCrouch)
								{
									if (hit2.transform.gameObject.name != "VallgravWater")
									{
										if (hit2.transform.gameObject.name != "WaterTrigger")
										{
											crouchButton.SetActive(true);
											m_CollisionFlags = character.Move(m_MoveDir * Time.fixedDeltaTime);
											ProgressStepCycle(speed);
											UpdateCameraPosition(speed);
											m_MouseLook.UpdateCursorLock();
											return;
										}
									}
								}
							}
							if (!playerLandHard)
							{
								crouchButton.SetActive(true);
								NotStand = false;
							}
						}
					}
					m_CollisionFlags = character.Move(m_MoveDir * Time.fixedDeltaTime);
					ProgressStepCycle(speed);
					UpdateCameraPosition(speed);
					m_MouseLook.UpdateCursorLock();
					return;
				}
				if (!playerRestart)
				{
					playerRestart = true;
					return;
				}
			}
			else
			{
				m_MoveDir = Vector3.zero;
			}
		}

		private void ProgressStepCycle(float speed)
		{
			float num = default;
			RaycastHit hit = default;
			if (character.velocity.sqrMagnitude <= 0f || (m_Input.x == 0f && m_Input.y == 0f) || playerLandHard)
			{
				footstepScriptHolder.GetComponent<Footsteps>().isWalking = false;
				footstepScriptHolder.GetComponent<Footsteps>().stopwalk();
				m_IsWalking = false;
			}
			else
			{
				float num2 = m_StepCycle;
				Vector3 velocity2 = character.velocity;
				if (!m_IsWalking)
				{
					num = m_RunstepLenghten;
				}
				else
				{
					num = 1f;
				}
				m_StepCycle = (num * speed + velocity2.magnitude) * Time.fixedDeltaTime + num2;
				footstepScriptHolder.GetComponent<Footsteps>().isWalking = true;
				footstepScriptHolder.GetComponent<Footsteps>().walk();
				GameObject footstepScriptHolder2 = footstepScriptHolder;
				if (!playerCrouch)
				{
					footstepScriptHolder2.GetComponent<Footsteps>().playerCrouching = false;
				}
				else
				{
					footstepScriptHolder2.GetComponent<Footsteps>().playerCrouching = true;
				}
				m_IsWalking = true;
				if (PlayerIsGrounded)
				{
					timeInAir = 0f;
				}
			}
			float num3 = m_StepCycle;
			if (m_NextStep < num3)
			{
				m_NextStep = num3 + m_StepInterval;
				if (Physics.Raycast(checkGround.transform.position, new Vector3(0f, -1f, 0f), out hit, 5f))
				{
					if (hit.collider.gameObject.tag == "grus" && !walkingWater)
					{
						footstepScriptHolder.GetComponent<Footsteps>().walkGrus = true;
						footstepScriptHolder.GetComponent<Footsteps>().walkWater = false;
						footstepScriptHolder.GetComponent<Footsteps>().walkConcrete = false;
						GameObject monster2 = monster;
						haveSplashed = false;
						monster2.GetComponent<MoatMonsterControls>().huntPlayer = false;
						granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = false;
						granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = false;
						onElevator = false;
					}
					if (hit.collider.gameObject.tag == "floor" && !walkingWater)
					{
						footstepScriptHolder.GetComponent<Footsteps>().walkConcrete = true;
						footstepScriptHolder.GetComponent<Footsteps>().walkWater = false;
						footstepScriptHolder.GetComponent<Footsteps>().walkGrus = false;
						haveSplashed = false;
						onElevator = false;
					}
					if (hit.collider.gameObject.tag == "tak" && !walkingWater)
					{
						footstepScriptHolder.GetComponent<Footsteps>().walkConcrete = true;
						footstepScriptHolder.GetComponent<Footsteps>().walkWater = false;
						footstepScriptHolder.GetComponent<Footsteps>().walkGrus = false;
						haveSplashed = false;
					}
					if (hit.collider.gameObject.tag == "vallgrav")
					{
						monster.GetComponent<MoatMonsterControls>().huntPlayer = true;
						granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = true;
						granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = true;
						footstepScriptHolder.GetComponent<Footsteps>().walkWater = true;
						footstepScriptHolder.GetComponent<Footsteps>().walkConcrete = false;
						footstepScriptHolder.GetComponent<Footsteps>().walkGrus = false;
						if (!haveSplashed)
						{
							GameObject soundHolder2 = soundHolder;
							haveSplashed = true;
							soundHolder2.GetComponent<soundEffects>().landInWater();
						}
					}
					if (hit.collider.gameObject.tag == "mathiss")
					{
						onElevator = true;
					}
				}
			}
		}

		private void UpdateCameraPosition(float speed)
		{
			float num = default;
			float num2 = default;
			LerpControlledBob jumpBob = default;
			float num3 = default;
			float num4 = default;
			if (m_UseHeadBob)
			{
				if (character.velocity.magnitude <= 0f || !character.isGrounded)
				{
					Vector3 localPosition = m_Camera.transform.localPosition;
					num = localPosition.x;
					num2 = localPosition.z;
					jumpBob = m_JumpBob;
					num3 = m_OriginalCameraPosition.y;
				}
				else
				{
					Transform transform2 = m_Camera.transform;
					CurveControlledBob headBob = m_HeadBob;
					Vector3 velocity2 = character.velocity;
					if (!m_IsWalking)
					{
						num4 = m_RunstepLenghten;
					}
					else
					{
						num4 = 1f;
					}
					transform2.localPosition = headBob.DoHeadBob(num4 * speed + velocity2.magnitude);
					Vector3 localPosition2 = m_Camera.transform.localPosition;
					num = localPosition2.x;
					num2 = localPosition2.z;
					num3 = m_Camera.transform.localPosition.y;
					jumpBob = m_JumpBob;
				}
				m_Camera.transform.localPosition = new Vector3(num, num3 - jumpBob.Offset(), num2);
				return;
			}
		}

		private void GetInput(out float speed)
		{
			float horizontal = CrossPlatformInputManager.GetAxis("Horizontal");
			float vertical = CrossPlatformInputManager.GetAxis("Vertical");
			bool wasWalking = m_IsWalking;
			m_IsWalking = !Input.GetKey(KeyCode.RightShift);
			speed = m_IsWalking ? forwardSpeed : m_RunSpeed;
			m_Input = new Vector2(horizontal, vertical);
			if (m_Input.sqrMagnitude > 1f)
			{
				m_Input.Normalize();
			}
			if (m_IsWalking != wasWalking && m_UseFovKick && character.velocity.sqrMagnitude > 0f)
			{
				StopAllCoroutines();
				StartCoroutine(m_IsWalking ? m_FovKick.FOVKickDown() : m_FovKick.FOVKickUp());
			}
		}

		public void RotateView()
		{
			if (!gameController.GetComponent<StartNewDay>().menuEnabled && !playerCaught && !playerLandHard && !SeeSlendrina)
			{
				transform.localEulerAngles = new Vector3(0f, transform.localEulerAngles.y, 0f);
				m_MouseLook.Init(transform, m_Camera.transform);
				m_MouseLook.LookRotation(transform, m_Camera.transform);
			}
		}

		public virtual IEnumerator playerFalling()
		{
			if (!PlayerIsFalling)
			{
				PlayerIsFalling = true;
				yield return new WaitForSeconds(0.2f);
			}
		}

		public virtual IEnumerator afterPlayerFallHurt()
		{
			yield return new WaitForSeconds(3.51f);
			if (!playerCaught)
			{
				resetPlayerMovement();
				playerLandHard = false;
				resetSwipeToZero = false;
				character.enabled = true;
				forwardSpeed = 6f;
				backwardSpeed = 4f;
				sidestepSpeed = 6f;
				landHardSound.SetActive(false);
				landHardSoundGrus.SetActive(false);
			}
		}

		public void PlayerLandBad()
		{
			fadeUpDownGrannyHunt fadeUpDownGrannyHunt = default;
			playerCaught = true;
			if (!ragdollIsHere)
			{
				Transform playerRagdoll2 = playerRagdoll;
				ragdollIsHere = true;
				UnityEngine.Object.Instantiate(playerRagdoll2, transform.position, transform.rotation);
			}
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				huntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeUpDownGrannyHunt = huntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>();
			}
			else
			{
				huntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				fadeUpDownGrannyHunt = huntMusicHolder.GetComponent<fadeUpDownGrannyHunt>();
			}
			fadeUpDownGrannyHunt.grandpaHunting = false;
			mainCam.SetActive(false);
			Player.GetComponent<playerCaught>().playerFallDead = true;
		}

		public void PlayerGetsCaught()
		{
			FallsoundHolder.SetActive(false);
			playerCaught = true;
			if (!ragdollIsHere)
			{
				Transform playerRagdoll2 = playerRagdoll;
				ragdollIsHere = true;
				UnityEngine.Object.Instantiate(playerRagdoll2, transform.position, transform.rotation);
			}
			mainCam.SetActive(false);
			playerInBalloon = false;
		}

		public void resetPlayerMovement()
		{
			fallTimerStarted = false;
			timeInAir = 0f;
			velocity = Vector3.zero;
		}

		public void resetMouse()
		{
			m_MouseLook.Init(transform, m_Camera.transform);
		}

		public void disableMouse()
		{
			MouseLook mouseLook = m_MouseLook;
			SeeSlendrina = true;
			mouseLook.Init(transform, m_Camera.transform);
		}

		public void enableMouse()
		{
			SeeSlendrina = false;
			mainCam.transform.localEulerAngles = new Vector3(mainCam.transform.localEulerAngles.x, 0f, 0f);
		}

		public void slendrinaAttack()
		{
			character.SimpleMove(Vector3.zero);
		}

		public virtual void playerCaughtSound()
		{
			GetComponent<AudioSource>().PlayOneShot(PCaught);
		}

		public virtual void playerGetHit()
		{
			GetComponent<AudioSource>().PlayOneShot(playerHit);
		}

		public virtual void stopWalkSound()
		{
			footstepScriptHolder.GetComponent<Animation>().Stop("walk");
			footstepScriptHolder.GetComponent<Animation>().CrossFade("playerIdleNY");
		}

		public FPSControllerNEW()
		{
			m_HeadBob = new CurveControlledBob();
			m_JumpBob = new LerpControlledBob();
			m_FovKick = new FOVKick();
			gravity = 20f;
			m_MoveDir = Vector3.zero;
		}
	}
}
