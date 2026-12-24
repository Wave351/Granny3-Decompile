// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class AreYouSureYes
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		savedValue.GetComponent<saveSensitivityData>().SaveData();
		gameController.GetComponent<FetchAds>().playAds();
	}
}
