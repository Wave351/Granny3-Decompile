// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.PostProcessing;

public partial class playerRatBite
{
	private void Start()
	{
		CC.chromaticAberration.enabled = true;
		CC.vignette.enabled = true;
		SetIntensity(0f, 0f);
	}

	private void Update()
	{
		if (playerIsBitten)
		{
			SetIntensity(1f, 0.6f);
			startFade = false;
			timer += Time.deltaTime;
			if (timer >= 10f)
			{
				playerIsBitten = false;
				startFade = true;
				timer = 0f;
			}
		}
		if (startFade)
		{
			float aberration = CC.chromaticAberration.settings.intensity - Time.deltaTime * 0.2f;
			float vignette = CC.vignette.settings.intensity - Time.deltaTime * 0.1f;
			SetIntensity(aberration, vignette);
			if (vignette <= 0f)
			{
				startFade = false;
				SetIntensity(0f, 0f);
			}
		}
	}

	private void SetIntensity(float aberration, float vignetteAmount)
	{
		ChromaticAberrationModel.Settings a = CC.chromaticAberration.settings;
		a.intensity = aberration;
		CC.chromaticAberration.settings = a;
		VignetteModel.Settings v = CC.vignette.settings;
		v.intensity = vignetteAmount;
		CC.vignette.settings = v;
	}
}
