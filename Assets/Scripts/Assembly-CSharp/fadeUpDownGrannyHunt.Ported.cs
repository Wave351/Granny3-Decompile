// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class fadeUpDownGrannyHunt
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		GameObject jumpscareSoundNightmare = default;
		GameObject jumpscareSoundNightmare2 = default;
		GameObject jumpscareSoundNightmare3 = default;
		GameObject jumpscareSoundNightmare4 = default;
		GameObject jumpscareSoundNightmare5 = default;
		GameObject jumpscareSoundNightmare6 = default;
		if (playerCaught)
		{
			musicOn = false;
			GameObject musicHolder2 = musicHolder;
			if (!grannySmackPlayer)
			{
				musicHolder2.GetComponent<fadeIngameMusic>().fadeDown = false;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = false;
				musicHolder.GetComponent<fadeIngameMusic>().fadeUp = true;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = true;
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.05f;
				if (GetComponent<AudioSource>().volume != 0f)
				{
					return;
				}
				startFade = false;
				GetComponent<AudioSource>().volume = 0f;
				jumpscarePlayed = false;
				GetComponent<AudioSource>().Stop();
				playerCaught = false;
				return;
			}
			musicHolder2.GetComponent<fadeIngameMusic>().fadeDown = false;
			musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = false;
			musicHolder.GetComponent<fadeIngameMusic>().fadeUp = true;
			musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = true;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.2f;
			if (GetComponent<AudioSource>().volume != 0f)
			{
				return;
			}
			startFade = false;
			GetComponent<AudioSource>().volume = 0f;
			jumpscarePlayed = false;
			GetComponent<AudioSource>().Stop();
			playerCaught = false;
			grannySmackPlayer = false;
			return;
		}
		if (!grannyHunting)
		{
			if (!grandpaHunting)
			{
				if (startFade)
				{
					return;
				}
				GameObject musicHolder3 = musicHolder;
				startMusic = false;
				musicHolder3.GetComponent<fadeIngameMusic>().fadeUp = true;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = true;
				musicHolder.GetComponent<fadeIngameMusic>().fadeDown = false;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = false;
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.12f;
				if (GetComponent<AudioSource>().volume != 0f)
				{
					return;
				}
				startFade = true;
				GetComponent<AudioSource>().volume = 0f;
				jumpscarePlayed = false;
				GetComponent<AudioSource>().Stop();
				playerCaught = false;
				grannyDead = false;
				return;
			}
			if (grannyHunting)
			{
				if (grandpaHunting)
				{
					if (!startFade)
					{
						return;
					}
					musicHolder.GetComponent<fadeIngameMusic>().fadeUp = false;
					musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = false;
					musicHolder.GetComponent<fadeIngameMusic>().fadeDown = true;
					musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = true;
					GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
					if (0.7f <= GetComponent<AudioSource>().volume)
					{
						startFade = false;
						GetComponent<AudioSource>().volume = 0.7f;
					}
					if (!startMusic)
					{
						startMusic = true;
						GetComponent<AudioSource>().Play();
					}
					if (jumpscarePlayed)
					{
						return;
					}
					jumpscarePlayed = true;
					if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
					{
						jumpscareSoundNightmare = JumpscareSoundNightmare;
					}
					else
					{
						jumpscareSoundNightmare = JumpscareSound;
					}
					jumpscareSoundNightmare.SetActive(true);
					return;
				}
				if (grannyHunting)
				{
					if (!grandpaHunting)
					{
						if (!startFade)
						{
							return;
						}
						musicHolder.GetComponent<fadeIngameMusic>().fadeUp = false;
						musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = false;
						musicHolder.GetComponent<fadeIngameMusic>().fadeDown = true;
						musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = true;
						GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
						if (0.7f <= GetComponent<AudioSource>().volume)
						{
							startFade = false;
							GetComponent<AudioSource>().volume = 0.7f;
						}
						if (!startMusic)
						{
							startMusic = true;
							GetComponent<AudioSource>().Play();
						}
						if (jumpscarePlayed)
						{
							return;
						}
						jumpscarePlayed = true;
						if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
						{
							jumpscareSoundNightmare2 = JumpscareSoundNightmare;
						}
						else
						{
							jumpscareSoundNightmare2 = JumpscareSound;
						}
						jumpscareSoundNightmare2.SetActive(true);
						return;
					}
					if (grannyHunting)
					{
						return;
					}
				}
				if (!grandpaHunting)
				{
					return;
				}
				if (!startFade)
				{
					return;
				}
				musicHolder.GetComponent<fadeIngameMusic>().fadeUp = false;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = false;
				musicHolder.GetComponent<fadeIngameMusic>().fadeDown = true;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = true;
				GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
				if (0.7f <= GetComponent<AudioSource>().volume)
				{
					startFade = false;
					GetComponent<AudioSource>().volume = 0.7f;
				}
				if (!startMusic)
				{
					startMusic = true;
					GetComponent<AudioSource>().Play();
				}
				if (jumpscarePlayed)
				{
					return;
				}
				jumpscarePlayed = true;
				if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
				{
					jumpscareSoundNightmare3 = JumpscareSoundNightmare;
				}
				else
				{
					jumpscareSoundNightmare3 = JumpscareSound;
				}
				jumpscareSoundNightmare3.SetActive(true);
				return;
			}
		}
		else
		{
			if (grandpaHunting)
			{
				if (!startFade)
				{
					return;
				}
				musicHolder.GetComponent<fadeIngameMusic>().fadeUp = false;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = false;
				musicHolder.GetComponent<fadeIngameMusic>().fadeDown = true;
				musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = true;
				GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
				if (0.7f <= GetComponent<AudioSource>().volume)
				{
					startFade = false;
					GetComponent<AudioSource>().volume = 0.7f;
				}
				if (!startMusic)
				{
					startMusic = true;
					GetComponent<AudioSource>().Play();
				}
				if (jumpscarePlayed)
				{
					return;
				}
				jumpscarePlayed = true;
				if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
				{
					jumpscareSoundNightmare4 = JumpscareSoundNightmare;
				}
				else
				{
					jumpscareSoundNightmare4 = JumpscareSound;
				}
				jumpscareSoundNightmare4.SetActive(true);
				return;
			}
			if (grannyHunting)
			{
				if (!grandpaHunting)
				{
					if (!startFade)
					{
						return;
					}
					musicHolder.GetComponent<fadeIngameMusic>().fadeUp = false;
					musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = false;
					musicHolder.GetComponent<fadeIngameMusic>().fadeDown = true;
					musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = true;
					GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
					if (0.7f <= GetComponent<AudioSource>().volume)
					{
						startFade = false;
						GetComponent<AudioSource>().volume = 0.7f;
					}
					if (!startMusic)
					{
						startMusic = true;
						GetComponent<AudioSource>().Play();
					}
					if (jumpscarePlayed)
					{
						return;
					}
					jumpscarePlayed = true;
					if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
					{
						jumpscareSoundNightmare5 = JumpscareSoundNightmare;
					}
					else
					{
						jumpscareSoundNightmare5 = JumpscareSound;
					}
					jumpscareSoundNightmare5.SetActive(true);
					return;
				}
				if (grannyHunting)
				{
					return;
				}
			}
		}
		if (!grandpaHunting)
		{
			return;
		}
		if (!startFade)
		{
			return;
		}
		musicHolder.GetComponent<fadeIngameMusic>().fadeUp = false;
		musicHolderNM.GetComponent<fadeIngameMusic>().fadeUp = false;
		musicHolder.GetComponent<fadeIngameMusic>().fadeDown = true;
		musicHolderNM.GetComponent<fadeIngameMusic>().fadeDown = true;
		GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
		if (0.7f <= GetComponent<AudioSource>().volume)
		{
			startFade = false;
			GetComponent<AudioSource>().volume = 0.7f;
		}
		if (!startMusic)
		{
			startMusic = true;
			GetComponent<AudioSource>().Play();
		}
		if (jumpscarePlayed)
		{
			return;
		}
		jumpscarePlayed = true;
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			jumpscareSoundNightmare6 = JumpscareSoundNightmare;
		}
		else
		{
			jumpscareSoundNightmare6 = JumpscareSound;
		}
		jumpscareSoundNightmare6.SetActive(true);
	}
}
