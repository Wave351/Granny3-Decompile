// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public partial class SafeLockController
{
	public virtual IEnumerator Start()
	{
		UnityEngine.UI.Image num3Paper = default;
		Sprite texture1Paper = default;
		UnityEngine.UI.Image num3Paper2 = default;
		Sprite texture1Paper2 = default;
		UnityEngine.UI.Image num3Paper3 = default;
		Sprite texture1Paper3 = default;
		UnityEngine.UI.Image num3Paper4 = default;
		Sprite texture1Paper4 = default;
		UnityEngine.UI.Image num3Paper5 = default;
		Sprite texture1Paper5 = default;
		UnityEngine.UI.Image num3Paper6 = default;
		Sprite texture1Paper6 = default;
		UnityEngine.UI.Image num3Paper7 = default;
		Sprite texture1Paper7 = default;
		UnityEngine.UI.Image num3Paper8 = default;
		Sprite texture1Paper8 = default;
		UnityEngine.UI.Image num3Paper9 = default;
		Sprite texture1Paper9 = default;
		UnityEngine.UI.Image num3Paper10 = default;
		Sprite texture1Paper10 = default;
		UnityEngine.UI.Image num3Paper11 = default;
		Sprite texture1Paper11 = default;
		UnityEngine.UI.Image num3Paper12 = default;
		Sprite texture1Paper12 = default;
		UnityEngine.UI.Image num3Paper13 = default;
		Sprite texture1Paper13 = default;
		UnityEngine.UI.Image num3Paper14 = default;
		Sprite texture1Paper14 = default;
		UnityEngine.UI.Image num3Paper15 = default;
		Sprite texture1Paper15 = default;
		UnityEngine.UI.Image num3Paper16 = default;
		Sprite texture1Paper16 = default;
		SafeNumber1 = (float)UnityEngine.Random.Range(1, 5);
		SafeNumber2 = (float)UnityEngine.Random.Range(1, 5);
		SafeNumber3 = (float)UnityEngine.Random.Range(1, 5);
		SafeNumber4 = (float)UnityEngine.Random.Range(1, 5);
		yield return new WaitForSeconds(1.2f);
		float num = SafeNumber1;
		if (num == 1f)
		{
			Num1Paper.sprite = Texture1Paper;
		}
		else
		{
			if (num == 2f)
			{
				Num1Paper.sprite = Texture2Paper;
				float num2 = SafeNumber2;
				if (num2 == 1f)
				{
					Num2Paper.sprite = Texture1Paper;
				}
				else
				{
					if (num2 == 2f)
					{
						Num2Paper.sprite = Texture2Paper;
						float num3 = SafeNumber3;
						if (num3 == 1f)
						{
							num3Paper = Num3Paper;
							texture1Paper = Texture1Paper;
						}
						else if (num3 == 2f)
						{
							num3Paper = Num3Paper;
							texture1Paper = Texture2Paper;
						}
						else if (num3 == 3f)
						{
							num3Paper = Num3Paper;
							texture1Paper = Texture3Paper;
						}
						else
						{
							if (num3 != 4f)
							{
								float num4 = SafeNumber4;
								if (num4 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num4 != 2f)
								{
									if (num4 != 3f)
									{
										if (num4 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper = Num3Paper;
							texture1Paper = Texture4Paper;
						}
						num3Paper.sprite = texture1Paper;
						float num5 = SafeNumber4;
						if (num5 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num5 != 2f)
						{
							if (num5 != 3f)
							{
								if (num5 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					if (num2 == 3f)
					{
						Num2Paper.sprite = Texture3Paper;
						float num6 = SafeNumber3;
						if (num6 == 1f)
						{
							num3Paper2 = Num3Paper;
							texture1Paper2 = Texture1Paper;
						}
						else if (num6 == 2f)
						{
							num3Paper2 = Num3Paper;
							texture1Paper2 = Texture2Paper;
						}
						else if (num6 == 3f)
						{
							num3Paper2 = Num3Paper;
							texture1Paper2 = Texture3Paper;
						}
						else
						{
							if (num6 != 4f)
							{
								float num7 = SafeNumber4;
								if (num7 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num7 != 2f)
								{
									if (num7 != 3f)
									{
										if (num7 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper2 = Num3Paper;
							texture1Paper2 = Texture4Paper;
						}
						num3Paper2.sprite = texture1Paper2;
						float num8 = SafeNumber4;
						if (num8 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num8 != 2f)
						{
							if (num8 != 3f)
							{
								if (num8 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					if (num2 == 4f)
					{
						Num2Paper.sprite = Texture4Paper;
						float num9 = SafeNumber3;
						if (num9 == 1f)
						{
							num3Paper3 = Num3Paper;
							texture1Paper3 = Texture1Paper;
						}
						else if (num9 == 2f)
						{
							num3Paper3 = Num3Paper;
							texture1Paper3 = Texture2Paper;
						}
						else if (num9 == 3f)
						{
							num3Paper3 = Num3Paper;
							texture1Paper3 = Texture3Paper;
						}
						else
						{
							if (num9 != 4f)
							{
								float num10 = SafeNumber4;
								if (num10 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num10 != 2f)
								{
									if (num10 != 3f)
									{
										if (num10 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper3 = Num3Paper;
							texture1Paper3 = Texture4Paper;
						}
						num3Paper3.sprite = texture1Paper3;
						float num11 = SafeNumber4;
						if (num11 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num11 != 2f)
						{
							if (num11 != 3f)
							{
								if (num11 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
				}
				float num12 = SafeNumber3;
				if (num12 == 1f)
				{
					num3Paper4 = Num3Paper;
					texture1Paper4 = Texture1Paper;
				}
				else if (num12 == 2f)
				{
					num3Paper4 = Num3Paper;
					texture1Paper4 = Texture2Paper;
				}
				else if (num12 == 3f)
				{
					num3Paper4 = Num3Paper;
					texture1Paper4 = Texture3Paper;
				}
				else
				{
					if (num12 != 4f)
					{
						float num13 = SafeNumber4;
						if (num13 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num13 != 2f)
						{
							if (num13 != 3f)
							{
								if (num13 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					num3Paper4 = Num3Paper;
					texture1Paper4 = Texture4Paper;
				}
				num3Paper4.sprite = texture1Paper4;
				float num14 = SafeNumber4;
				if (num14 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num14 != 2f)
				{
					if (num14 != 3f)
					{
						if (num14 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
			if (num == 3f)
			{
				Num1Paper.sprite = Texture3Paper;
				float num15 = SafeNumber2;
				if (num15 == 1f)
				{
					Num2Paper.sprite = Texture1Paper;
				}
				else
				{
					if (num15 == 2f)
					{
						Num2Paper.sprite = Texture2Paper;
						float num16 = SafeNumber3;
						if (num16 == 1f)
						{
							num3Paper5 = Num3Paper;
							texture1Paper5 = Texture1Paper;
						}
						else if (num16 == 2f)
						{
							num3Paper5 = Num3Paper;
							texture1Paper5 = Texture2Paper;
						}
						else if (num16 == 3f)
						{
							num3Paper5 = Num3Paper;
							texture1Paper5 = Texture3Paper;
						}
						else
						{
							if (num16 != 4f)
							{
								float num17 = SafeNumber4;
								if (num17 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num17 != 2f)
								{
									if (num17 != 3f)
									{
										if (num17 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper5 = Num3Paper;
							texture1Paper5 = Texture4Paper;
						}
						num3Paper5.sprite = texture1Paper5;
						float num18 = SafeNumber4;
						if (num18 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num18 != 2f)
						{
							if (num18 != 3f)
							{
								if (num18 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					if (num15 == 3f)
					{
						Num2Paper.sprite = Texture3Paper;
						float num19 = SafeNumber3;
						if (num19 == 1f)
						{
							num3Paper6 = Num3Paper;
							texture1Paper6 = Texture1Paper;
						}
						else if (num19 == 2f)
						{
							num3Paper6 = Num3Paper;
							texture1Paper6 = Texture2Paper;
						}
						else if (num19 == 3f)
						{
							num3Paper6 = Num3Paper;
							texture1Paper6 = Texture3Paper;
						}
						else
						{
							if (num19 != 4f)
							{
								float num20 = SafeNumber4;
								if (num20 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num20 != 2f)
								{
									if (num20 != 3f)
									{
										if (num20 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper6 = Num3Paper;
							texture1Paper6 = Texture4Paper;
						}
						num3Paper6.sprite = texture1Paper6;
						float num21 = SafeNumber4;
						if (num21 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num21 != 2f)
						{
							if (num21 != 3f)
							{
								if (num21 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					if (num15 == 4f)
					{
						Num2Paper.sprite = Texture4Paper;
						float num22 = SafeNumber3;
						if (num22 == 1f)
						{
							num3Paper7 = Num3Paper;
							texture1Paper7 = Texture1Paper;
						}
						else if (num22 == 2f)
						{
							num3Paper7 = Num3Paper;
							texture1Paper7 = Texture2Paper;
						}
						else if (num22 == 3f)
						{
							num3Paper7 = Num3Paper;
							texture1Paper7 = Texture3Paper;
						}
						else
						{
							if (num22 != 4f)
							{
								float num23 = SafeNumber4;
								if (num23 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num23 != 2f)
								{
									if (num23 != 3f)
									{
										if (num23 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper7 = Num3Paper;
							texture1Paper7 = Texture4Paper;
						}
						num3Paper7.sprite = texture1Paper7;
						float num24 = SafeNumber4;
						if (num24 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num24 != 2f)
						{
							if (num24 != 3f)
							{
								if (num24 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
				}
				float num25 = SafeNumber3;
				if (num25 == 1f)
				{
					num3Paper8 = Num3Paper;
					texture1Paper8 = Texture1Paper;
				}
				else if (num25 == 2f)
				{
					num3Paper8 = Num3Paper;
					texture1Paper8 = Texture2Paper;
				}
				else if (num25 == 3f)
				{
					num3Paper8 = Num3Paper;
					texture1Paper8 = Texture3Paper;
				}
				else
				{
					if (num25 != 4f)
					{
						float num26 = SafeNumber4;
						if (num26 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num26 != 2f)
						{
							if (num26 != 3f)
							{
								if (num26 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					num3Paper8 = Num3Paper;
					texture1Paper8 = Texture4Paper;
				}
				num3Paper8.sprite = texture1Paper8;
				float num27 = SafeNumber4;
				if (num27 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num27 != 2f)
				{
					if (num27 != 3f)
					{
						if (num27 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
			if (num == 4f)
			{
				Num1Paper.sprite = Texture4Paper;
				float num28 = SafeNumber2;
				if (num28 == 1f)
				{
					Num2Paper.sprite = Texture1Paper;
				}
				else
				{
					if (num28 == 2f)
					{
						Num2Paper.sprite = Texture2Paper;
						float num29 = SafeNumber3;
						if (num29 == 1f)
						{
							num3Paper9 = Num3Paper;
							texture1Paper9 = Texture1Paper;
						}
						else if (num29 == 2f)
						{
							num3Paper9 = Num3Paper;
							texture1Paper9 = Texture2Paper;
						}
						else if (num29 == 3f)
						{
							num3Paper9 = Num3Paper;
							texture1Paper9 = Texture3Paper;
						}
						else
						{
							if (num29 != 4f)
							{
								float num30 = SafeNumber4;
								if (num30 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num30 != 2f)
								{
									if (num30 != 3f)
									{
										if (num30 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper9 = Num3Paper;
							texture1Paper9 = Texture4Paper;
						}
						num3Paper9.sprite = texture1Paper9;
						float num31 = SafeNumber4;
						if (num31 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num31 != 2f)
						{
							if (num31 != 3f)
							{
								if (num31 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					if (num28 == 3f)
					{
						Num2Paper.sprite = Texture3Paper;
						float num32 = SafeNumber3;
						if (num32 == 1f)
						{
							num3Paper10 = Num3Paper;
							texture1Paper10 = Texture1Paper;
						}
						else if (num32 == 2f)
						{
							num3Paper10 = Num3Paper;
							texture1Paper10 = Texture2Paper;
						}
						else if (num32 == 3f)
						{
							num3Paper10 = Num3Paper;
							texture1Paper10 = Texture3Paper;
						}
						else
						{
							if (num32 != 4f)
							{
								float num33 = SafeNumber4;
								if (num33 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num33 != 2f)
								{
									if (num33 != 3f)
									{
										if (num33 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper10 = Num3Paper;
							texture1Paper10 = Texture4Paper;
						}
						num3Paper10.sprite = texture1Paper10;
						float num34 = SafeNumber4;
						if (num34 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num34 != 2f)
						{
							if (num34 != 3f)
							{
								if (num34 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					if (num28 == 4f)
					{
						Num2Paper.sprite = Texture4Paper;
						float num35 = SafeNumber3;
						if (num35 == 1f)
						{
							num3Paper11 = Num3Paper;
							texture1Paper11 = Texture1Paper;
						}
						else if (num35 == 2f)
						{
							num3Paper11 = Num3Paper;
							texture1Paper11 = Texture2Paper;
						}
						else if (num35 == 3f)
						{
							num3Paper11 = Num3Paper;
							texture1Paper11 = Texture3Paper;
						}
						else
						{
							if (num35 != 4f)
							{
								float num36 = SafeNumber4;
								if (num36 == 1f)
								{
									Num4Paper.sprite = Texture1Paper;
									yield break;
								}
								if (num36 != 2f)
								{
									if (num36 != 3f)
									{
										if (num36 == 4f)
										{
											Num4Paper.sprite = Texture4Paper;
										}
										yield break;
									}
									Num4Paper.sprite = Texture3Paper;
									yield break;
								}
								Num4Paper.sprite = Texture2Paper;
								yield break;
							}
							num3Paper11 = Num3Paper;
							texture1Paper11 = Texture4Paper;
						}
						num3Paper11.sprite = texture1Paper11;
						float num37 = SafeNumber4;
						if (num37 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num37 != 2f)
						{
							if (num37 != 3f)
							{
								if (num37 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
				}
				float num38 = SafeNumber3;
				if (num38 == 1f)
				{
					num3Paper12 = Num3Paper;
					texture1Paper12 = Texture1Paper;
				}
				else if (num38 == 2f)
				{
					num3Paper12 = Num3Paper;
					texture1Paper12 = Texture2Paper;
				}
				else if (num38 == 3f)
				{
					num3Paper12 = Num3Paper;
					texture1Paper12 = Texture3Paper;
				}
				else
				{
					if (num38 != 4f)
					{
						float num39 = SafeNumber4;
						if (num39 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num39 != 2f)
						{
							if (num39 != 3f)
							{
								if (num39 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					num3Paper12 = Num3Paper;
					texture1Paper12 = Texture4Paper;
				}
				num3Paper12.sprite = texture1Paper12;
				float num40 = SafeNumber4;
				if (num40 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num40 != 2f)
				{
					if (num40 != 3f)
					{
						if (num40 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
		}
		float num41 = SafeNumber2;
		if (num41 == 1f)
		{
			Num2Paper.sprite = Texture1Paper;
		}
		else
		{
			if (num41 == 2f)
			{
				Num2Paper.sprite = Texture2Paper;
				float num42 = SafeNumber3;
				if (num42 == 1f)
				{
					num3Paper13 = Num3Paper;
					texture1Paper13 = Texture1Paper;
				}
				else if (num42 == 2f)
				{
					num3Paper13 = Num3Paper;
					texture1Paper13 = Texture2Paper;
				}
				else if (num42 == 3f)
				{
					num3Paper13 = Num3Paper;
					texture1Paper13 = Texture3Paper;
				}
				else
				{
					if (num42 != 4f)
					{
						float num43 = SafeNumber4;
						if (num43 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num43 != 2f)
						{
							if (num43 != 3f)
							{
								if (num43 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					num3Paper13 = Num3Paper;
					texture1Paper13 = Texture4Paper;
				}
				num3Paper13.sprite = texture1Paper13;
				float num44 = SafeNumber4;
				if (num44 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num44 != 2f)
				{
					if (num44 != 3f)
					{
						if (num44 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
			if (num41 == 3f)
			{
				Num2Paper.sprite = Texture3Paper;
				float num45 = SafeNumber3;
				if (num45 == 1f)
				{
					num3Paper14 = Num3Paper;
					texture1Paper14 = Texture1Paper;
				}
				else if (num45 == 2f)
				{
					num3Paper14 = Num3Paper;
					texture1Paper14 = Texture2Paper;
				}
				else if (num45 == 3f)
				{
					num3Paper14 = Num3Paper;
					texture1Paper14 = Texture3Paper;
				}
				else
				{
					if (num45 != 4f)
					{
						float num46 = SafeNumber4;
						if (num46 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num46 != 2f)
						{
							if (num46 != 3f)
							{
								if (num46 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					num3Paper14 = Num3Paper;
					texture1Paper14 = Texture4Paper;
				}
				num3Paper14.sprite = texture1Paper14;
				float num47 = SafeNumber4;
				if (num47 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num47 != 2f)
				{
					if (num47 != 3f)
					{
						if (num47 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
			if (num41 == 4f)
			{
				Num2Paper.sprite = Texture4Paper;
				float num48 = SafeNumber3;
				if (num48 == 1f)
				{
					num3Paper15 = Num3Paper;
					texture1Paper15 = Texture1Paper;
				}
				else if (num48 == 2f)
				{
					num3Paper15 = Num3Paper;
					texture1Paper15 = Texture2Paper;
				}
				else if (num48 == 3f)
				{
					num3Paper15 = Num3Paper;
					texture1Paper15 = Texture3Paper;
				}
				else
				{
					if (num48 != 4f)
					{
						float num49 = SafeNumber4;
						if (num49 == 1f)
						{
							Num4Paper.sprite = Texture1Paper;
							yield break;
						}
						if (num49 != 2f)
						{
							if (num49 != 3f)
							{
								if (num49 == 4f)
								{
									Num4Paper.sprite = Texture4Paper;
								}
								yield break;
							}
							Num4Paper.sprite = Texture3Paper;
							yield break;
						}
						Num4Paper.sprite = Texture2Paper;
						yield break;
					}
					num3Paper15 = Num3Paper;
					texture1Paper15 = Texture4Paper;
				}
				num3Paper15.sprite = texture1Paper15;
				float num50 = SafeNumber4;
				if (num50 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num50 != 2f)
				{
					if (num50 != 3f)
					{
						if (num50 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
		}
		float num51 = SafeNumber3;
		if (num51 == 1f)
		{
			num3Paper16 = Num3Paper;
			texture1Paper16 = Texture1Paper;
		}
		else if (num51 == 2f)
		{
			num3Paper16 = Num3Paper;
			texture1Paper16 = Texture2Paper;
		}
		else if (num51 == 3f)
		{
			num3Paper16 = Num3Paper;
			texture1Paper16 = Texture3Paper;
		}
		else
		{
			if (num51 != 4f)
			{
				float num52 = SafeNumber4;
				if (num52 == 1f)
				{
					Num4Paper.sprite = Texture1Paper;
					yield break;
				}
				if (num52 != 2f)
				{
					if (num52 != 3f)
					{
						if (num52 == 4f)
						{
							Num4Paper.sprite = Texture4Paper;
						}
						yield break;
					}
					Num4Paper.sprite = Texture3Paper;
					yield break;
				}
				Num4Paper.sprite = Texture2Paper;
				yield break;
			}
			num3Paper16 = Num3Paper;
			texture1Paper16 = Texture4Paper;
		}
		num3Paper16.sprite = texture1Paper16;
		float num53 = SafeNumber4;
		if (num53 == 1f)
		{
			Num4Paper.sprite = Texture1Paper;
			yield break;
		}
		if (num53 != 2f)
		{
			if (num53 != 3f)
			{
				if (num53 == 4f)
				{
					Num4Paper.sprite = Texture4Paper;
				}
				yield break;
			}
			Num4Paper.sprite = Texture3Paper;
			yield break;
		}
		Num4Paper.sprite = Texture2Paper;
	}

	private void Update()
	{

	}

	public virtual void setNum1()
	{
		if (!safeDoorOpen)
		{
			if (Num1.sprite == Zero)
			{
				Num1.sprite = Texture1;
				firstNum = 1f;
			}
			else if (Num2.sprite == Zero)
			{
				Num2.sprite = Texture1;
				SecNum = 1f;
			}
			else if (Num3.sprite == Zero)
			{
				Num3.sprite = Texture1;
				ThirdNum = 1f;
			}
			else if (Num4.sprite == Zero)
			{
				Num4.sprite = Texture1;
				FourthNum = 1f;
				StartCoroutine(reset());
			}
			checkCorrectNumbers();
		}
	}

	public virtual void setNum2()
	{
		if (!safeDoorOpen)
		{
			if (Num1.sprite == Zero)
			{
				Num1.sprite = Texture2;
				firstNum = 2f;
			}
			else if (Num2.sprite == Zero)
			{
				Num2.sprite = Texture2;
				SecNum = 2f;
			}
			else if (Num3.sprite == Zero)
			{
				Num3.sprite = Texture2;
				ThirdNum = 2f;
			}
			else if (Num4.sprite == Zero)
			{
				Num4.sprite = Texture2;
				FourthNum = 2f;
				StartCoroutine(reset());
			}
			checkCorrectNumbers();
		}
	}

	public virtual void setNum3()
	{
		if (!safeDoorOpen)
		{
			if (Num1.sprite == Zero)
			{
				Num1.sprite = Texture3;
				firstNum = 3f;
			}
			else if (Num2.sprite == Zero)
			{
				Num2.sprite = Texture3;
				SecNum = 3f;
			}
			else if (Num3.sprite == Zero)
			{
				Num3.sprite = Texture3;
				ThirdNum = 3f;
			}
			else if (Num4.sprite == Zero)
			{
				Num4.sprite = Texture3;
				FourthNum = 3f;
				StartCoroutine(reset());
			}
			checkCorrectNumbers();
		}
	}

	public virtual void setNum4()
	{
		if (!safeDoorOpen)
		{
			if (Num1.sprite == Zero)
			{
				Num1.sprite = Texture4;
				firstNum = 4f;
			}
			else if (Num2.sprite == Zero)
			{
				Num2.sprite = Texture4;
				SecNum = 4f;
			}
			else if (Num3.sprite == Zero)
			{
				Num3.sprite = Texture4;
				ThirdNum = 4f;
			}
			else if (Num4.sprite == Zero)
			{
				Num4.sprite = Texture4;
				FourthNum = 4f;
				StartCoroutine(reset());
			}
			checkCorrectNumbers();
		}
	}

	public virtual IEnumerator reset()
	{
		yield return new WaitForSeconds(1.2f);
		Num1.sprite = Zero;
		firstNum = 0f;
		Num2.sprite = Zero;
		SecNum = 0f;
		Num3.sprite = Zero;
		ThirdNum = 0f;
		Num4.sprite = Zero;
		FourthNum = 0f;
	}

	public virtual void checkCorrectNumbers()
	{
		if (firstNum == SafeNumber1 && SecNum == SafeNumber2 && ThirdNum == SafeNumber3 && FourthNum == SafeNumber4 && !safeDoorOpen)
		{
			safeDoorOpen = true;
			safeDoor.GetComponent<Animation>().Play("safedoorOpen");
			safeDoorSound.SetActive(true);
		}
	}
}
