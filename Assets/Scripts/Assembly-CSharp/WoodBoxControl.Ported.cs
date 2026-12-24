// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class WoodBoxControl
{
	private void Start()
	{

	}

	public void DestroyBox()
	{
		UnityEngine.Object.Instantiate(BreakBox, Box.transform.position, Box.transform.rotation);
		Box.GetComponent<Rigidbody>().isKinematic = true;
		Box.GetComponent<Collider>().enabled = false;
		Box.GetComponent<MeshRenderer>().enabled = false;
		BoxSides.SetActive(false);
		AudioSource.PlayClipAtPoint(brakeWood, Box.transform.position);
	}
}
