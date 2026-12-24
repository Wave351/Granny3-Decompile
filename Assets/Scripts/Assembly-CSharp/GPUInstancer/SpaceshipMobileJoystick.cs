using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GPUInstancer
{
	public class SpaceshipMobileJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
	{
		[HideInInspector]
		public Vector3 inputDirection;

		private Image joystickBase;

		private Image joystick;

		private Vector2 dragPosition;

		private void Start()
		{
		}

		public virtual void OnDrag(PointerEventData data)
		{
		}

		public virtual void OnPointerDown(PointerEventData data)
		{
		}

		public virtual void OnPointerUp(PointerEventData data)
		{
		}
	}
}
