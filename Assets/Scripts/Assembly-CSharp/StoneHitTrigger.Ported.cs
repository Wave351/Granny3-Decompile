// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class StoneHitTrigger
{
	private void Awake()
	{
		granny = GameObject.Find("GrannyParent");
		granpa = GameObject.Find("GranpaParent");
		gameController = GameObject.Find("GameController");
		crow = GameObject.Find("CrowParent");
		player = GameObject.Find("Player");
		Robot = GameObject.Find("SubwayRobotParent");
		Subway_window = GameObject.Find("Subway_TicketRoomWindow");
		UnityEngine.Object.Destroy(gameObject, 3f);
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		Rigidbody rigidbody = default;
		float num = default;
		float num2 = default;
		float num3 = default;
		if (other.gameObject.name == "Bip01 Head")
		{
			if (granny != null)
			{
				EnemyAIGranny enemyAIGranny = granny.GetComponent<EnemyAIGranny>();
				if (enemyAIGranny != null)
				{
					enemyAIGranny.hitByGun = true;
				}
			}
		}
		else if (other.CompareTag("granny"))
		{
			if (granny != null)
			{
				EnemyAIGranny enemyAIGranny2 = granny.GetComponent<EnemyAIGranny>();
				if (enemyAIGranny2 != null)
				{
					enemyAIGranny2.getStunned = true;
				}
			}
		}
		if (other.gameObject.name == "granpaHead")
		{
			if (granpa != null)
			{
				EnemyAIGrandpa enemyAIGrandpa = granpa.GetComponent<EnemyAIGrandpa>();
				if (enemyAIGrandpa != null)
				{
					enemyAIGrandpa.hitByGun = true;
				}
			}
		}
		else if (other.CompareTag("granpa"))
		{
			if (granpa != null)
			{
				EnemyAIGrandpa enemyAIGrandpa2 = granpa.GetComponent<EnemyAIGrandpa>();
				if (enemyAIGrandpa2 != null)
				{
					enemyAIGrandpa2.getStunned = true;
				}
			}
		}
		if (other.gameObject.name == "granpaHeadSleep")
		{
			granpa.GetComponent<EnemyAIGrandpa>().hitByGun = true;
			gameController.GetComponent<granpaKilledSleep>().granpaHitByGun();
		}
		else if (other.gameObject.tag == "granpasoffa")
		{
			granpa.GetComponent<EnemyAIGrandpa>().Sleepingtimer = 0f;
		}
		else if (other.gameObject.tag == "crownest")
		{
			crow.GetComponent<CrowControl>().CrowShot();
		}
		else
		{
			if (other.gameObject.tag == "vas")
			{
				if (hitVas)
				{
					if (other.gameObject.tag == "rat")
					{
						other.gameObject.GetComponent<ratController>().getShoot();
					}
					return;
				}
				hitVas = true;
				Vector3 position = player.transform.position;
				Vector3 position2 = other.transform.position;
				rigidbody = other.gameObject.GetComponent<Rigidbody>();
				num = position.y - position2.y;
				num2 = position.z - position2.z;
				num3 = position.x - position2.x;
			}
			else
			{
				if (other.gameObject.tag != "vas2")
				{
					if (other.gameObject.tag == "robot")
					{
						Robot.GetComponent<TicketRobotScript>().RobotGetShot();
					}
					else if (other.gameObject.name == "Subway_TicketRoomWindow")
					{
						Subway_window.GetComponent<breakGlass>().glassBreak();
					}
					if (other.gameObject.tag == "rat")
					{
						other.gameObject.GetComponent<ratController>().getShoot();
					}
					return;
				}
				if (hitVas)
				{
					if (other.gameObject.tag == "rat")
					{
						other.gameObject.GetComponent<ratController>().getShoot();
					}
					return;
				}
				hitVas = true;
				Vector3 position3 = player.transform.position;
				Vector3 position4 = other.transform.position;
				rigidbody = other.gameObject.GetComponent<Rigidbody>();
				num = position3.y - position4.y;
				num2 = position3.z - position4.z;
				num3 = position3.x - position4.x;
			}
			rigidbody.AddForce(new Vector3(-num3 * 50f, -num * 50f, -num2 * 50f));
		}
		if (other.gameObject.tag == "rat")
		{
			other.gameObject.GetComponent<ratController>().getShoot();
		}
	}
}
