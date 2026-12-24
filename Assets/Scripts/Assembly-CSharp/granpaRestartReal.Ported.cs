// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class granpaRestartReal
{
	public virtual void Start()
	{
		playerOnCellarFloor = true;
		granpaHoldWeapon = true;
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
		Transform grandpaStartPos1 = default;
		float num4 = default;
		GameObject grandpa = default;
		GameObject grandpa2 = default;
		GameObject grandpa3 = default;
		GameObject grandpa4 = default;
		GameObject grandpa5 = default;
		float num5 = default;
		Transform transform3 = default;
		Transform grandpaStartPos12 = default;
		GameObject grandpa6 = default;
		GameObject grandpa7 = default;
		GameObject grandpa8 = default;
		GameObject grandpa9 = default;
		GameObject grandpa10 = default;
		GameObject grandpa11 = default;
		GameObject grandpa12 = default;
		GameObject grandpa13 = default;
		GameObject grandpa14 = default;
		GameObject grandpa15 = default;
		GameObject grandpa16 = default;
		GameObject grandpa17 = default;
		GameObject grandpa18 = default;
		GameObject grandpa19 = default;
		GameObject grandpa20 = default;
		if (granpaRagdollSpawn && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				RagdolltimerCount = Time.deltaTime + RagdolltimerCount;
				num = RagdolltimerCount;
				if (PlayerPrefs.GetInt("DifficultyData") == 3)
				{
					if (15f < num)
					{
						goto LAB_102d056f;
					}
				}
				else
				{
					if (afterFadeStartTimer < num)
					{
						goto LAB_102d056f;
					}
					goto LAB_102d056f_e8;
				}
				goto LAB_102d056f_e9;
			LAB_102d056f:;
				setTime2();
				startTimer2 = true;
				haveFinishedSpawn = false;
				granpaRagdollSpawn = false;
				RagdolltimerCount = 0f;
			LAB_102d056f_e8:;
			LAB_102d056f_e9:;
			}
		}
		if (!granpaHoldWeapon)
		{
			GrandpaShotgun.SetActive(false);
			GrandpaSleepShotgun.SetActive(false);
		}
		if (!startTimer && !playerDead)
		{
			if (gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				goto LAB_102d0366;
			}
		}
		else
		{
			goto LAB_102d0366;
		}
		goto LAB_102d0366_e4;
	LAB_102d0366:;
		num2 = timerCount - Time.deltaTime;
		timerCount = num2;
		if (0f <= num2 && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				goto LAB_102d0694;
			}
		}
		if (!gameController.GetComponent<CheckExitDoors>().playerWon && !haveFinishedSpawn)
		{
			startTimer = false;
			Grandpa.SetActive(false);
			haveFinishedSpawn = true;
			num3 = (float)UnityEngine.Random.Range(1, 5);
			RandomNR = num3;
			if (num3 == 1f)
			{
				if (playerOnCellarFloor || playerOnFirstFloor || playerOnSecondFloor)
				{
					transform2 = Grandpa.transform;
					grandpaStartPos1 = GrandpaStartPos1;
					goto LAB_102d0611;
				}
				goto LAB_102d05bc;
			}
			else
			{
				if (num3 == 2f)
				{
					if (!playerOnCellarFloor)
					{
						goto LAB_102d052d;
					}
					goto LAB_102d052d_e5;
				}
				else
				{
					if (num3 == 3f)
					{
						if (playerOnCellarFloor)
						{
							transform2 = Grandpa.transform;
							grandpaStartPos1 = GrandpaStartPos3;
							goto LAB_102d0611;
						}
						if (playerOnFirstFloor)
						{
							transform2 = Grandpa.transform;
							grandpaStartPos1 = GrandpaStartPos1;
							goto LAB_102d0611;
						}
						if (!playerOnSecondFloor)
						{
							goto LAB_102d05bc;
						}
					}
					else
					{
						if (num3 != 4f)
						{
							goto LAB_102d0653;
						}
						if (!playerOnCellarFloor)
						{
							goto LAB_102d052d;
						}
					}
					goto LAB_102d0547;
				}
			LAB_102d0547:;
				transform2 = Grandpa.transform;
				grandpaStartPos1 = GrandpaStartPos4;
				goto LAB_102d052d_e6;
			LAB_102d052d:;
				if (!playerOnFirstFloor)
				{
					if (playerOnSecondFloor)
					{
						transform2 = Grandpa.transform;
						grandpaStartPos1 = GrandpaStartPos3;
						goto LAB_102d0611;
					}
					if (!playerOnThirdFloor)
					{
						goto LAB_102d0653;
					}
					goto LAB_102d0547;
				}
			LAB_102d052d_e5:;
				transform2 = Grandpa.transform;
				grandpaStartPos1 = GrandpaStartPos2;
			LAB_102d052d_e6:;
				goto LAB_102d0611;
			}
		LAB_102d0611:;
			transform2.position = grandpaStartPos1.position;
			goto LAB_102d05bc_e10;
		LAB_102d05bc:;
			if (playerOnThirdFloor)
			{
				transform2 = Grandpa.transform;
				grandpaStartPos1 = GrandpaStartPos3;
				goto LAB_102d0611;
			}
		LAB_102d05bc_e10:;
		LAB_102d0653:;
			Grandpa.SetActive(true);
			GrandpaBody.SetActive(true);
			noArrow();
		}
	LAB_102d0366_e4:;
	LAB_102d0694:;
		if (!startTimer2 && !playerDead)
		{
			if (gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				goto LAB_102d0729;
			}
		}
		else
		{
			goto LAB_102d0729;
		}
		goto LAB_102d0729_e12;
	LAB_102d0729:;
		num4 = timerCount - Time.deltaTime;
		timerCount = num4;
		if (0f <= num4 && !playerDead)
		{
			if (!gameController.GetComponent<CheckExitDoors>().playerWon)
			{
				if (!GranpaIsStunned)
				{
					return;
				}
				if (!Grandpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn && !playerDead)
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
							grandpa = Grandpa;
							GranpaIsStunned = false;
							stunnedTimer = 0f;
							grandpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
						}
						else if (PlayerPrefs.GetInt("DifficultyData") == 1)
						{
							if (stunnedTimer <= 25f)
							{
								return;
							}
							grandpa2 = Grandpa;
							GranpaIsStunned = false;
							stunnedTimer = 0f;
							grandpa2.GetComponent<EnemyAIGrandpa>().getStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
						}
						else if (PlayerPrefs.GetInt("DifficultyData") == 2)
						{
							if (stunnedTimer <= 10f)
							{
								return;
							}
							grandpa3 = Grandpa;
							GranpaIsStunned = false;
							stunnedTimer = 0f;
							grandpa3.GetComponent<EnemyAIGrandpa>().getStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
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
							grandpa4 = Grandpa;
							GranpaIsStunned = false;
							stunnedTimer = 0f;
							grandpa4.GetComponent<EnemyAIGrandpa>().getStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
						}
						starsStunned.SetActive(false);
						GrandpaShotgun.tag = "granpa";
						return;
					}
				}
				if (!GranpaIsStunned)
				{
					return;
				}
				grandpa5 = Grandpa;
				GranpaIsStunned = false;
				stunnedTimer = 0f;
				grandpa5.GetComponent<EnemyAIGrandpa>().getStunned = false;
				Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
				starsStunned.SetActive(false);
				GrandpaShotgun.tag = "granpa";
				return;
			}
		}
		if (!gameController.GetComponent<CheckExitDoors>().playerWon && !haveFinishedSpawn)
		{
			Grandpa.SetActive(false);
			num5 = (float)UnityEngine.Random.Range(1, 5);
			RandomNR = num5;
			if (num5 == 1f)
			{
				if (playerOnCellarFloor || playerOnFirstFloor || playerOnSecondFloor)
				{
					transform3 = Grandpa.transform;
					grandpaStartPos12 = GrandpaStartPos1;
					goto LAB_102d0991;
				}
				if (playerOnThirdFloor)
				{
					transform3 = Grandpa.transform;
					grandpaStartPos12 = GrandpaStartPos3;
					goto LAB_102d0991;
				}
			}
			else
			{
				if (num5 == 2f)
				{
					if (!playerOnCellarFloor)
					{
						goto LAB_102d08e4;
					}
					goto LAB_102d08e4_e13;
				}
				else
				{
					if (num5 == 3f)
					{
						if (playerOnCellarFloor)
						{
							transform3 = Grandpa.transform;
							grandpaStartPos12 = GrandpaStartPos3;
							goto LAB_102d0991;
						}
						if (playerOnFirstFloor)
						{
							transform3 = Grandpa.transform;
							grandpaStartPos12 = GrandpaStartPos1;
							goto LAB_102d0991;
						}
						if (!playerOnSecondFloor)
						{
							if (playerOnThirdFloor)
							{
								transform3 = Grandpa.transform;
								grandpaStartPos12 = GrandpaStartPos3;
								goto LAB_102d0991;
							}
							Grandpa.SetActive(true);
							GrandpaBody.SetActive(true);
							noArrow();
							if (!GranpaIsStunned)
							{
								return;
							}
							if (!Grandpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn && !playerDead)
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
										grandpa6 = Grandpa;
										GranpaIsStunned = false;
										stunnedTimer = 0f;
										grandpa6.GetComponent<EnemyAIGrandpa>().getStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 1)
									{
										if (stunnedTimer <= 25f)
										{
											return;
										}
										grandpa7 = Grandpa;
										GranpaIsStunned = false;
										stunnedTimer = 0f;
										grandpa7.GetComponent<EnemyAIGrandpa>().getStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
									}
									else if (PlayerPrefs.GetInt("DifficultyData") == 2)
									{
										if (stunnedTimer <= 10f)
										{
											return;
										}
										grandpa8 = Grandpa;
										GranpaIsStunned = false;
										stunnedTimer = 0f;
										grandpa8.GetComponent<EnemyAIGrandpa>().getStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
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
										grandpa9 = Grandpa;
										GranpaIsStunned = false;
										stunnedTimer = 0f;
										grandpa9.GetComponent<EnemyAIGrandpa>().getStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
										Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
									}
									starsStunned.SetActive(false);
									GrandpaShotgun.tag = "granpa";
									return;
								}
							}
							if (!GranpaIsStunned)
							{
								return;
							}
							grandpa10 = Grandpa;
							GranpaIsStunned = false;
							stunnedTimer = 0f;
							grandpa10.GetComponent<EnemyAIGrandpa>().getStunned = false;
							Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
							starsStunned.SetActive(false);
							GrandpaShotgun.tag = "granpa";
							return;
						}
					}
					else
					{
						if (num5 != 4f)
						{
							goto LAB_102d09d3;
						}
						if (!playerOnCellarFloor)
						{
							goto LAB_102d08e4;
						}
					}
					transform3 = Grandpa.transform;
					grandpaStartPos12 = GrandpaStartPos4;
				}
				goto LAB_102d08e4_e14;
			LAB_102d08e4:;
				if (!playerOnFirstFloor)
				{
					if (playerOnSecondFloor)
					{
						transform3 = Grandpa.transform;
						grandpaStartPos12 = GrandpaStartPos3;
						goto LAB_102d0991;
					}
					if (!playerOnThirdFloor)
					{
						goto LAB_102d09d3;
					}
					Grandpa.transform.position = GrandpaStartPos4.position;
					Grandpa.SetActive(true);
					GrandpaBody.SetActive(true);
					noArrow();
					if (!GranpaIsStunned)
					{
						return;
					}
					if (!Grandpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn && !playerDead)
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
								grandpa11 = Grandpa;
								GranpaIsStunned = false;
								stunnedTimer = 0f;
								grandpa11.GetComponent<EnemyAIGrandpa>().getStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
							}
							else if (PlayerPrefs.GetInt("DifficultyData") == 1)
							{
								if (stunnedTimer <= 25f)
								{
									return;
								}
								grandpa12 = Grandpa;
								GranpaIsStunned = false;
								stunnedTimer = 0f;
								grandpa12.GetComponent<EnemyAIGrandpa>().getStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
							}
							else if (PlayerPrefs.GetInt("DifficultyData") == 2)
							{
								if (stunnedTimer <= 10f)
								{
									return;
								}
								grandpa13 = Grandpa;
								GranpaIsStunned = false;
								stunnedTimer = 0f;
								grandpa13.GetComponent<EnemyAIGrandpa>().getStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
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
								grandpa14 = Grandpa;
								GranpaIsStunned = false;
								stunnedTimer = 0f;
								grandpa14.GetComponent<EnemyAIGrandpa>().getStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
								Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
							}
							starsStunned.SetActive(false);
							GrandpaShotgun.tag = "granpa";
							return;
						}
					}
					if (!GranpaIsStunned)
					{
						return;
					}
					grandpa15 = Grandpa;
					GranpaIsStunned = false;
					stunnedTimer = 0f;
					grandpa15.GetComponent<EnemyAIGrandpa>().getStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
					starsStunned.SetActive(false);
					GrandpaShotgun.tag = "granpa";
					return;
				}
			LAB_102d08e4_e13:;
				transform3 = Grandpa.transform;
				grandpaStartPos12 = GrandpaStartPos2;
			LAB_102d08e4_e14:;
				goto LAB_102d0991;
			}
			goto LAB_102d0991_e15;
		LAB_102d0991:;
			transform3.position = grandpaStartPos12.position;
		LAB_102d0991_e15:;
		LAB_102d09d3:;
			Grandpa.SetActive(true);
			GrandpaBody.SetActive(true);
			noArrow();
		}
	LAB_102d0729_e12:;
		if (!GranpaIsStunned)
		{
			return;
		}
		if (!Grandpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn && !playerDead)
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
					grandpa16 = Grandpa;
					GranpaIsStunned = false;
					stunnedTimer = 0f;
					grandpa16.GetComponent<EnemyAIGrandpa>().getStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 1)
				{
					if (stunnedTimer <= 25f)
					{
						return;
					}
					grandpa17 = Grandpa;
					GranpaIsStunned = false;
					stunnedTimer = 0f;
					grandpa17.GetComponent<EnemyAIGrandpa>().getStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 2)
				{
					if (stunnedTimer <= 10f)
					{
						return;
					}
					grandpa18 = Grandpa;
					GranpaIsStunned = false;
					stunnedTimer = 0f;
					grandpa18.GetComponent<EnemyAIGrandpa>().getStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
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
					grandpa19 = Grandpa;
					GranpaIsStunned = false;
					stunnedTimer = 0f;
					grandpa19.GetComponent<EnemyAIGrandpa>().getStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
					Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
				}
				starsStunned.SetActive(false);
				GrandpaShotgun.tag = "granpa";
				return;
			}
		}
		if (!GranpaIsStunned)
		{
			return;
		}
		grandpa20 = Grandpa;
		GranpaIsStunned = false;
		stunnedTimer = 0f;
		grandpa20.GetComponent<EnemyAIGrandpa>().getStunned = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
		starsStunned.SetActive(false);
		GrandpaShotgun.tag = "granpa";
	}

	public virtual void noArrow()
	{
		Grandpa.GetComponent<EnemyAIGrandpa>().hitByGun = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().ragdollSpawn = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().huntPlayer = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().grannyIsFollow = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().seePlayer = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().waypointStop = true;
		Grandpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().enabled = true;
		Grandpa.GetComponent<EnemyAIGrandpa>().timerBed = 0f;
		Grandpa.GetComponent<EnemyAIGrandpa>().granpaSleeping = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().disableOnlyHeadFollow();
		Grandpa.GetComponent<EnemyAIGrandpa>().getStunned = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().granpaIsStunned = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
		Grandpa.GetComponent<EnemyAIGrandpa>().safeTimer = 100f;
		Grandpa.GetComponent<EnemyAIGrandpa>().navComponent.speed = 2f;
		Grandpa.GetComponent<EnemyAIGrandpa>().granpaWillShoot = false;
		granpaRagdollSpawn = false;
		RagdolltimerCount = 0f;
		starsStunned.SetActive(false);
		GranpaIsStunned = false;
		startTimer2 = false;
		haveFinishedSpawn = true;
		GrandpaShotgun.tag = "granpa";
		timerCount = 30f;
	}
}
