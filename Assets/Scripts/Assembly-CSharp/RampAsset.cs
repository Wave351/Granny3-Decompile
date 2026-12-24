using UnityEngine;

[CreateAssetMenu]
public partial class RampAsset : ScriptableObject
{
	public Gradient gradient;

	public int size;

	public bool up;

	public bool overwriteExisting;
}
