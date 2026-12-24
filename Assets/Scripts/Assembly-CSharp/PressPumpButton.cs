using UnityEngine;
using UnityEngine.EventSystems;

public partial class PressPumpButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public GameObject pumpRayHolder;
}
