using UnityEngine;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Characters.FirstPerson;

// Not part of the original game: makes it look smooth on fast monitors.
// 1. The original locks the game to 60 fps whenever V-Sync is off, and the first launch turns V-Sync off. The cap now follows
//    the monitor instead. The options menu's V-Sync switch still works.
// 2. The player only moves in FixedUpdate, 75 times a second, which stutters at any other frame rate. For drawing
//    only, the player is placed part-way between the last two steps, then put back, so gameplay code never sees the difference.
[DefaultExecutionOrder(32000)]
public class SmoothFrames : MonoBehaviour
{
	// A longer step than this is a teleport (respawn, bed, balloon), not walking.
	private const float MaxStep = 0.5f;

	public static bool Paused;
	public static bool Interpolate = true;

	private static bool shifted;
	private static Transform player;
	private static Transform parent;
	private static Transform hand;
	private static Vector3 before;
	private static Vector3 step;
	private static Vector3 playerPosition;
	private static Vector3 handPosition;
	private float nextCheck;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		GameObject go = new GameObject("SmoothFrames");
		go.hideFlags = HideFlags.HideAndDontSave;
		DontDestroyOnLoad(go);
		go.AddComponent<SmoothFrames>();
		go.AddComponent<SmoothFramesStepStart>();
		SceneManager.sceneLoaded += delegate
		{
			FPSControllerNEW controller = FindAnyObjectByType<FPSControllerNEW>(FindObjectsInactive.Include);
			player = controller != null ? controller.transform : null;
			handObjectMoves holder = FindAnyObjectByType<handObjectMoves>(FindObjectsInactive.Include);
			hand = holder != null ? holder.transform : null;
			step = Vector3.zero;
			shifted = false;
		};
	}

	private void Update()
	{
		if (Paused || Time.unscaledTime < nextCheck)
		{
			return;
		}
		nextCheck = Time.unscaledTime + 0.5f;
		int vsync = PlayerPrefs.GetInt("VSyncOnOff", 1) == 1 ? 1 : 0;
		double refresh = Screen.currentResolution.refreshRateRatio.value;
		int cap = vsync == 1 ? -1 : Mathf.Max(120, Mathf.CeilToInt((float)refresh) * 2);
		if (QualitySettings.vSyncCount != vsync)
		{
			QualitySettings.vSyncCount = vsync;
		}
		if (Application.targetFrameRate != cap)
		{
			Application.targetFrameRate = cap;
		}
	}

	// Runs after every other FixedUpdate. If the player stands on something they are attached to, only their own movement counts.
	private void FixedUpdate()
	{
		step = Vector3.zero;
		if (player != null && player.parent == parent)
		{
			step = player.localPosition - before;
			if (parent != null)
			{
				step = parent.TransformVector(step);
			}
			if (step.sqrMagnitude > MaxStep * MaxStep)
			{
				step = Vector3.zero;
			}
		}
	}

	// Runs after every other LateUpdate, just before the frame is drawn. It moves the whole player, not just the camera: the
	// player's scale is 0 in depth, so nothing inside it can be moved forward or back. The item in the player's hand is a separate
	// object that follows the camera (handObjectMoves), so it has to be moved by the same amount.
	private void LateUpdate()
	{
		PutBack();
		if (!Interpolate || player == null || step == Vector3.zero)
		{
			return;
		}
		Vector3 offset = step * (1f - Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime));
		shifted = true;
		playerPosition = player.localPosition;
		player.position -= offset;
		if (hand != null)
		{
			handPosition = hand.localPosition;
			hand.position -= offset;
		}
	}

	public static void RememberStart()
	{
		if (player != null)
		{
			parent = player.parent;
			before = player.localPosition;
		}
	}

	// Called before any game code runs in the next frame, so the game never sees the shifted positions.
	public static void PutBack()
	{
		if (!shifted)
		{
			return;
		}
		shifted = false;
		if (player != null)
		{
			player.localPosition = playerPosition;
		}
		if (hand != null)
		{
			hand.localPosition = handPosition;
		}
	}
}
