// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class FadeUIimage
{
	private void OnEnable()
	{
		bloodScreen.CrossFadeAlpha(0f, 1.5f, false);
		player.GetComponent<Animation>().Play("playerHurt");
	}

	private void Update()
	{

	}
}
