// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class TicketRobotEyes
{
	private void Start()
	{

	}

	private void Update()
	{
		RaycastHit hit = default;
		Vector3 vector3 = Eye1.transform.TransformDirection(Vector3.forward);
		Vector3 vector32 = Eye2.transform.TransformDirection(Vector3.forward);
		if (Physics.Raycast(Eye1.transform.position, vector3, out hit, 100f))
		{
			UnityEngine.Debug.DrawRay(Eye1.transform.position, vector3, new Color(1f, 0.92156863f, 0.015686275f, 1f));
			if (hit.collider.gameObject.tag == "Player")
			{
				Robot.GetComponent<TicketRobotScript>().SeePlayer = true;
				startTime = true;
			}
		}
		if (Physics.Raycast(Eye2.transform.position, vector32, out hit, 100f))
		{
			UnityEngine.Debug.DrawRay(Eye2.transform.position, vector32, new Color(1f, 0.92156863f, 0.015686275f, 1f));
			if (hit.collider.gameObject.tag == "Player")
			{
				Robot.GetComponent<TicketRobotScript>().SeePlayer = true;
				startTime = true;
				SeeTimer = 0f;
			}
		}
		if (startTime)
		{
			float num = Time.deltaTime + SeeTimer;
			SeeTimer = num;
			if (Pause < num)
			{
				startTime = false;
				SeeTimer = 0f;
				Robot.GetComponent<TicketRobotScript>().SeePlayer = false;
			}
		}
	}
}
