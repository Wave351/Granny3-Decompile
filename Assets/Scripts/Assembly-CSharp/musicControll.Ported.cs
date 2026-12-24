// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class musicControll
{
	private void Start()
	{
		GameObject nightmareMusicHolder = default;
		bool flag = default;
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				nightmareMusicHolder = NightmareMusicHolder;
			}
			else
			{
				nightmareMusicHolder = musicHolder;
			}
			flag = true;
		}
		else
		{
			musicHolder.SetActive(false);
			nightmareMusicHolder = NightmareMusicHolder;
			flag = false;
		}
		nightmareMusicHolder.SetActive(flag);
		if (PlayerPrefs.GetInt("NightMareOnOff") != 1)
		{
			Rats.SetActive(false);
			return;
		}
		Rats.SetActive(true);
	}
}
