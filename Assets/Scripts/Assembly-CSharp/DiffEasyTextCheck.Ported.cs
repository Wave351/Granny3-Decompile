// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class DiffEasyTextCheck
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		GameObject diffExtremeText2 = default;
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			diffNormalText.SetActive(false);
			diffEasyText.SetActive(true);
			diffHardText.SetActive(false);
			diffExtremeText2 = diffExtremeText;
		}
		else
		{
			if (PlayerPrefs.GetInt("DifficultyData") == 1)
			{
				diffEasyText.SetActive(false);
				diffHardText.SetActive(false);
				diffNormalText.SetActive(true);
				diffExtremeText.SetActive(false);
				diffPractiseText.SetActive(false);
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 2)
			{
				diffHardText.SetActive(true);
				diffEasyText.SetActive(false);
				diffNormalText.SetActive(false);
				diffExtremeText.SetActive(false);
				diffPractiseText.SetActive(false);
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") != 3)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					return;
				}
				diffPractiseText.SetActive(true);
				diffExtremeText.SetActive(false);
				diffHardText.SetActive(false);
				diffEasyText.SetActive(false);
				diffNormalText.SetActive(false);
				return;
			}
			diffExtremeText.SetActive(true);
			diffHardText.SetActive(false);
			diffEasyText.SetActive(false);
			diffExtremeText2 = diffNormalText;
		}
		diffExtremeText2.SetActive(false);
		diffPractiseText.SetActive(false);
	}
}
