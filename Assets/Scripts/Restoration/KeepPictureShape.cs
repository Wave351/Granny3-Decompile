using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Not part of the original game: most of its menu and HUD pictures are squeezed or stretched to fit their boxes (messages to
// 62% of their width, checkboxes 15% too wide). This draws them in their own proportions. Only the drawn picture changes:
// layouts, child objects and click areas stay where they were.
public class KeepPictureShape : BaseMeshEffect
{
	public static bool Off;

	// Messages in the middle of the screen have room beside them, so they keep their height and only get wider. Everything else
	// keeps its area, so it can't run far into its neighbours.
	private bool keepHeight;

	// One picture that labels a whole row of checkboxes (difficulty, graphic quality) has to stay lined up with them.
	private bool keepWidth;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		SceneManager.sceneLoaded += delegate
		{
			foreach (Image image in FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				if (image.type == Image.Type.Simple && !image.preserveAspect && !IsControlPart(image) && image.GetComponent<KeepPictureShape>() == null)
				{
					KeepPictureShape shape = image.gameObject.AddComponent<KeepPictureShape>();
					shape.keepHeight = HasParent(image.transform, "AllaTexter");
					shape.keepWidth = image.GetComponentsInChildren<Toggle>(true).Length >= 3;
				}
			}
		};
	}

	private static bool HasParent(Transform t, string name)
	{
		for (; t != null; t = t.parent)
		{
			if (t.name == name)
			{
				return true;
			}
		}
		return false;
	}

	// Slider handles, bars and dropdown boxes are meant to fill their space.
	private static bool IsControlPart(Image image)
	{
		return image.GetComponentInParent<Slider>(true) is Slider slider && (image.rectTransform == slider.handleRect || image.rectTransform == slider.fillRect)
			|| image.GetComponent<Dropdown>() != null || image.GetComponent<Scrollbar>() != null || image.GetComponent<ScrollRect>() != null;
	}

	public override void ModifyMesh(VertexHelper mesh)
	{
		Image image = graphic as Image;
		if (Off || !IsActive() || image == null || image.overrideSprite == null)
		{
			return;
		}
		Rect rect = image.rectTransform.rect;
		Vector2 scale = Vector2.one;
		Canvas canvas = image.canvas;
		RectTransform root = canvas != null ? canvas.rootCanvas.transform as RectTransform : null;
		for (Transform t = transform; t != null && t != root; t = t.parent)
		{
			scale = Vector2.Scale(scale, t.localScale);
		}
		float width = Mathf.Abs(rect.width * scale.x), height = Mathf.Abs(rect.height * scale.y);
		if (root == null || width < 0.01f || height < 0.01f || width > root.rect.width * 0.95f || height > root.rect.height * 0.95f)
		{
			return;
		}
		Vector2 picture = image.overrideSprite.rect.size;
		float stretch = width / height / (picture.x / picture.y);
		float wider = 1f / Mathf.Sqrt(stretch), taller = Mathf.Sqrt(stretch);
		if (keepWidth)
		{
			wider = 1f;
			taller = stretch;
		}
		else if (keepHeight && stretch < 1f)
		{
			wider = 1f / stretch;
			taller = 1f;
		}
		UIVertex vertex = default;
		for (int i = 0; i < mesh.currentVertCount; i++)
		{
			mesh.PopulateUIVertex(ref vertex, i);
			vertex.position.x = rect.center.x + (vertex.position.x - rect.center.x) * wider;
			vertex.position.y = rect.center.y + (vertex.position.y - rect.center.y) * taller;
			mesh.SetUIVertex(vertex, i);
		}
	}
}
