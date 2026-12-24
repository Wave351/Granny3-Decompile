// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

namespace UnityStandardAssets.SceneUtils
{
	public partial class PlaceTargetWithMouse
	{
		private void Update()
		{
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out RaycastHit hit))
			{
				transform.position = hit.point + hit.normal * surfaceOffset;
				if (setTargetOn != null)
				{
					setTargetOn.SendMessage("SetTarget", transform);
				}
			}
		}

		public PlaceTargetWithMouse()
		{
			surfaceOffset = 1.5f;
		}
	}
}
