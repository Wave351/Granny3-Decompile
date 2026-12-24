// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class breakGlass
{
	public virtual void glassBreak()
	{
		Subway_BrokenWindow.SetActive(true);
		gameObject.SetActive(false);
	}
}
