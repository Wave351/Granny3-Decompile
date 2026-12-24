// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class disableScript2
{
	private void OnEnable()
	{
		timer = true;
		time = 0f;
	}

	public virtual void Update()
	{
		if (timer)
		{
			float num = Time.deltaTime + time;
			time = num;
			if (10f <= num)
			{
				gameObject.SetActive(false);
			}
		}
	}
}
