// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class ButtonClicks
{
	public virtual void clickButton()
	{
		AudioSource.PlayClipAtPoint(buttonclick, transform.position, 0.3f);
	}
}
