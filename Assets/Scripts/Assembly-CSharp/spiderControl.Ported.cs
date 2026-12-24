// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class spiderControl
{
	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		Animator animator = spider2AnimHolder.gameObject.GetComponent<Animator>();
		spider2AnimHolder = animator;
		animator.Play("run");
		sound.SetActive(true);
		int n = UnityEngine.Random.Range(5, 90);
		transform.eulerAngles = new Vector3(transform.eulerAngles.x, (float)n, transform.eulerAngles.z);
		walkStop = (float)UnityEngine.Random.Range(2, 15);
	}

	private void FixedUpdate()
	{
		RaycastHit hit = default;
		transform.Translate(0f, 0f, Time.deltaTime * speed);
		if (seWall)
		{
			float num = SeWalltimer;
			timer = Time.deltaTime + timer;
			float num2 = Time.deltaTime + num;
			SeWalltimer = num2;
			if (20f < num2)
			{
				safeJump();
			}
		}
		if (waitTime < timer)
		{
			timer = 0f;
			seWall = false;
			transform.eulerAngles = new Vector3(transform.eulerAngles.x, rotateDegrees * 90f, transform.eulerAngles.z);
			speed = 3f;
			if (!seWall)
			{
				spider2AnimHolder.Play("run");
				sound.SetActive(true);
				Walking = true;
			}
			else
			{
				spider2AnimHolder.Play("idle");
				sound.SetActive(false);
				Walking = false;
				Walktimer = 0f;
			}
		}
		if (!Physics.Raycast(checkWallsForward.transform.position, checkWallsForward.transform.forward, out hit, 0.2f))
		{
			if (!Physics.Raycast(checkWallsRight.transform.position, checkWallsRight.transform.forward, out hit, 0.2f))
			{
				if (!Physics.Raycast(checkWallsLeft.transform.position, checkWallsLeft.transform.forward, out hit, 0.2f))
				{
					bool flag = !seWall;
					if (flag)
					{
						spider2AnimHolder.Play("run");
						sound.SetActive(true);
					}
					else
					{
						spider2AnimHolder.Play("idle");
						sound.SetActive(false);
						Walktimer = 0f;
					}
					Walking = flag;
					if (flag)
					{
						float num3 = Time.deltaTime + Walktimer;
						Walktimer = num3;
						if (walkStop < num3)
						{
							Walktimer = 0f;
							int n = UnityEngine.Random.Range(5, 90);
							transform.eulerAngles = new Vector3(transform.eulerAngles.x, (float)n, transform.eulerAngles.z);
							waitTime = (float)UnityEngine.Random.Range(2, 8);
							rotateDegrees = (float)n;
						}
					}
					return;
				}
			}
		}
		if (hit.collider == null)
		{
			seWall = false;
			speed = 3f;
			spider2AnimHolder.Play("run");
			sound.SetActive(true);
			Walking = true;
		}
		else
		{
			seWall = true;
			speed = 0f;
			spider2AnimHolder.Play("idle");
			sound.SetActive(false);
			Walking = false;
			Walktimer = 0f;
			int n2 = UnityEngine.Random.Range(5, 90);
			transform.eulerAngles = new Vector3(transform.eulerAngles.x, (float)n2, transform.eulerAngles.z);
			waitTime = (float)UnityEngine.Random.Range(2, 8);
			rotateDegrees = (float)n2;
			walkStop = (float)UnityEngine.Random.Range(2, 15);
		}
		bool flag2 = !seWall;
		if (flag2)
		{
			spider2AnimHolder.Play("run");
			sound.SetActive(true);
		}
		else
		{
			spider2AnimHolder.Play("idle");
			sound.SetActive(false);
			Walktimer = 0f;
		}
		Walking = flag2;
		if (flag2)
		{
			float num4 = Time.deltaTime + Walktimer;
			Walktimer = num4;
			if (walkStop < num4)
			{
				Walktimer = 0f;
				int n3 = UnityEngine.Random.Range(5, 90);
				transform.eulerAngles = new Vector3(transform.eulerAngles.x, (float)n3, transform.eulerAngles.z);
				waitTime = (float)UnityEngine.Random.Range(2, 8);
				rotateDegrees = (float)n3;
			}
		}
	}

	private void rotating()
	{
		int n = UnityEngine.Random.Range(5, 90);
		transform.eulerAngles = new Vector3(transform.eulerAngles.x, (float)n, transform.eulerAngles.z);
		waitTime = (float)UnityEngine.Random.Range(2, 8);
		rotateDegrees = (float)n;
		walkStop = (float)UnityEngine.Random.Range(2, 15);
	}

	private void playerNear()
	{
		transform.eulerAngles = new Vector3(transform.eulerAngles.x, rotateDegrees * 90f, transform.eulerAngles.z);
		speed = 3f;
		seWall = false;
		spider2AnimHolder.Play("run");
		sound.SetActive(true);
		Walktimer = 0f;
		Walking = true;
	}

	private void safeJump()
	{
		Rigidbody rigidbody = GetComponent<Rigidbody>();
		rigidbody.linearVelocity = rigidbody.linearVelocity + Vector3.up * 5f;
		Rigidbody rigidbody2 = GetComponent<Rigidbody>();
		rigidbody2.linearVelocity = rigidbody2.linearVelocity + Vector3.forward * 10f;
		SeWalltimer = 0f;
		transform.eulerAngles = new Vector3(transform.eulerAngles.x, rotateDegrees * 90f, transform.eulerAngles.z);
		speed = 3f;
		seWall = false;
		spider2AnimHolder.Play("run");
		sound.SetActive(true);
		Walktimer = 0f;
		Walking = true;
		sound2.SetActive(true);
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			transform.eulerAngles = new Vector3(transform.eulerAngles.x, rotateDegrees * 90f, transform.eulerAngles.z);
			speed = 3f;
			seWall = false;
			spider2AnimHolder.Play("run");
			sound.SetActive(true);
			Walktimer = 0f;
			Walking = true;
		}
		if (other.gameObject.tag != "golv")
		{
			if (other.gameObject.tag != "balkong")
			{
				if (other.gameObject.tag != "resetfloor")
				{
					if (other.gameObject.tag != "objectresetfloor")
					{
						return;
					}
				}
				transform.position = objectResetPos.position;
				return;
			}
		}
		transform.eulerAngles = new Vector3(0f, transform.eulerAngles.y, 0f);
		if (other.gameObject.tag != "resetfloor")
		{
			if (other.gameObject.tag != "objectresetfloor")
			{
				return;
			}
		}
		transform.position = objectResetPos.position;
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "golv")
		{
			if (other.gameObject.tag != "balkong")
			{
				if (other.gameObject.tag != "concrete")
				{
					return;
				}
			}
		}
		transform.eulerAngles = new Vector3(0f, transform.eulerAngles.y, 0f);
	}
}
