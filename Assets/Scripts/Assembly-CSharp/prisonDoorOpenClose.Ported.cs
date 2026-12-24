// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class prisonDoorOpenClose
{
	public virtual void Start()
	{
		DoorOpen = true;
	}

	public virtual void Update()
	{
		if (sprint1Bort && sprint2Bort)
		{
			if (sprint1Bort && sprint2Bort && !doorFree)
			{
				doorFree = true;
				StartCoroutine(doorLoose());
			}
			return;
		}
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("prisondoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
				DoorOpen = true;
				DoorMoving = true;
				gameObject.tag = "Untagged";
				StartCoroutine(timerDooropen());
			}
			else
			{
				DoorMoving = false;
			}
			if (DoorOpen)
			{
				if (GetComponent<Animation>().IsPlaying("prisondoorClose"))
				{
					GetComponent<AudioSource>().PlayOneShot(doorClose);
					DoorOpen = false;
					DoorMoving = true;
					gameObject.tag = "Untagged";
					StartCoroutine(timerDoorclosed());
				}
				else
				{
					DoorMoving = false;
				}
				if (DoorOpen)
				{
					if (sprint1Bort && sprint2Bort && !doorFree)
					{
						doorFree = true;
						StartCoroutine(doorLoose());
					}
					return;
				}
				if (GetComponent<Animation>().IsPlaying("prisondoorLocked") && !doorLocked)
				{
					doorLocked = true;
					timerDoorlocked();
				}
				if (sprint1Bort && sprint2Bort && !doorFree)
				{
					doorFree = true;
					StartCoroutine(doorLoose());
				}
				return;
			}
		}
		else
		{
			if (GetComponent<Animation>().IsPlaying("prisondoorClose"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorClose);
				DoorOpen = false;
				DoorMoving = true;
				gameObject.tag = "Untagged";
				StartCoroutine(timerDoorclosed());
			}
			else
			{
				DoorMoving = false;
			}
			if (DoorOpen)
			{
				if (sprint1Bort && sprint2Bort && !doorFree)
				{
					doorFree = true;
					StartCoroutine(doorLoose());
				}
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("prisondoorLocked") && !doorLocked)
		{
			doorLocked = true;
			timerDoorlocked();
		}
		if (sprint1Bort && sprint2Bort && !doorFree)
		{
			doorFree = true;
			StartCoroutine(doorLoose());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(1f);
		DoorMoving = false;
		if (GameObject.Find("Sprint1") != null)
		{
			sprint1.tag = "Untagged";
		}
		if (GameObject.Find("Sprint2") != null)
		{
			sprint2.tag = "Untagged";
		}
		if (GameObject.Find("Sparkle1") != null)
		{
			sparcle1.SetActive(false);
		}
		if (GameObject.Find("Sparkle2") != null)
		{
			sparcle2.SetActive(false);
		}
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(1f);
		gameObject.tag = "prisondoorlocked";
		doorTrigger.SetActive(true);
		if (GameObject.Find("Sprint1") != null)
		{
			sprint1.tag = "sprint1";
		}
		if (GameObject.Find("Sprint2") != null)
		{
			sprint2.tag = "sprint2";
		}
		doorLocked = false;
		DoorMoving = false;
		yield return new WaitForSeconds(30f);
		if (gameObject.tag == "prisondoorlocked")
		{
			if (GameObject.Find("Sprint1") != null)
			{
				sparcle1.SetActive(true);
			}
			if (GameObject.Find("Sprint2") != null)
			{
				sparcle2.SetActive(true);
			}
		}
	}

	public virtual void timerDoorlocked()
	{

	}

	public virtual IEnumerator doorLoose()
	{
		galler.GetComponent<Collider>().enabled = true;
		gallerColliders.SetActive(false);
		camSeeTrigger.SetActive(false);
		yield return new WaitForSeconds(2f);
		doorTrigger.SetActive(false);
		GetComponent<Rigidbody>().isKinematic = false;
		GetComponent<MeshCollider>().convex = true;
		gameObject.tag = "Untagged";
		if (GameObject.Find("Kameralampa") != null)
		{
			camSound.GetComponent<camLampBlink>().soundOff = true;
		}
		yield return new WaitForSeconds(15f);
		UnityEngine.Object.Destroy(gameObject);
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (!granny.GetComponent<EnemyAIGranny>().seePlayer)
			{
				if (!granny.GetComponent<EnemyAIGranny>().grannyIsFollow)
				{
					if (!granny.GetComponent<EnemyAIGranny>().grannyHearObject)
					{
						if (!DoorMoving)
						{
							Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
						}
						else if (other.gameObject.tag == "Player")
						{
							Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
							return;
						}
						return;
					}
				}
			}
			if (!doorFree && !doorOpenAgain)
			{
				doorOpenAgain = true;
				GetComponent<Animation>().Play("prisondoorOpen");
				doorTrigger.SetActive(false);
				camSeeTrigger.SetActive(false);
			}
		}
		if (!DoorMoving)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
		}
		else if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
			return;
		}
	}

	public prisonDoorOpenClose()
	{
		DoorOpen = true;
	}
}
