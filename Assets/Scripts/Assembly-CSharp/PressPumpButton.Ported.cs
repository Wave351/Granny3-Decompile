// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.EventSystems;

public partial class PressPumpButton
{
	public void OnPointerDown(PointerEventData eventData)
	{
		pumpRayHolder.GetComponent<PumpControl>().playerHoldButton = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		pumpRayHolder.GetComponent<PumpControl>().playerHoldButton = false;
	}
}
