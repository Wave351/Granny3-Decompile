// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class InitDemo_1
{
	private void Awake()
	{
		int n = 0;
		if (0 < PrefabNum)
		{
			do
			{
				float num = UnityEngine.Random.Range(70f, 930f);
				float num2 = PosY;
				float num3 = UnityEngine.Random.Range(70f, 930f);
				GameObject[] prefabs = Prefabs;
				UnityEngine.Object.Instantiate(prefabs[UnityEngine.Random.Range(0, prefabs.Length)], new Vector3(num, num2, num3), Quaternion.identity).transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f));
				n += 1;
			}
			while (n < PrefabNum);
		}
	}

	private void GenerateLevel()
	{
		int n = 0;
		if (0 < PrefabNum)
		{
			do
			{
				float num = UnityEngine.Random.Range(70f, 930f);
				float num2 = PosY;
				float num3 = UnityEngine.Random.Range(70f, 930f);
				GameObject[] prefabs = Prefabs;
				UnityEngine.Object.Instantiate(prefabs[UnityEngine.Random.Range(0, prefabs.Length)], new Vector3(num, num2, num3), Quaternion.identity).transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f));
				n += 1;
			}
			while (n < PrefabNum);
		}
	}
}
