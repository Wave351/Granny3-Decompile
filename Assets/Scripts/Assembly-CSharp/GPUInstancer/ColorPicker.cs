using System;
using UnityEngine;

namespace GPUInstancer
{
	public class ColorPicker : MonoBehaviour
	{
		private Color _color;

		private Action<Color> _onValueChange;

		private Action _onValueChangeVoid;

		private Action _update;

		public Color Color
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public void SetOnValueChangeCallback(Action<Color> onValueChange)
		{
		}

		public void SetOnValueChangeCallback(Action onValueChange)
		{
		}

		private static void RGBToHSV(Color color, out float h, out float s, out float v)
		{
			h = default;
			s = default;
			v = default;
		}

		private static bool GetLocalMouse(GameObject go, out Vector2 result)
		{
			result = default;
			return false;
		}

		private static Vector2 GetWidgetSize(GameObject go)
		{
			return default;
		}

		private GameObject GO(string name)
		{
			return null;
		}

		private void Setup(Color inputColor)
		{
		}

		public void SetRandomColor()
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
