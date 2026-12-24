// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class grannyRestartReal
{
	public virtual void Start()
	{
		playerOnCellarFloor = true;
	}

	public virtual void setTime()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			timerCount = 90f;
			return;
		}
		if (PlayerPrefs.GetInt("DifficultyData") != 1)
		{
			if (PlayerPrefs.GetInt("DifficultyData") != 2)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 3)
				{
					return;
				}
			}
			timerCount = 0f;
			return;
		}
		timerCount = 30f;
	}

	public virtual void setTime2()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			timerCount = 120f;
		}
		else
		{
			if (PlayerPrefs.GetInt("DifficultyData") == 1)
			{
				timerCount = 60f;
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 2)
			{
				timerCount = 30f;
				return;
			}
			if (PlayerPrefs.GetInt("DifficultyData") == 3)
			{
				timerCount = 15f;
				return;
			}
		}
	}

	public virtual void Update()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		Transform transform2 = default;
		Transform grannyStartPos3 = default;
		float num4 = default;
		GameObject granny = default;
		GameObject granny2 = default;
		GameObject granny3 = default;
		GameObject granny4 = default;
		GameObject granny5 = default;
		float num5 = default;
		Transform transform3 = default;
		Transform grannyStartPos1 = default;
		GameObject granny6 = default;
		GameObject granny7 = default;
		GameObject granny8 = default;
		GameObject granny9 = default;
		GameObject granny10 = default;
		GameObject granny11 = default;
		GameObject granny12 = default;
		GameObject granny13 = default;
		GameObject granny14 = default;
		GameObject granny15 = default;
		GameObject granny16 = default;
		GameObject granny17 = default;
		GameObject granny18 = default;
		GameObject granny19 = default;
		GameObject granny20 = default;
		GameObject granny21 = default;
		GameObject granny22 = default;
		GameObject granny23 = default;
		GameObject granny24 = default;
		GameObject granny25 = default;
		GameObject granny26 = default;
		GameObject granny27 = default;
		GameObject granny28 = default;
		GameObject granny29 = default;
		GameObject granny30 = default;
		if (grannyRagdollSpawn && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				RagdolltimerCount = Time.deltaTime + RagdolltimerCount;
				num = RagdolltimerCount;
				if (PlayerPrefs.GetInt("DifficultyData") == 3)
				{
					if (15f < num)
					{
						goto LAB_102ce457;
					}
				}
				else
				{
					if (afterFadeStartTimer < num)
					{
						goto LAB_102ce457;
					}
					goto LAB_102ce457_e7;
				}
				goto LAB_102ce457_e8;
			LAB_102ce457:;
				setTime2();
				startTimer2 = true;
				haveFinishedSpawn = false;
				grannyRagdollSpawn = false;
				RagdolltimerCount = 0f;
			LAB_102ce457_e7:;
			LAB_102ce457_e8:;
			}
		}
		if (!startTimer && !playerDead)
		{
			if (gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				goto LAB_102ce256;
			}
		}
		else
		{
			goto LAB_102ce256;
		}
		goto LAB_102ce256_e6;
	LAB_102ce256:;
		num2 = timerCount - Time.deltaTime;
		timerCount = num2;
		if (0f <= num2 && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				goto LAB_102ce588;
			}
		}
		if (!gameController.GetComponent<CheckExitDoors>().playerWon && !haveFinishedSpawn)
		{
			startTimer = false;
			Granny.SetActive(false);
			haveFinishedSpawn = true;
			num3 = (float)UnityEngine.Random.Range(1, 5);
			RandomNR = num3;
			if (num3 == 1f)
			{
				if (!playerOnCellarFloor && !playerOnFirstFloor && !playerOnSecondFloor)
				{
					goto LAB_102ce48c;
				}
				else
				{
					goto LAB_102ce4ef;
				}
			}
			else
			{
				if (num3 != 2f)
				{
					if (num3 == 3f)
					{
						if (playerOnCellarFloor)
						{
							transform2 = Granny.transform;
							grannyStartPos3 = GrannyStartPos3;
							goto LAB_102ce505;
						}
						if (playerOnFirstFloor)
						{
							goto LAB_102ce4ef;
						}
						if (!playerOnSecondFloor)
						{
							goto LAB_102ce48c;
						}
					}
					else
					{
						if (num3 != 4f)
						{
							goto LAB_102ce547;
						}
						if (playerOnCellarFloor || playerOnFirstFloor)
						{
							goto LAB_102ce496;
						}
						if (!playerOnSecondFloor)
						{
							goto LAB_102ce425;
						}
					}
					transform2 = Granny.transform;
					grannyStartPos3 = GrannyStartPos4;
					goto LAB_102ce505;
				}
				if (playerOnCellarFloor || playerOnFirstFloor)
				{
					goto LAB_102ce496;
				}
				if (playerOnSecondFloor)
				{
					transform2 = Granny.transform;
					grannyStartPos3 = GrannyStartPos3;
					goto LAB_102ce505;
				}
			LAB_102ce425:;
				if (playerOnThirdFloor)
				{
					transform2 = Granny.transform;
					grannyStartPos3 = GrannyStartPos4;
					goto LAB_102ce505;
				}
			}
			goto LAB_102ce4ef_e12;
		LAB_102ce4ef:;
			transform2 = Granny.transform;
			grannyStartPos3 = GrannyStartPos1;
			goto LAB_102ce48c_e9;
		LAB_102ce4ef_e12:;
			goto LAB_102ce48c_e10;
		LAB_102ce48c:;
			if (!playerOnThirdFloor)
			{
				goto LAB_102ce547;
			}
		LAB_102ce496:;
			transform2 = Granny.transform;
			grannyStartPos3 = GrannyStartPos2;
		LAB_102ce48c_e9:;
		LAB_102ce505:;
			transform2.position = grannyStartPos3.position;
		LAB_102ce48c_e10:;
		LAB_102ce547:;
			Granny.SetActive(true);
			GrannyBody.SetActive(true);
			noArrow();
		}
	LAB_102ce256_e6:;
	LAB_102ce588:;
		if (!startTimer2 && !playerDead)
		{
			if (gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				goto LAB_102ce61d;
			}
		}
		else
		{
			goto LAB_102ce61d;
		}
		goto LAB_102ce61d_e13;
	LAB_102ce61d:;
		num4 = timerCount - Time.deltaTime;
		timerCount = num4;
		if (0f <= num4 && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				if (!GrannyIsStunned)
				{
					return;
				}
				if (!Granny.GetComponent<EnemyAIGranny>().ragdollSpawn && !playerDead)
				{
					if (!gameController.GetComponent<CheckExitDoors>().playerWon)
					{
						stunnedTimer = Time.deltaTime + stunnedTimer;
						starsStunned.SetActive(true);
						if (PlayerPrefs.GetInt("DifficultyData") == 0)
						{
							if (stunnedTimer <= 60f)
							{
								return;
							}
							granny = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
						}
						else if (PlayerPrefs.GetInt("DifficultyData") == 1)
						{
							if (stunnedTimer <= 25f)
							{
								return;
							}
							granny2 = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny2.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
						}
						else if (PlayerPrefs.GetInt("DifficultyData") == 2)
						{
							if (stunnedTimer <= 10f)
							{
								return;
							}
							granny3 = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny3.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
						}
						else
						{
							if (PlayerPrefs.GetInt("DifficultyData") != 3)
							{
								return;
							}
							if (stunnedTimer <= 5f)
							{
								return;
							}
							granny4 = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny4.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
						}
						starsStunned.SetActive(false);
						return;
					}
				}
				if (!GrannyIsStunned)
				{
					return;
				}
				granny5 = Granny;
				GrannyIsStunned = false;
				stunnedTimer = 0f;
				granny5.GetComponent<EnemyAIGranny>().getStunned = false;
				Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
				starsStunned.SetActive(false);
				return;
			}
		}
		if (!gameController.GetComponent<CheckExitDoors>().playerWon && !haveFinishedSpawn)
		{
			Granny.SetActive(false);
			num5 = (float)UnityEngine.Random.Range(1, 5);
			RandomNR = num5;
			if (num5 == 1f)
			{
				if (!playerOnCellarFloor && !playerOnFirstFloor && !playerOnSecondFloor)
				{
					if (!playerOnThirdFloor)
					{
						goto LAB_102ce8d6;
					}
					goto LAB_102ce825;
				}
				else
				{
					transform3 = Granny.transform;
					grannyStartPos1 = GrannyStartPos1;
				}
				goto LAB_102ce825_e14;
			}
			else
			{
				if (num5 != 2f)
				{
					if (num5 == 3f)
					{
						if (playerOnCellarFloor)
						{
							transform3 = Granny.transform;
							grannyStartPos1 = GrannyStartPos3;
							goto LAB_102ce894;
						}
						if (playerOnFirstFloor)
						{
							Granny.transform.position = GrannyStartPos1.position;
							Granny.SetActive(true);
							GrannyBody.SetActive(true);
							noArrow();
							if (!GrannyIsStunned)
							{
								return;
							}
							if (!Granny.GetComponent<EnemyAIGranny>().ragdollSpawn && !playerDead)
							{
								if (!gameController.GetComponent<CheckExitDoors>().playerWon)
								{
									stunnedTimer = Time.deltaTime + stunnedTimer;
									starsStunned.SetActive(true);
									if (PlayerPrefs.GetInt("DifficultyData") == 0)
									{
										if (stunnedTimer <= 60f)
										{
											return;
										}
										granny6 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny6.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 1)
									{
										if (stunnedTimer <= 25f)
										{
											return;
										}
										granny7 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny7.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 2)
									{
										if (stunnedTimer <= 10f)
										{
											return;
										}
										granny8 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny8.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else
									{
										if (PlayerPrefs.GetInt("DifficultyData") != 3)
										{
											return;
										}
										if (stunnedTimer <= 5f)
										{
											return;
										}
										granny9 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny9.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									starsStunned.SetActive(false);
									return;
								}
							}
							if (!GrannyIsStunned)
							{
								return;
							}
							granny10 = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny10.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							starsStunned.SetActive(false);
							return;
						}
						if (!playerOnSecondFloor)
						{
							if (!playerOnThirdFloor)
							{
								Granny.SetActive(true);
								GrannyBody.SetActive(true);
								noArrow();
								if (!GrannyIsStunned)
								{
									return;
								}
								if (!Granny.GetComponent<EnemyAIGranny>().ragdollSpawn && !playerDead)
								{
									if (!gameController.GetComponent<CheckExitDoors>().playerWon)
									{
										stunnedTimer = Time.deltaTime + stunnedTimer;
										starsStunned.SetActive(true);
										if (PlayerPrefs.GetInt("DifficultyData") == 0)
										{
											if (stunnedTimer <= 60f)
											{
												return;
											}
											granny11 = Granny;
											GrannyIsStunned = false;
											stunnedTimer = 0f;
											granny11.GetComponent<EnemyAIGranny>().getStunned = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
											Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
										}
										else if (PlayerPrefs.GetInt("DifficultyData") == 1)
										{
											if (stunnedTimer <= 25f)
											{
												return;
											}
											granny12 = Granny;
											GrannyIsStunned = false;
											stunnedTimer = 0f;
											granny12.GetComponent<EnemyAIGranny>().getStunned = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
											Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
										}
										else if (PlayerPrefs.GetInt("DifficultyData") == 2)
										{
											if (stunnedTimer <= 10f)
											{
												return;
											}
											granny13 = Granny;
											GrannyIsStunned = false;
											stunnedTimer = 0f;
											granny13.GetComponent<EnemyAIGranny>().getStunned = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
											Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
										}
										else
										{
											if (PlayerPrefs.GetInt("DifficultyData") != 3)
											{
												return;
											}
											if (stunnedTimer <= 5f)
											{
												return;
											}
											granny14 = Granny;
											GrannyIsStunned = false;
											stunnedTimer = 0f;
											granny14.GetComponent<EnemyAIGranny>().getStunned = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
											Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
											Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
										}
										starsStunned.SetActive(false);
										return;
									}
								}
								if (!GrannyIsStunned)
								{
									return;
								}
								granny15 = Granny;
								GrannyIsStunned = false;
								stunnedTimer = 0f;
								granny15.GetComponent<EnemyAIGranny>().getStunned = false;
								Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
								starsStunned.SetActive(false);
								return;
							}
							Granny.transform.position = GrannyStartPos2.position;
							Granny.SetActive(true);
							GrannyBody.SetActive(true);
							noArrow();
							if (!GrannyIsStunned)
							{
								return;
							}
							if (!Granny.GetComponent<EnemyAIGranny>().ragdollSpawn && !playerDead)
							{
								if (!gameController.GetComponent<CheckExitDoors>().playerWon)
								{
									stunnedTimer = Time.deltaTime + stunnedTimer;
									starsStunned.SetActive(true);
									if (PlayerPrefs.GetInt("DifficultyData") == 0)
									{
										if (stunnedTimer <= 60f)
										{
											return;
										}
										granny16 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny16.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 1)
									{
										if (stunnedTimer <= 25f)
										{
											return;
										}
										granny17 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny17.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 2)
									{
										if (stunnedTimer <= 10f)
										{
											return;
										}
										granny18 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny18.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else
									{
										if (PlayerPrefs.GetInt("DifficultyData") != 3)
										{
											return;
										}
										if (stunnedTimer <= 5f)
										{
											return;
										}
										granny19 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny19.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									starsStunned.SetActive(false);
									return;
								}
							}
							if (!GrannyIsStunned)
							{
								return;
							}
							granny20 = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny20.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							starsStunned.SetActive(false);
							return;
						}
					}
					else
					{
						if (num5 != 4f)
						{
							goto LAB_102ce8d6;
						}
						if (playerOnCellarFloor || playerOnFirstFloor)
						{
							goto LAB_102ce825;
						}
						if (!playerOnSecondFloor)
						{
							if (playerOnThirdFloor)
							{
								transform3 = Granny.transform;
								grannyStartPos1 = GrannyStartPos4;
								goto LAB_102ce894;
							}
							Granny.SetActive(true);
							GrannyBody.SetActive(true);
							noArrow();
							if (!GrannyIsStunned)
							{
								return;
							}
							if (!Granny.GetComponent<EnemyAIGranny>().ragdollSpawn && !playerDead)
							{
								if (!gameController.GetComponent<CheckExitDoors>().playerWon)
								{
									stunnedTimer = Time.deltaTime + stunnedTimer;
									starsStunned.SetActive(true);
									if (PlayerPrefs.GetInt("DifficultyData") == 0)
									{
										if (stunnedTimer <= 60f)
										{
											return;
										}
										granny21 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny21.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 1)
									{
										if (stunnedTimer <= 25f)
										{
											return;
										}
										granny22 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny22.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 2)
									{
										if (stunnedTimer <= 10f)
										{
											return;
										}
										granny23 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny23.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									else
									{
										if (PlayerPrefs.GetInt("DifficultyData") != 3)
										{
											return;
										}
										if (stunnedTimer <= 5f)
										{
											return;
										}
										granny24 = Granny;
										GrannyIsStunned = false;
										stunnedTimer = 0f;
										granny24.GetComponent<EnemyAIGranny>().getStunned = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
										Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
										Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
									}
									starsStunned.SetActive(false);
									return;
								}
							}
							if (!GrannyIsStunned)
							{
								return;
							}
							granny25 = Granny;
							GrannyIsStunned = false;
							stunnedTimer = 0f;
							granny25.GetComponent<EnemyAIGranny>().getStunned = false;
							Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
							starsStunned.SetActive(false);
							return;
						}
					}
					transform3 = Granny.transform;
					grannyStartPos1 = GrannyStartPos4;
					goto LAB_102ce894;
				}
				if (playerOnCellarFloor || playerOnFirstFloor)
				{
					goto LAB_102ce825;
				}
				if (playerOnSecondFloor)
				{
					transform3 = Granny.transform;
					grannyStartPos1 = GrannyStartPos3;
					goto LAB_102ce894;
				}
				if (playerOnThirdFloor)
				{
					transform3 = Granny.transform;
					grannyStartPos1 = GrannyStartPos4;
					goto LAB_102ce894;
				}
			}
			goto LAB_102ce825_e15;
		LAB_102ce825:;
			transform3 = Granny.transform;
			grannyStartPos1 = GrannyStartPos2;
		LAB_102ce825_e14:;
		LAB_102ce894:;
			transform3.position = grannyStartPos1.position;
		LAB_102ce825_e15:;
		LAB_102ce8d6:;
			Granny.SetActive(true);
			GrannyBody.SetActive(true);
			noArrow();
		}
	LAB_102ce61d_e13:;
		if (!GrannyIsStunned)
		{
			return;
		}
		if (!Granny.GetComponent<EnemyAIGranny>().ragdollSpawn && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				stunnedTimer = Time.deltaTime + stunnedTimer;
				starsStunned.SetActive(true);
				if (PlayerPrefs.GetInt("DifficultyData") == 0)
				{
					if (stunnedTimer <= 60f)
					{
						return;
					}
					granny26 = Granny;
					GrannyIsStunned = false;
					stunnedTimer = 0f;
					granny26.GetComponent<EnemyAIGranny>().getStunned = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
					Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 1)
				{
					if (stunnedTimer <= 25f)
					{
						return;
					}
					granny27 = Granny;
					GrannyIsStunned = false;
					stunnedTimer = 0f;
					granny27.GetComponent<EnemyAIGranny>().getStunned = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
					Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 2)
				{
					if (stunnedTimer <= 10f)
					{
						return;
					}
					granny28 = Granny;
					GrannyIsStunned = false;
					stunnedTimer = 0f;
					granny28.GetComponent<EnemyAIGranny>().getStunned = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
					Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
				}
				else
				{
					if (PlayerPrefs.GetInt("DifficultyData") != 3)
					{
						return;
					}
					if (stunnedTimer <= 5f)
					{
						return;
					}
					granny29 = Granny;
					GrannyIsStunned = false;
					stunnedTimer = 0f;
					granny29.GetComponent<EnemyAIGranny>().getStunned = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
					Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
					Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
				}
				starsStunned.SetActive(false);
				return;
			}
		}
		if (!GrannyIsStunned)
		{
			return;
		}
		granny30 = Granny;
		GrannyIsStunned = false;
		stunnedTimer = 0f;
		granny30.GetComponent<EnemyAIGranny>().getStunned = false;
		Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
		starsStunned.SetActive(false);
	}

	public virtual void noArrow()
	{
		Granny.GetComponent<EnemyAIGranny>().hitByGun = false;
		Granny.GetComponent<EnemyAIGranny>().ragdollSpawn = false;
		Granny.GetComponent<EnemyAIGranny>().huntPlayer = false;
		Granny.GetComponent<EnemyAIGranny>().grannyIsFollow = false;
		Granny.GetComponent<EnemyAIGranny>().seePlayer = false;
		Granny.GetComponent<EnemyAIGranny>().waypointStop = true;
		Granny.GetComponent<EnemyAIGranny>().grannyHearObject = false;
		Granny.GetComponent<EnemyAIGranny>().enabled = true;
		Granny.GetComponent<EnemyAIGranny>().disableOnlyHeadFollow();
		Granny.GetComponent<EnemyAIGranny>().getStunned = false;
		Granny.GetComponent<EnemyAIGranny>().grannyIsStunned = false;
		Granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
		Granny.GetComponent<EnemyAIGranny>().safeTimer = 100f;
		Granny.GetComponent<EnemyAIGranny>().navComponent.speed = 2f;
		grannyRagdollSpawn = false;
		RagdolltimerCount = 0f;
		starsStunned.SetActive(false);
		startTimer2 = false;
		haveFinishedSpawn = true;
		timerCount = 30f;
	}
}
