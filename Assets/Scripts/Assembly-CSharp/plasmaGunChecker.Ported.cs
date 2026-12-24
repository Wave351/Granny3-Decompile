// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class plasmaGunChecker
{
	public virtual void Start()
	{

	}

	private void Update()
	{
		gasCylinder = Mathf.Round(fillGasBar.fillAmount * 100f);
		if (gasCylinder < 0f)
		{
			howManyShot = 0f;
		}
		else
		{
			switch (PlayerPrefs.GetInt("DifficultyData"))
			{
			case 0:
				howManyShot = gasCylinder / 20f;
				break;
			case 1:
			case 4:
				howManyShot = gasCylinder / 30f;
				break;
			case 2:
			case 3:
				howManyShot = gasCylinder / 50f;
				break;
			}
		}
		ammoNumber.text = Mathf.Round(howManyShot).ToString();
	}

	public void FillGas()
	{
		UnityEngine.UI.Image fillGasBar2 = fillGasBar;
		fillGasBar2.fillAmount = Time.deltaTime * 0.1f + fillGasBar2.fillAmount;
		if (100f < fillGasBar.fillAmount)
		{
			fillGasBar.fillAmount = 100f;
		}
	}
}
