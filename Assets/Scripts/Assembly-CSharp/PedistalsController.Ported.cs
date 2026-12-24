// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class PedistalsController
{
	private void Update()
	{
		Transform transform2 = default;
		Transform transform3 = default;
		Vector3 localPosition = default;
		float deltaTime = default;
		Transform transform4 = default;
		Vector3 localPosition2 = default;
		Vector3 up = default;
		float deltaTime2 = default;
		Transform transform5 = default;
		Transform transform6 = default;
		Vector3 up2 = default;
		float num = default;
		float num2 = default;
		float num3 = default;
		Vector3 up3 = default;
		float deltaTime3 = default;
		snurr = snurrSkiva.transform.localEulerAngles.z;
		if (!vas1InPlace)
		{
			goto LAB_10248ca1;
		}
		else
		{
			if (!vas1Water)
			{
				if (!vas1InPlace)
				{
					goto LAB_10248ca1;
				}
			}
			else
			{
				if (!pedistal1OK)
				{
					transform2 = pedistal1.transform;
					transform2.localPosition = -Vector3.up * 0.03f * Time.deltaTime + transform2.localPosition;
					ped1_Sound.SetActive(true);
					if (pedistal1.transform.localPosition.y <= -1.5f)
					{
						pedistal1OK = true;
						snurrSkiva1Snurra = true;
						goto LAB_10248eab;
					}
					goto LAB_10248eab_e9;
				}
				goto LAB_10248eab_e10;
			}
			goto LAB_10248eab_e11;
		}
	LAB_10248eab:;
		ped1_Sound.SetActive(false);
	LAB_10248eab_e9:;
	LAB_10248eab_e10:;
	LAB_10248eab_e11:;
		goto LAB_10248ca1_e8;
	LAB_10248ca1:;
		if (vas1Water || (!vas1InPlace && !vas1Water))
		{
			if (pedistal1.transform.localPosition.y < -1.4f)
			{
				pedistal1OK = false;
				ped1_Sound.SetActive(true);
				transform3 = pedistal1.transform;
				localPosition = transform3.localPosition;
				deltaTime = Time.deltaTime;
				transform3.localPosition = new Vector3(deltaTime * (Vector3.up.x * 0.03f) + localPosition.x, Vector3.up.y * 0.03f * deltaTime + localPosition.y, Vector3.up.z * 0.03f * deltaTime + localPosition.z);
				if (-1.4f <= pedistal1.transform.localPosition.y)
				{
					pedistal1.transform.localPosition = new Vector3(4.212574f, -1.4f, 6.308773f);
					snurrSkiva1Snurra = false;
					goto LAB_10248eab;
				}
			}
		}
	LAB_10248ca1_e8:;
		if (!vas2InPlace)
		{
			goto LAB_10249043;
		}
		else
		{
			if (!vas2Water)
			{
				if (!vas2InPlace)
				{
					goto LAB_10249043;
				}
			}
			else
			{
				if (!pedistal2OK)
				{
					ped2_Sound.SetActive(true);
					transform4 = pedistal2.transform;
					localPosition2 = transform4.localPosition;
					up = Vector3.up;
					deltaTime2 = Time.deltaTime;
					transform4.localPosition = new Vector3(deltaTime2 * (-up.x * 0.03f) + localPosition2.x, deltaTime2 * (-up.y * 0.03f) + localPosition2.y, -up.z * 0.03f * deltaTime2 + localPosition2.z);
					if (pedistal2.transform.localPosition.y <= -1.5f)
					{
						pedistal2OK = true;
						snurrSkiva2Snurra = true;
						goto LAB_1024924c;
					}
					goto LAB_1024924c_e14;
				}
				goto LAB_1024924c_e15;
			}
			goto LAB_1024924c_e16;
		}
	LAB_1024924c:;
		ped2_Sound.SetActive(false);
	LAB_1024924c_e14:;
	LAB_1024924c_e15:;
	LAB_1024924c_e16:;
		goto LAB_10249043_e13;
	LAB_10249043:;
		if (vas2Water || (!vas2InPlace && !vas2Water))
		{
			if (pedistal2.transform.localPosition.y < -1.4f)
			{
				pedistal2OK = false;
				ped2_Sound.SetActive(true);
				transform5 = pedistal2.transform;
				transform5.localPosition = Vector3.up * 0.03f * Time.deltaTime + transform5.localPosition;
				if (-1.4f <= pedistal2.transform.localPosition.y)
				{
					pedistal2.transform.localPosition = new Vector3(3.416454f, -1.4f, 6.308773f);
					snurrSkiva2Snurra = false;
					goto LAB_1024924c;
				}
			}
		}
	LAB_10249043_e13:;
		if (!snurrSkiva1Snurra)
		{
			if (!snurrSkiva2Snurra)
			{
				if (snurrSkiva1Snurra || snurr <= 2f)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
				snurrskiva_Sound.SetActive(true);
				return;
			}
			if (snurrSkiva1Snurra)
			{
				if (snurrSkiva2Snurra)
				{
					if (!snurrSkiva1Snurra)
					{
						if (snurr <= 103f)
						{
							return;
						}
						snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
						snurrskiva_Sound.SetActive(true);
						return;
					}
					if (snurrSkiva2Snurra)
					{
						if (snurrSkiva1Snurra)
						{
							if (snurr <= 0f)
							{
								snurrskiva_Sound.SetActive(false);
								return;
							}
							if (250f <= snurr)
							{
								snurrskiva_Sound.SetActive(false);
								return;
							}
							snurrSkiva.transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
							snurrskiva_Sound.SetActive(true);
							return;
						}
						if (snurrSkiva2Snurra)
						{
							snurrskiva_Sound.SetActive(false);
							return;
						}
					}
				}
				if (snurrSkiva1Snurra || snurr <= 2f)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
				snurrskiva_Sound.SetActive(true);
				return;
			}
			if (snurr <= 0f)
			{
				snurrskiva_Sound.SetActive(false);
				return;
			}
			if (100f <= snurr)
			{
				snurrskiva_Sound.SetActive(false);
				return;
			}
			transform6 = snurrSkiva.transform;
			up2 = Vector3.up;
			num = up2.x;
			num2 = up2.y;
			num3 = up2.z;
		}
		else
		{
			if (!snurrSkiva2Snurra)
			{
				if (snurr <= 0f || 100f <= snurr)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				snurrSkiva.transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
				snurrskiva_Sound.SetActive(true);
				return;
			}
			if (!snurrSkiva1Snurra)
			{
				if (!snurrSkiva2Snurra)
				{
					if (snurrSkiva1Snurra || snurr <= 2f)
					{
						snurrskiva_Sound.SetActive(false);
						return;
					}
					snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
					snurrskiva_Sound.SetActive(true);
					return;
				}
				if (snurrSkiva1Snurra)
				{
					if (snurrSkiva2Snurra)
					{
						if (!snurrSkiva1Snurra)
						{
							if (snurr <= 103f)
							{
								return;
							}
							snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
							snurrskiva_Sound.SetActive(true);
							return;
						}
						if (snurrSkiva2Snurra)
						{
							if (snurrSkiva1Snurra)
							{
								if (snurr <= 0f)
								{
									snurrskiva_Sound.SetActive(false);
									return;
								}
								if (250f <= snurr)
								{
									snurrskiva_Sound.SetActive(false);
									return;
								}
								snurrSkiva.transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
								snurrskiva_Sound.SetActive(true);
								return;
							}
							if (snurrSkiva2Snurra)
							{
								snurrskiva_Sound.SetActive(false);
								return;
							}
						}
					}
					if (snurrSkiva1Snurra || snurr <= 2f)
					{
						snurrskiva_Sound.SetActive(false);
						return;
					}
					snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
					snurrskiva_Sound.SetActive(true);
					return;
				}
				if (snurr <= 0f)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				if (100f <= snurr)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				snurrSkiva.transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
				snurrskiva_Sound.SetActive(true);
				return;
			}
			if (snurrSkiva2Snurra)
			{
				if (snurrSkiva1Snurra)
				{
					if (snurrSkiva2Snurra)
					{
						if (!snurrSkiva1Snurra)
						{
							if (snurr <= 103f)
							{
								return;
							}
							snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
							snurrskiva_Sound.SetActive(true);
							return;
						}
						if (snurrSkiva2Snurra)
						{
							if (snurrSkiva1Snurra)
							{
								if (snurr <= 0f)
								{
									snurrskiva_Sound.SetActive(false);
									return;
								}
								if (250f <= snurr)
								{
									snurrskiva_Sound.SetActive(false);
									return;
								}
								snurrSkiva.transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
								snurrskiva_Sound.SetActive(true);
								return;
							}
							if (snurrSkiva2Snurra)
							{
								snurrskiva_Sound.SetActive(false);
								return;
							}
						}
					}
					if (snurrSkiva1Snurra || snurr <= 2f)
					{
						snurrskiva_Sound.SetActive(false);
						return;
					}
					snurrSkiva.transform.Rotate(-Vector3.up * 50f * Time.deltaTime, Space.World);
					snurrskiva_Sound.SetActive(true);
					return;
				}
				if (snurr <= 0f)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				if (100f <= snurr)
				{
					snurrskiva_Sound.SetActive(false);
					return;
				}
				snurrSkiva.transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
				snurrskiva_Sound.SetActive(true);
				return;
			}
			if (snurr <= 103f)
			{
				return;
			}
			transform6 = snurrSkiva.transform;
			up3 = Vector3.up;
			num = -up3.x;
			num2 = -up3.y;
			num3 = -up3.z;
		}
		deltaTime3 = Time.deltaTime;
		transform6.Rotate(new Vector3(deltaTime3 * (num * 50f), deltaTime3 * (num2 * 50f), deltaTime3 * (num3 * 50f)), Space.World);
		snurrskiva_Sound.SetActive(true);
	}
}
