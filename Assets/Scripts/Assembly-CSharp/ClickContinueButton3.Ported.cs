// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class ClickContinueButton3
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		if (!buttonPressed)
		{
			TipScreen.SetActive(true);
			MissionScreen.SetActive(false);
			ljudHolder.GetComponent<ButtonClicks>().clickButton();
		}
	}
}
