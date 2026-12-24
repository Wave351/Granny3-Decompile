// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class dynamiteTimer
{
	private void Start()
	{
		currentTime = startTime;
		updateTime = true;
	}

	private void Update()
	{
		if (updateTime)
		{
			float num = currentTime - Time.deltaTime;
			currentTime = num;
			if (num < 5f && 4f < num && !noPip)
			{
				noPip = true;
				GetComponent<AudioSource>().PlayOneShot(pipLjud);
			}
			if (currentTime < 4f && 3f < currentTime && noPip)
			{
				noPip = false;
				GetComponent<AudioSource>().PlayOneShot(pipLjud);
			}
			if (currentTime < 3f && 2f < currentTime && !noPip)
			{
				noPip = true;
				GetComponent<AudioSource>().PlayOneShot(pipLjud);
			}
			if (currentTime < 2f && 1f < currentTime && noPip)
			{
				noPip = false;
				GetComponent<AudioSource>().PlayOneShot(pipLjud);
			}
			if (currentTime <= 1f)
			{
				Dynamite.SetActive(false);
				Explosion.SetActive(true);
				gameObject.tag = "Untagged";
				updateTime = false;
				currentTime = 0f;
				if (!noPip)
				{
					noPip = true;
					GetComponent<AudioSource>().PlayOneShot(pipLjud);
				}
			}
			Text countdownText2 = countdownText;
			string string2 = ((int)currentTime).ToString();
			string text = "";
			if (string2 != null)
			{
				text = string2;
			}
			countdownText2.text = text;
		}
	}

	public dynamiteTimer()
	{
		startTime = 5f;
	}
}
