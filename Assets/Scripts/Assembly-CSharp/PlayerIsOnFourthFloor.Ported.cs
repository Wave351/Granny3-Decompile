// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class PlayerIsOnFourthFloor
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			GameController.GetComponent<grannyRestartReal>().playerOnCellarFloor = false;
			GameController.GetComponent<granpaRestartReal>().playerOnCellarFloor = false;
			GameController.GetComponent<grannyRestartReal>().playerOnFirstFloor = false;
			GameController.GetComponent<granpaRestartReal>().playerOnFirstFloor = false;
			GameController.GetComponent<grannyRestartReal>().playerOnSecondFloor = false;
			GameController.GetComponent<granpaRestartReal>().playerOnSecondFloor = false;
			GameController.GetComponent<grannyRestartReal>().playerOnThirdFloor = false;
			GameController.GetComponent<granpaRestartReal>().playerOnThirdFloor = false;
		}
	}
}
