// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class laser
{
	private void Start()
	{
		lr = GetComponent<LineRenderer>();
		Bob = GameObject.Find("BobParent");
		Buck = GameObject.Find("BuckParent");
		Granny = GameObject.Find("GrannyParent");
		Granpa = GameObject.Find("GranpaParent");
		Player = GameObject.Find("Player");
	}

	private void Update()
	{
		RaycastHit hit = default;
		lr.SetPosition(0, transform.position);
		if (Physics.Raycast(transform.position, transform.forward, out hit))
		{
			if (hit.collider)
			{
				lr.SetPosition(1, hit.point);
				if (hit.collider.gameObject.tag == "bob")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.tag == "buck")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.tag == "Player")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "spine1")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "hip.R")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "hip.L")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "forearm.R")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "forearm.L")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "head")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "shin.R")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.name == "shin.L")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.tag == "granny")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
				}
				if (hit.collider.gameObject.tag == "granpa")
				{
					Explosion.SetActive(true);
					Laser.SetActive(false);
					return;
				}
			}
		}
		else
		{
			lr.SetPosition(1, transform.forward * 50f);
		}
	}
}
