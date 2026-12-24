// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public partial class vevaBrunnsVev
{
	public virtual void Start()
	{

	}

	public void OnPointerDown(PointerEventData eventData)
	{
		GameObject brunnsVevScriptHolder2 = brunnsVevScriptHolder;
		isDown = true;
		brunnsVevScriptHolder2.GetComponent<playerVevar>().playerHoldButton = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		GameObject brunnsVevScriptHolder2 = brunnsVevScriptHolder;
		isDown = false;
		brunnsVevScriptHolder2.GetComponent<playerVevar>().playerHoldButton = false;
		brunnsLjud.GetComponent<vevarBrunnLjud>().PlayerVevar = false;
	}
}
