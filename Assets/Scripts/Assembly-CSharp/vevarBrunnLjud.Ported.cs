// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class vevarBrunnLjud
{
	public virtual void Start()
	{
		audioSource = GetComponent<AudioSource>();
	}

	public virtual void Update()
	{
		if (!PlayerVevar)
		{
			audioSource.Stop();
			soundPlaying = false;
		}
		else if (!soundPlaying)
		{
			soundPlaying = true;
			audioSource.clip = vevLjud;
			audioSource.Play();
			return;
		}
	}

	public virtual void vevar()
	{
		if (!PlayerVevar)
		{
			PlayerVevar = true;
			GetComponent<AudioSource>().clip = vevLjud;
			GetComponent<AudioSource>().Play();
			return;
		}
	}

	public virtual void vevarInte()
	{
		if (!PlayerVevar)
		{
			return;
		}
		PlayerVevar = false;
		GetComponent<AudioSource>().Stop();
	}
}
