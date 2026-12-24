// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class PumpControl
{
	public virtual void Start()
	{
		layerMask = 9;
	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		Transform transform2 = default;
		float num = default;
		Transform transform3 = default;
		float num2 = default;
		GameObject pumpSoundHolder12 = default;
		Transform transform4 = default;
		float num3 = default;
		Transform transform5 = default;
		float num4 = default;
		Transform transform6 = default;
		float num5 = default;
		Transform transform7 = default;
		float num6 = default;
		if (noMoreFill)
		{
			return;
		}
		Vector3 vector3 = Ray.transform.TransformDirection(Vector3.forward);
		if (!playerTaken)
		{
			if (Physics.Raycast(Ray.transform.position, vector3, out hit, 4f, layerMask))
			{
				if (hit.collider.gameObject.name == "ReadyPumpCollider")
				{
					pumpButton.SetActive(true);
					Mittenring.SetActive(true);
					if (!playerHoldButton)
					{
						pumpSoundHolder1.SetActive(false);
						pumpSoundHolder2.SetActive(false);
						return;
					}
					if (pumpHandle.transform.localEulerAngles.y <= 40f)
					{
						if (330f <= pumpHandle.transform.localEulerAngles.y)
						{
							if (!pumpOn)
							{
								transform2 = pumpHandle.transform;
								num = Time.deltaTime * 150f;
							}
							else
							{
								transform2 = pumpHandle.transform;
								num = Time.deltaTime * -150f;
							}
							transform2.Rotate(0f, num, 0f);
							return;
						}
						if (pumpHandle.transform.localEulerAngles.y <= 320f)
						{
							if (!pumpOn)
							{
								transform3 = pumpHandle.transform;
								num2 = Time.deltaTime * 150f;
							}
							else
							{
								transform3 = pumpHandle.transform;
								num2 = Time.deltaTime * -150f;
							}
							transform3.Rotate(0f, num2, 0f);
							return;
						}
						pumpOn = false;
						if (!boxLockOpen)
						{
							Transform transform8 = BoxLock.transform;
							Vector3 localEulerAngles = transform8.localEulerAngles;
							transform8.localEulerAngles = new Vector3(localEulerAngles.x + 0f, localEulerAngles.y + 4f, localEulerAngles.z + 0f);
							AudioSource.PlayClipAtPoint(luckaKnarr, BoxLock.transform.position);
							if (90f < BoxLock.transform.localEulerAngles.y)
							{
								boxLockOpen = true;
							}
						}
						pumpSoundHolder2.SetActive(true);
						pumpSoundHolder12 = pumpSoundHolder1;
					}
					else
					{
						if (50f <= pumpHandle.transform.localEulerAngles.y)
						{
							if (330f <= pumpHandle.transform.localEulerAngles.y)
							{
								if (!pumpOn)
								{
									transform4 = pumpHandle.transform;
									num3 = Time.deltaTime * 150f;
								}
								else
								{
									transform4 = pumpHandle.transform;
									num3 = Time.deltaTime * -150f;
								}
								transform4.Rotate(0f, num3, 0f);
								return;
							}
							if (pumpHandle.transform.localEulerAngles.y <= 320f)
							{
								if (!pumpOn)
								{
									transform5 = pumpHandle.transform;
									num4 = Time.deltaTime * 150f;
								}
								else
								{
									transform5 = pumpHandle.transform;
									num4 = Time.deltaTime * -150f;
								}
								transform5.Rotate(0f, num4, 0f);
								return;
							}
							pumpOn = false;
							if (!boxLockOpen)
							{
								Transform transform9 = BoxLock.transform;
								Vector3 localEulerAngles2 = transform9.localEulerAngles;
								transform9.localEulerAngles = new Vector3(localEulerAngles2.x + 0f, localEulerAngles2.y + 4f, localEulerAngles2.z + 0f);
								AudioSource.PlayClipAtPoint(luckaKnarr, BoxLock.transform.position);
								if (90f < BoxLock.transform.localEulerAngles.y)
								{
									boxLockOpen = true;
								}
							}
							pumpSoundHolder2.SetActive(true);
							pumpSoundHolder1.SetActive(false);
							if (!pumpOn)
							{
								transform6 = pumpHandle.transform;
								num5 = Time.deltaTime * 150f;
							}
							else
							{
								transform6 = pumpHandle.transform;
								num5 = Time.deltaTime * -150f;
							}
							transform6.Rotate(0f, num5, 0f);
							return;
						}
						pumpOn = true;
						pumpSoundHolder1.SetActive(true);
						pumpSoundHolder12 = pumpSoundHolder2;
					}
					pumpSoundHolder12.SetActive(false);
					if (!pumpOn)
					{
						transform7 = pumpHandle.transform;
						num6 = Time.deltaTime * 150f;
					}
					else
					{
						transform7 = pumpHandle.transform;
						num6 = Time.deltaTime * -150f;
					}
					transform7.Rotate(0f, num6, 0f);
					return;
				}
				if (hit.collider.gameObject.tag != "floor")
				{
					if (hit.collider.gameObject.tag != "concrete")
					{
						if (hit.collider.gameObject.tag != "Untagged")
						{
							return;
						}
					}
				}
			}
		}
		pumpButton.SetActive(false);
		playerHoldButton = false;
		pumpSoundHolder1.SetActive(false);
		pumpSoundHolder2.SetActive(false);
		Mittenring.SetActive(false);
	}

	public PumpControl()
	{
		layerMask = 512;
	}
}
