// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class balkLockWeight
{
	private void Update()
	{
		if (!WeightInPlace)
		{
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(wnipX, wnipY, wnipZ), Time.deltaTime * speedDown);
			balkCollider.SetActive(true);
			return;
		}
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(wipX, wipY, wipZ), Time.deltaTime * speedUp);
		balkCollider.SetActive(false);
	}
}
