// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

namespace UnityStandardAssets.SceneUtils
{
	public partial class SlowMoButton
	{
		private void Start()
		{
			m_SlowMo = false;
		}

		private void OnDestroy()
		{
			Time.timeScale = 1f;
		}

		public void ChangeSpeed()
		{
			m_SlowMo = !m_SlowMo;
			Image image = button.targetGraphic as Image;
			if (image != null)
			{
				image.sprite = m_SlowMo ? SlowSpeedTex : FullSpeedTex;
			}
			button.targetGraphic = image;
			Time.timeScale = m_SlowMo ? slowSpeed : fullSpeed;
		}

		public SlowMoButton()
		{
			fullSpeed = 1f;
			slowSpeed = 0.3f;
		}
	}
}
