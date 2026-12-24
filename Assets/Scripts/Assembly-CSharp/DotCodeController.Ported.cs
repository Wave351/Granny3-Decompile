// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class DotCodeController
{
	private void Start()
	{
		GameObject dot42 = default;
		GameObject dot72 = default;
		GameObject dot73 = default;
		GameObject dot43 = default;
		GameObject dot74 = default;
		GameObject dot75 = default;
		GameObject dot44 = default;
		GameObject dot76 = default;
		GameObject dot77 = default;
		UppDotsCode = (float)UnityEngine.Random.Range(1, 4);
		MittDotsCode = (float)UnityEngine.Random.Range(1, 4);
		NerDotsCode = (float)UnityEngine.Random.Range(1, 4);
		float num = UppDotsCode;
		if (num == 1f)
		{
			dot1.SetActive(true);
		}
		else
		{
			if (num == 2f)
			{
				dot2.SetActive(true);
				float num2 = MittDotsCode;
				if (num2 == 1f)
				{
					dot42 = dot4;
				}
				else if (num2 == 2f)
				{
					dot42 = dot5;
				}
				else
				{
					if (num2 != 3f)
					{
						float num3 = NerDotsCode;
						if (num3 == 1f)
						{
							dot72 = dot7;
						}
						else if (num3 == 2f)
						{
							dot72 = dot8;
						}
						else
						{
							if (num3 != 3f)
							{
								return;
							}
							dot72 = dot9;
						}
						dot72.SetActive(true);
						return;
					}
					dot42 = dot6;
				}
				dot42.SetActive(true);
				float num4 = NerDotsCode;
				if (num4 == 1f)
				{
					dot73 = dot7;
				}
				else if (num4 == 2f)
				{
					dot73 = dot8;
				}
				else
				{
					if (num4 != 3f)
					{
						return;
					}
					dot73 = dot9;
				}
				dot73.SetActive(true);
				return;
			}
			if (num == 3f)
			{
				dot3.SetActive(true);
				float num5 = MittDotsCode;
				if (num5 == 1f)
				{
					dot43 = dot4;
				}
				else if (num5 == 2f)
				{
					dot43 = dot5;
				}
				else
				{
					if (num5 != 3f)
					{
						float num6 = NerDotsCode;
						if (num6 == 1f)
						{
							dot74 = dot7;
						}
						else if (num6 == 2f)
						{
							dot74 = dot8;
						}
						else
						{
							if (num6 != 3f)
							{
								return;
							}
							dot74 = dot9;
						}
						dot74.SetActive(true);
						return;
					}
					dot43 = dot6;
				}
				dot43.SetActive(true);
				float num7 = NerDotsCode;
				if (num7 == 1f)
				{
					dot75 = dot7;
				}
				else if (num7 == 2f)
				{
					dot75 = dot8;
				}
				else
				{
					if (num7 != 3f)
					{
						return;
					}
					dot75 = dot9;
				}
				dot75.SetActive(true);
				return;
			}
		}
		float num8 = MittDotsCode;
		if (num8 == 1f)
		{
			dot44 = dot4;
		}
		else if (num8 == 2f)
		{
			dot44 = dot5;
		}
		else
		{
			if (num8 != 3f)
			{
				float num9 = NerDotsCode;
				if (num9 == 1f)
				{
					dot76 = dot7;
				}
				else if (num9 == 2f)
				{
					dot76 = dot8;
				}
				else
				{
					if (num9 != 3f)
					{
						return;
					}
					dot76 = dot9;
				}
				dot76.SetActive(true);
				return;
			}
			dot44 = dot6;
		}
		dot44.SetActive(true);
		float num10 = NerDotsCode;
		if (num10 == 1f)
		{
			dot77 = dot7;
		}
		else if (num10 == 2f)
		{
			dot77 = dot8;
		}
		else
		{
			if (num10 != 3f)
			{
				return;
			}
			dot77 = dot9;
		}
		dot77.SetActive(true);
	}

	public void checkCode()
	{
		if (Upp1)
		{
			GameObject uppButt1 = UppButt1;
			UppDotsPlayer = 1f;
			Upp2 = false;
			Upp3 = false;
			uppButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			UppButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			UppButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Upp2)
		{
			UppDotsPlayer = 2f;
			Upp1 = false;
			Upp3 = false;
			UppButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			UppButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			UppButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Upp3)
		{
			GameObject uppButt3 = UppButt3;
			UppDotsPlayer = 3f;
			Upp1 = false;
			Upp2 = false;
			uppButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			UppButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			UppButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Mitt1)
		{
			GameObject mittButt1 = MittButt1;
			MittDotsPlayer = 1f;
			Mitt2 = false;
			Mitt3 = false;
			mittButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			MittButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			MittButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Mitt2)
		{
			MittDotsPlayer = 2f;
			Mitt1 = false;
			Mitt3 = false;
			MittButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			MittButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			MittButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Mitt3)
		{
			GameObject mittButt3 = MittButt3;
			MittDotsPlayer = 3f;
			Mitt1 = false;
			Mitt2 = false;
			mittButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			MittButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			MittButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Ner1)
		{
			GameObject nerButt1 = NerButt1;
			NerDotsPlayer = 1f;
			Ner2 = false;
			Ner3 = false;
			nerButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			NerButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			NerButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Ner2)
		{
			NerDotsPlayer = 2f;
			Ner1 = false;
			Ner3 = false;
			NerButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			NerButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			NerButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (Ner3)
		{
			GameObject nerButt3 = NerButt3;
			NerDotsPlayer = 3f;
			Ner1 = false;
			Ner2 = false;
			nerButt3.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
			NerButt2.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
			NerButt1.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		}
		if (UppDotsPlayer == UppDotsCode && MittDotsPlayer == MittDotsCode && NerDotsPlayer == NerDotsCode && !CodeOK)
		{
			CodeOK = true;
			tavla.GetComponent<Animation>().Play("TavlaMove");
			AudioSource.PlayClipAtPoint(tavlaMoveSound, tavla.transform.position);
		}
	}
}
