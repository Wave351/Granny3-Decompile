// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class HeliHitGrannyGrandpa
{
	public virtual void OnTriggerEnter(Collider other)
	{
		Transform grandpaRagdoll2 = default;
		float num = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		float num7 = default;
		if (other.gameObject.name == "HeliFront")
		{
			if (PlayerPrefs.GetInt("DiffData") != 4)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
				{
					Granny.SetActive(false);
					UnityEngine.Object.Instantiate(grannyRagdoll, GrannyPos.transform.position, GrannyPos.transform.rotation);
					return;
				}
				if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
				{
					Grandpa.SetActive(false);
					grandpaRagdoll2 = grandpaRagdoll;
					Vector3 position = GrandpaPos.transform.position;
					num = position.x;
					num2 = position.y;
					num3 = position.z;
					Quaternion rotation = GrandpaPos.transform.rotation;
					num4 = rotation.x;
					num5 = rotation.y;
					num6 = rotation.z;
					num7 = rotation.w;
				}
				else
				{
					Granny.SetActive(false);
					UnityEngine.Object.Instantiate(grannyRagdoll, GrannyPos.transform.position, GrannyPos.transform.rotation);
					Grandpa.SetActive(false);
					grandpaRagdoll2 = grandpaRagdoll;
					Vector3 position2 = GrandpaPos.transform.position;
					num = position2.x;
					num2 = position2.y;
					num3 = position2.z;
					Quaternion rotation2 = GrandpaPos.transform.rotation;
					num4 = rotation2.x;
					num5 = rotation2.y;
					num6 = rotation2.z;
					num7 = rotation2.w;
				}
				UnityEngine.Object.Instantiate(grandpaRagdoll2, new Vector3(num, num2, num3), new Quaternion(num4, num5, num6, num7));
			}
		}
	}
}
