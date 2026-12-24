// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using Steamworks;
using UnityEngine;

public partial class SteamScript
{
	private void Start()
	{
		if (SteamManager.Initialized)
		{
			SteamFriends.GetPersonaName();
		}
	}
}
