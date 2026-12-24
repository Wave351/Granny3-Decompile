// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class doorSlide
{
	public virtual void Start()
	{
		Vector3 position = gameObject.transform.position;
		gameObject.transform.position = new Vector3(20.60735f, position.y, position.z);
	}

	public virtual void Update()
	{
		float num = default;
		float num2 = default;
		if (!plattaTryck)
		{
			if (maxV)
			{
				if (gameObject.transform.position.x <= 16.31f)
				{
					maxH = true;
					StopSound();
				}
				else if (16.31f < gameObject.transform.position.x)
				{
					if (gameObject.transform.position.x < 20.60735f)
					{
						stopsound = false;
						maxH = false;
					}
				}
				if (gameObject.transform.position.x < 20.60735f)
				{
					if (gameObject.transform.position.x < 20.60735f)
					{
						if (16.31f < gameObject.transform.position.x)
						{
							stopsound = false;
							maxV = false;
						}
					}
					return;
				}
				maxV = true;
				StopSound();
				return;
			}
			num = gameObject.transform.position.x;
			num2 = Time.deltaTime * -3f;
		}
		else
		{
			if (maxH)
			{
				if (gameObject.transform.position.x <= 16.31f)
				{
					maxH = true;
					StopSound();
				}
				else if (16.31f < gameObject.transform.position.x)
				{
					if (gameObject.transform.position.x < 20.60735f)
					{
						stopsound = false;
						maxH = false;
					}
				}
				if (gameObject.transform.position.x < 20.60735f)
				{
					if (gameObject.transform.position.x < 20.60735f)
					{
						if (16.31f < gameObject.transform.position.x)
						{
							stopsound = false;
							maxV = false;
						}
					}
					return;
				}
				maxV = true;
				StopSound();
				return;
			}
			num = gameObject.transform.position.x;
			num2 = Time.deltaTime * 3f;
		}
		Vector3 position = gameObject.transform.position;
		gameObject.transform.position = new Vector3(num - num2, position.y, position.z);
		if (gameObject.transform.position.x <= 16.31f)
		{
			maxH = true;
			StopSound();
		}
		else if (16.31f < gameObject.transform.position.x)
		{
			if (gameObject.transform.position.x < 20.60735f)
			{
				stopsound = false;
				maxH = false;
			}
		}
		if (gameObject.transform.position.x < 20.60735f)
		{
			if (gameObject.transform.position.x < 20.60735f)
			{
				if (16.31f < gameObject.transform.position.x)
				{
					stopsound = false;
					maxV = false;
				}
			}
			return;
		}
		maxV = true;
		StopSound();
	}

	public virtual void StartSound()
	{
		GetComponent<AudioSource>().Play();
		startsound = true;
	}

	public virtual void StopSound()
	{
		if (stopsound)
		{
			return;
		}
		stopsound = true;
		GetComponent<AudioSource>().Stop();
	}
}
