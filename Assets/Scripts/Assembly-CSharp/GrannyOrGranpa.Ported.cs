// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class GrannyOrGranpa
{
	public virtual void Start()
	{
		GameObject granny2 = default;
		bool flag = default;
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			dropdownOptions.value = 0;
			granny2 = granny;
			flag = true;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				dropdownOptions.value = 1;
				granpa.SetActive(false);
				granny.SetActive(true);
				return;
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
				return;
			}
			dropdownOptions.value = 2;
			granny2 = granny;
			flag = false;
		}
		granny2.SetActive(flag);
		granpa.SetActive(true);
	}

	public virtual void PlayWithGrannyGrampsOrBothOptions()
	{
		GameObject granny2 = default;
		bool flag = default;
		Dropdown dropdownOptions2 = dropdownOptions;
		if (dropdownOptions2.value == 0)
		{
			PlayerPrefs.SetInt("grannygrampsboth", 0);
			granny2 = granny;
			flag = true;
		}
		else
		{
			if (dropdownOptions2.value == 1)
			{
				PlayerPrefs.SetInt("grannygrampsboth", 1);
				granpa.SetActive(false);
				granny.SetActive(true);
				shotgunSound.SetActive(false);
				return;
			}
			if (dropdownOptions2.value != 2)
			{
				return;
			}
			PlayerPrefs.SetInt("grannygrampsboth", 2);
			granny2 = granny;
			flag = false;
		}
		granny2.SetActive(flag);
		granpa.SetActive(true);
	}
}
