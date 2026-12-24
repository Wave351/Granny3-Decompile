// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class NoteChanging
{
	private void Start()
	{
		rend = GetComponent<Renderer>();
		float num = (float)UnityEngine.Random.Range(1, 5);
		RandomNR = num;
		if (num == 1f)
		{
			rend.material.mainTexture = Note1;
			return;
		}
		if (num != 2f)
		{
			if (num != 3f)
			{
				if (num == 4f)
				{
					rend.material.mainTexture = Note4;
				}
				return;
			}
			rend.material.mainTexture = Note3;
			return;
		}
		rend.material.mainTexture = Note2;
	}
}
