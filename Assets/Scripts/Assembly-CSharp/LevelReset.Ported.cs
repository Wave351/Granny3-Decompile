// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public partial class LevelReset
{
	public void OnPointerClick(PointerEventData data)
	{
		Scene value = default;
		value = default;
		value = SceneManager.GetSceneAt(0);
		SceneManager.LoadScene(value.name);
	}
}
