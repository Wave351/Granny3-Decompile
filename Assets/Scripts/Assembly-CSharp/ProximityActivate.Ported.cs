// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ProximityActivate
{
	private void Start()
	{
		Quaternion rotation = transform.rotation;
		originRotation = rotation;
		alpha = (float)((activeState ? 1 : 0) * 2 - 1);
		if (activator == null)
		{
			activator = Camera.main.transform;
		}
		infoIcon.SetActive(infoPanel != null);
	}

	private bool IsTargetNear()
	{
		if ((distanceActivator.position - activator.position).sqrMagnitude < distance * distance)
		{
			if (lookAtActivator != null)
			{
				Vector3 forward = activator.forward;
				Vector3 normalized = (lookAtActivator.position - activator.position).normalized;
				if (0.95f < normalized.y * forward.y + normalized.x * forward.x + normalized.z * forward.z)
				{
					return true;
				}
			}
			Vector3 forward2 = activator.forward;
			Vector3 normalized2 = (target.transform.position - activator.position).normalized;
			if (0.95f < normalized2.y * forward2.y + normalized2.x * forward2.x + normalized2.z * forward2.z)
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		if (!activeState)
		{
			if (IsTargetNear())
			{
				alpha = 1f;
				activeState = true;
			}
		}
		else if (!IsTargetNear())
		{
			alpha = -1f;
			activeState = false;
			enableInfoPanel = false;
		}
		CanvasGroup target2 = target;
		float num7 = Time.deltaTime * alpha + target2.alpha;
		if (num7 < 0f)
		{
			num7 = 0f;
		}
		else if (1f < num7)
		{
			num7 = 1f;
		}
		target2.alpha = num7;
		if (infoPanel != null)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				enableInfoPanel = !enableInfoPanel;
			}
			CanvasGroup infoPanel2 = infoPanel;
			float alpha2 = infoPanel2.alpha;
			if (!enableInfoPanel)
			{
				num = 0f;
			}
			else
			{
				num = alpha;
			}
			if (num < 0f)
			{
				num = 0f;
			}
			else if (1f < num)
			{
				num = 1f;
			}
			float num8 = Time.deltaTime * 10f;
			if (num8 < 0f)
			{
				num2 = 0f;
			}
			else
			{
				num2 = num8;
				if (1f < num8)
				{
					num2 = 1f;
				}
			}
			infoPanel2.alpha = (num - alpha2) * num2 + alpha2;
		}
		if (lookAtCamera)
		{
			if (!activeState)
			{
				num3 = originRotation.x;
				num4 = originRotation.y;
				num5 = originRotation.z;
				num6 = originRotation.w;
			}
			else
			{
				Quaternion quaternion = Quaternion.LookRotation(activator.position - transform.position);
				num3 = quaternion.x;
				num4 = quaternion.y;
				num5 = quaternion.z;
				num6 = quaternion.w;
			}
			targetRotation = new Quaternion(num3, num4, num5, num6);
			transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime);
		}
	}

	public ProximityActivate()
	{
		lookAtCamera = true;
	}
}
