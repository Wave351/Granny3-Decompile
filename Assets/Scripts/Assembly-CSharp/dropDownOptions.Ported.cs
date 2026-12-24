// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;

public partial class dropDownOptions
{
	public virtual void Update()
	{
		GameObject granny2 = default;
		bool flag = default;
		GameObject granny3 = default;
		bool flag2 = default;
		GameObject granny4 = default;
		bool flag3 = default;
		GameObject granny5 = default;
		bool flag4 = default;
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			easyDiffToggle.isOn = true;
			ChooseEnemy.SetActive(true);
			GrannyGrampsBothToggle.interactable = true;
		}
		else
		{
			if (PlayerPrefs.GetInt("DifficultyData") == 1)
			{
				normalDiffToggle.isOn = true;
				ChooseEnemy.SetActive(true);
				GrannyGrampsBothToggle.interactable = true;
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 && PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					granny2 = granny;
					flag = true;
				}
				else
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 4)
						{
							granpa.SetActive(false);
							granny.SetActive(true);
							return;
						}
					}
					if (PlayerPrefs.GetInt("grannygrampsboth") != 2 || PlayerPrefs.GetInt("DifficultyData") == 4)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 4)
						{
							return;
						}
						granny.SetActive(false);
						granpa.SetActive(false);
						return;
					}
					granny2 = granny;
					flag = false;
				}
				granny2.SetActive(flag);
				granpa.SetActive(true);
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 2)
			{
				hardDiffToggle.isOn = true;
				ChooseEnemy.SetActive(true);
				GrannyGrampsBothToggle.interactable = true;
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 && PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					granny3 = granny;
					flag2 = true;
				}
				else
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 4)
						{
							granpa.SetActive(false);
							granny.SetActive(true);
							return;
						}
					}
					if (PlayerPrefs.GetInt("grannygrampsboth") != 2 || PlayerPrefs.GetInt("DifficultyData") == 4)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 4)
						{
							return;
						}
						granny.SetActive(false);
						granpa.SetActive(false);
						return;
					}
					granny3 = granny;
					flag2 = false;
				}
				granny3.SetActive(flag2);
				granpa.SetActive(true);
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 3)
			{
				extremeDiffToggle.isOn = true;
				ChooseEnemy.SetActive(true);
				GrannyGrampsBothToggle.value = 0;
				GrannyGrampsBothToggle.interactable = false;
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 && PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					granny4 = granny;
					flag3 = true;
				}
				else
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 4)
						{
							granpa.SetActive(false);
							granny.SetActive(true);
							return;
						}
					}
					if (PlayerPrefs.GetInt("grannygrampsboth") != 2 || PlayerPrefs.GetInt("DifficultyData") == 4)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 4)
						{
							return;
						}
						granny.SetActive(false);
						granpa.SetActive(false);
						return;
					}
					granny4 = granny;
					flag3 = false;
				}
				granny4.SetActive(flag3);
				granpa.SetActive(true);
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				practiceDiffToggle.isOn = true;
				PlayerPrefs.SetInt("grannygrampsboth", 0);
				GrannyGrampsBothToggle.value = 0;
				ChooseEnemy.SetActive(false);
				granny.SetActive(false);
				granpa.SetActive(false);
			}
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0 && PlayerPrefs.GetInt("DifficultyData") != 4)
		{
			granny5 = granny;
			flag4 = true;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					granpa.SetActive(false);
					granny.SetActive(true);
					return;
				}
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2 || PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					return;
				}
				granny.SetActive(false);
				granpa.SetActive(false);
				return;
			}
			granny5 = granny;
			flag4 = false;
		}
		granny5.SetActive(flag4);
		granpa.SetActive(true);
	}

	public void SetEasyDiff()
	{
		GameObject granny2 = default;
		bool flag = default;
		if (easyModeOn)
		{
			return;
		}
		easyModeOn = true;
		normalModeOn = false;
		hardModeOn = false;
		extremeModeOn = false;
		practiseModeOn = false;
		PlayerPrefs.SetInt("DifficultyData", 0);
		easyDiffToggle.isOn = true;
		easyDiffToggle.interactable = false;
		normalDiffToggle.interactable = true;
		hardDiffToggle.interactable = true;
		extremeDiffToggle.interactable = true;
		practiceDiffToggle.interactable = true;
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			granny2 = granny;
			flag = true;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				granpa.SetActive(false);
				granny.SetActive(true);
				return;
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
				return;
			}
			granny2 = granny;
			flag = false;
		}
		granny2.SetActive(flag);
		granpa.SetActive(true);
	}

	public void SetNormalDiff()
	{
		GameObject granny2 = default;
		bool flag = default;
		if (normalModeOn)
		{
			return;
		}
		easyModeOn = false;
		normalModeOn = true;
		hardModeOn = false;
		extremeModeOn = false;
		practiseModeOn = false;
		PlayerPrefs.SetInt("DifficultyData", 1);
		normalDiffToggle.isOn = true;
		normalDiffToggle.interactable = false;
		easyDiffToggle.interactable = true;
		hardDiffToggle.interactable = true;
		extremeDiffToggle.interactable = true;
		practiceDiffToggle.interactable = true;
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			granny2 = granny;
			flag = true;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				granpa.SetActive(false);
				granny.SetActive(true);
				return;
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
				return;
			}
			granny2 = granny;
			flag = false;
		}
		granny2.SetActive(flag);
		granpa.SetActive(true);
	}

	public void SetHardDiff()
	{
		if (!hardModeOn)
		{
			easyModeOn = false;
			normalModeOn = false;
			hardModeOn = true;
			extremeModeOn = false;
			practiseModeOn = false;
			PlayerPrefs.SetInt("DifficultyData", 2);
			hardDiffToggle.isOn = true;
			hardDiffToggle.interactable = false;
			normalDiffToggle.interactable = true;
			easyDiffToggle.interactable = true;
			extremeDiffToggle.interactable = true;
			practiceDiffToggle.interactable = true;
			granny.SetActive(true);
			granpa.SetActive(true);
		}
	}

	public void SetExtremeDiff()
	{
		if (!extremeModeOn)
		{
			easyModeOn = false;
			normalModeOn = false;
			hardModeOn = false;
			extremeModeOn = true;
			practiseModeOn = false;
			PlayerPrefs.SetInt("DifficultyData", 3);
			extremeDiffToggle.isOn = true;
			extremeDiffToggle.interactable = false;
			normalDiffToggle.interactable = true;
			hardDiffToggle.interactable = true;
			easyDiffToggle.interactable = true;
			practiceDiffToggle.interactable = true;
			granny.SetActive(true);
			granpa.SetActive(true);
		}
	}

	public void SetPracticeDiff()
	{
		if (!practiseModeOn)
		{
			easyModeOn = false;
			normalModeOn = false;
			hardModeOn = false;
			extremeModeOn = false;
			practiseModeOn = true;
			PlayerPrefs.SetInt("DifficultyData", 4);
			practiceDiffToggle.isOn = true;
			practiceDiffToggle.interactable = false;
			normalDiffToggle.interactable = true;
			hardDiffToggle.interactable = true;
			extremeDiffToggle.interactable = true;
			easyDiffToggle.interactable = true;
			granny.SetActive(false);
			granpa.SetActive(false);
			shotgunSound.SetActive(false);
		}
	}
}
