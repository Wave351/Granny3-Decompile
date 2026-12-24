// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

namespace FrustumCullingSpace
{
	public partial class FrustumCullingObject
	{
		private void Awake()
		{
			if (autoCatchCamera)
			{
				mainCam = Camera.main;
			}
		}

		private void LateUpdate()
		{
			bool flag = default;
			bool turnedOff2 = default;
			int n = frames + 1;
			frames = n;
			if (distanceCull)
			{
				distanceFrames += 1;
			}
			if (n < 4 || distanceCullOnly)
			{
				if (5 < distanceFrames)
				{
					distanceFrames = 0;
					distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
					if (distanceCullOnly)
					{
						if (distanceOk)
						{
							mainObject.SetActive(true);
							turnedOff = false;
							return;
						}
						mainObject.SetActive(false);
						turnedOff = true;
					}
				}
				return;
			}
			frames = 0;
			gameObject.transform.position = mainObject.transform.position;
			gameObject.transform.rotation = mainObject.transform.rotation;
			if (mainCam == null)
			{
				UnityEngine.Debug.LogWarning("No game camera set");
				if (5 < distanceFrames)
				{
					distanceFrames = 0;
					distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
					if (distanceCullOnly)
					{
						if (distanceOk)
						{
							mainObject.SetActive(true);
							turnedOff = false;
							return;
						}
						mainObject.SetActive(false);
						turnedOff = true;
					}
				}
				return;
			}
			Vector3 vector3 = mainCam.WorldToViewportPoint(transform.position);
			if (vector3.z <= 0f || vector3.x <= cameraLeftPad || cameraRightPad <= vector3.x || vector3.y <= cameraTopPad)
			{
				flag = false;
			}
			else
			{
				flag = vector3.y < cameraBottomPad;
			}
			if (!distanceCull)
			{
				turnedOff2 = turnedOff;
				if (flag)
				{
					if (turnedOff2)
					{
						EnableObject();
					}
					if (5 < distanceFrames)
					{
						distanceFrames = 0;
						distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
						if (distanceCullOnly)
						{
							if (distanceOk)
							{
								mainObject.SetActive(true);
								turnedOff = false;
								return;
							}
							mainObject.SetActive(false);
							turnedOff = true;
						}
					}
					return;
				}
			}
			else if (!prioritizeDistance)
			{
				turnedOff2 = turnedOff;
				if (flag)
				{
					if (!turnedOff2)
					{
						if (5 < distanceFrames)
						{
							distanceFrames = 0;
							distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
							if (distanceCullOnly)
							{
								if (distanceOk)
								{
									mainObject.SetActive(true);
									turnedOff = false;
									return;
								}
								mainObject.SetActive(false);
								turnedOff = true;
							}
						}
						return;
					}
					if (distanceOk)
					{
						EnableObject();
					}
					if (5 < distanceFrames)
					{
						distanceFrames = 0;
						distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
						if (distanceCullOnly)
						{
							if (distanceOk)
							{
								mainObject.SetActive(true);
								turnedOff = false;
								return;
							}
							mainObject.SetActive(false);
							turnedOff = true;
						}
					}
					return;
				}
			}
			else
			{
				if (flag && distanceOk)
				{
					if (turnedOff)
					{
						EnableObject();
					}
					if (5 < distanceFrames)
					{
						distanceFrames = 0;
						distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
						if (distanceCullOnly)
						{
							if (distanceOk)
							{
								mainObject.SetActive(true);
								turnedOff = false;
								return;
							}
							mainObject.SetActive(false);
							turnedOff = true;
						}
					}
					return;
				}
				turnedOff2 = turnedOff;
			}
			if (!turnedOff2)
			{
				DisableObject();
			}
			if (5 < distanceFrames)
			{
				distanceFrames = 0;
				distanceOk = (mainCam.transform.position - transform.position).sqrMagnitude < distanceToCull * distanceToCull;
				if (distanceCullOnly)
				{
					if (distanceOk)
					{
						mainObject.SetActive(true);
						turnedOff = false;
						return;
					}
					mainObject.SetActive(false);
					turnedOff = true;
				}
			}
		}

		private void DisableObject()
		{
			mainObject.SetActive(false);
			turnedOff = true;
		}

		private void EnableObject()
		{
			mainObject.SetActive(true);
			turnedOff = false;
		}
	}
}
