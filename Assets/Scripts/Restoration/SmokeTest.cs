using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Restoration test harness, not part of the original game. It does nothing unless the player is started with -smoketest:
//   "Granny 3 Decompiled.exe" -batchmode -nographics -smoketest [Menu|Scene] -logFile log.txt
// It loads that scene (or all of them), lets it run, logs every exception once and quits.
// Leave out -nographics and add -screenshots <folder> to save off-screen PNGs.
public class SmokeTest : MonoBehaviour
{
	private int errors;
	private readonly HashSet<string> seen = new HashSet<string>();
	private string shotDir;

	private static string Arg(string name)
	{
		string[] a = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(a, name);
		return i < 0 ? null : i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : "";
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (Arg("-smoketest") == null)
		{
			return;
		}
		GameObject go = new GameObject("SmokeTest");
		DontDestroyOnLoad(go);
		go.AddComponent<SmokeTest>();
	}

	private void Awake()
	{
		Application.logMessageReceived += OnLog;
	}

	// Keeps a background test silent.
	private void LateUpdate()
	{
		AudioListener.volume = 0f;
	}

	private void OnLog(string msg, string stack, LogType type)
	{
		if (type != LogType.Exception && type != LogType.Error)
		{
			return;
		}
		errors++;
		string first = stack.Split('\n')[0];
		if (seen.Add(msg + first))
		{
			Debug.Log("SMOKE ERR " + msg + " @ " + first);
		}
	}

	private IEnumerator Shot(string name)
	{
		if (string.IsNullOrEmpty(shotDir))
		{
			yield break;
		}
		yield return new WaitForEndOfFrame();
		try
		{
			Texture2D tex = RenderFrame(1280, 720);
			File.WriteAllBytes(Path.Combine(shotDir, name + ".png"), tex.EncodeToPNG());
			Debug.Log("SMOKE SHOT " + name + " avg=" + AverageColor(tex));
			Destroy(tex);
		}
		catch (Exception e)
		{
			Debug.LogWarning("SMOKE SHOT " + name + " failed: " + e.Message);
		}
	}

	private static Texture2D RenderFrame(int width, int height)
	{
		List<Camera> cams = new List<Camera>();
		foreach (Camera c in Camera.allCameras)
		{
			if (c.targetTexture == null)
			{
				cams.Add(c);
			}
		}
		cams.Sort((x, y) => x.depth.CompareTo(y.depth));
		Camera top = cams.Count > 0 ? cams[cams.Count - 1] : null;

		List<Canvas> overlays = new List<Canvas>();
		int topMask = top != null ? top.cullingMask : 0;
		if (top != null)
		{
			foreach (Canvas cv in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
			{
				if (cv.isRootCanvas && cv.isActiveAndEnabled && cv.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					overlays.Add(cv);
					cv.renderMode = RenderMode.ScreenSpaceCamera;
					cv.worldCamera = top;
					cv.planeDistance = top.nearClipPlane + 0.01f;
					// Overlay canvases ignore the culling mask, camera-space ones do not
					// (the Warning camera's mask is Nothing).
					top.cullingMask |= 1 << cv.gameObject.layer;
				}
			}
			Canvas.ForceUpdateCanvases();
		}

		RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
		RenderTexture prevActive = RenderTexture.active;
		RenderTexture.active = rt;
		GL.Clear(true, true, Color.black);
		foreach (Camera c in cams)
		{
			c.targetTexture = rt;
			c.Render();
			c.targetTexture = null;
		}
		RenderTexture.active = rt;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
		tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
		tex.Apply();
		RenderTexture.active = prevActive;
		RenderTexture.ReleaseTemporary(rt);

		foreach (Canvas cv in overlays)
		{
			cv.renderMode = RenderMode.ScreenSpaceOverlay;
		}
		if (top != null)
		{
			top.cullingMask = topMask;
		}
		return tex;
	}

	private static Color AverageColor(Texture2D tex)
	{
		Color32[] px = tex.GetPixels32();
		long r = 0, g = 0, b = 0;
		for (int i = 0; i < px.Length; i += 7)
		{
			r += px[i].r; g += px[i].g; b += px[i].b;
		}
		float n = (px.Length + 6) / 7 * 255f;
		return new Color(r / n, g / n, b / n);
	}

	// Lists what the main camera looks at: colliders and renderer bounds along a few rays, nearest first (-probe).
	private void Probe()
	{
		Camera cam = null;
		foreach (Camera c in Camera.allCameras)
		{
			Debug.Log("SMOKE CAM " + c.name + " depth=" + c.depth + " pos=" + c.transform.position + " fwd=" + c.transform.forward + " mask=" + c.cullingMask + " path=" + c.actualRenderingPath);
			cam = cam == null || c.depth < cam.depth ? c : cam;
		}
		foreach (Vector2 v in new[] { new Vector2(0.5f, 0.75f), new Vector2(0.1f, 0.7f), new Vector2(0.9f, 0.5f) })
		{
			Ray ray = cam.ViewportPointToRay(v);
			string text = Physics.Raycast(ray, out RaycastHit hit, 100f, ~0, QueryTriggerInteraction.Ignore) ? hit.collider.name + "@" + hit.distance.ToString("F2") : "none";
			List<KeyValuePair<float, string>> list = new List<KeyValuePair<float, string>>();
			foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
			{
				if (r.enabled && r.isVisible && r.bounds.IntersectRay(ray, out float d))
				{
					Material m = r.sharedMaterial;
					Texture tex = m != null && m.HasProperty("_MainTex") ? m.mainTexture : null;
					list.Add(new KeyValuePair<float, string>(d, r.name + "@" + d.ToString("F2") + " [" + (m ? m.name + "/" + m.shader.name + "/" + (tex ? tex.name + " mips>=" + (tex is Texture2D t2 ? t2.loadedMipmapLevel : 0) : "no tex") : "no mat") + " lm" + r.lightmapIndex + (r.isPartOfStaticBatch ? " batch" : "") + "]"));
				}
			}
			list.Sort((x, y) => x.Key.CompareTo(y.Key));
			Debug.Log("SMOKE PROBE " + v + " collider=" + text + " | " + string.Join(", ", list.ConvertAll(x => x.Value).GetRange(0, Mathf.Min(8, list.Count))));
		}
		Debug.Log("SMOKE QUALITY " + QualitySettings.GetQualityLevel() + " mipLimit=" + QualitySettings.globalTextureMipmapLimit);
	}

	// Before/after shots of the menus and messages with KeepPictureShape off and on (-gallery).
	private IEnumerator Gallery(string scene, string[] names)
	{
		SceneManager.LoadScene(scene);
		yield return new WaitForSecondsRealtime(4f);
		if (scene == "Scene")
		{
			FindAnyObjectByType<StartNewDay>().skipIntro();
			yield return new WaitForSecondsRealtime(22f);
		}
		foreach (string name in names)
		{
			Transform target = null;
			foreach (RectTransform t in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				target = t.name == name ? t : target;
			}
			if (target == null)
			{
				Debug.Log("SMOKE GALLERY missing " + name);
				continue;
			}
			List<GameObject> opened = new List<GameObject>();
			for (Transform t = target; t != null; t = t.parent)
			{
				if (!t.gameObject.activeSelf)
				{
					opened.Add(t.gameObject);
					t.gameObject.SetActive(true);
				}
			}
			foreach (bool off in new[] { true, false })
			{
				KeepPictureShape.Off = off;
				foreach (UnityEngine.UI.Graphic g in FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None))
				{
					g.SetVerticesDirty();
				}
				yield return new WaitForSecondsRealtime(0.4f);
				yield return Shot("ui_" + name.Trim().Replace(' ', '_') + (off ? "_before" : "_after"));
			}
			opened.ForEach(o => o.SetActive(false));
		}
		Debug.Log("SMOKE: done, errors " + errors);
		Application.Quit();
	}

	private void Report(string stage)
	{
		int mapped = 0, total = 0, badShader = 0;
		foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
		{
			total++;
			mapped += r.lightmapIndex >= 0 && r.lightmapIndex < 65534 ? 1 : 0;
			foreach (Material m in r.sharedMaterials)
			{
				if (m != null && (!m.shader.isSupported || m.shader.name == "Hidden/InternalErrorShader"))
				{
					badShader++;
				}
			}
		}
		Debug.Log("SMOKE: " + stage + " scene=" + SceneManager.GetActiveScene().name + " lightmaps=" + LightmapSettings.lightmaps.Length + " mode=" + LightmapSettings.lightmapsMode + " mapped=" + mapped + "/" + total + " badShader=" + (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null ? "not checked (no graphics)" : badShader.ToString()) + " errors=" + errors);
		foreach (NavMeshAgent a in FindObjectsByType<NavMeshAgent>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			string clip = "";
			foreach (Animation an in a.GetComponentsInChildren<Animation>())
			{
				foreach (AnimationState st in an)
				{
					clip += an.IsPlaying(st.name) ? st.name + " " : "";
				}
			}
			Debug.Log("SMOKE AGENT " + a.name + " active=" + a.isActiveAndEnabled + " pos=" + a.transform.position + " speed=" + a.speed + " vel=" + a.velocity.magnitude.ToString("F2") + " onNav=" + a.isOnNavMesh + " anim=" + clip);
		}
	}

	private IEnumerator Start()
	{
		string only = Arg("-smoketest");
		shotDir = Arg("-screenshots");
		if (!string.IsNullOrEmpty(shotDir))
		{
			Directory.CreateDirectory(shotDir);
		}
		Debug.Log("SMOKE: folder=" + Environment.CurrentDirectory + " appid file=" + File.Exists("steam_appid.txt") + " installed=" + SteamInstallGate.IsInstalled());
		Debug.Log("SMOKE: started in " + SceneManager.GetActiveScene().name + " " + only);
		if (Arg("-gallery") != null)
		{
			yield return Gallery(only, only == "Menu" ? new[] { "OptionMenuParent", "TipScreen", "LoadindScreen" }
				: new[] { "OptionBackgroundImage", "NeedPadlockKey", "ShotgunText", "GrannyIsGone_Normal_ShotText", "CantCarryMore", "DropText", "GameOverText" });
			yield break;
		}
		if (only == "" || only == "Splash")
		{
			yield return new WaitForSecondsRealtime(17f);
			Report("after splash");
		}
		if (only == "" || only == "Menu")
		{
			SceneManager.LoadScene("Menu");
			yield return new WaitForSecondsRealtime(8f);
			Report("menu 8s");
			yield return Shot("menu");
		}
		if (only == "" || only == "Scene")
		{
			SceneManager.LoadScene("Scene");
			yield return new WaitForSecondsRealtime(5f);
			StartNewDay day = FindAnyObjectByType<StartNewDay>();
			if (Arg("-skipintro") != null && day != null)
			{
				day.skipIntro();
			}
			foreach (int t in new[] { 5, 15, 30, 45 })
			{
				Report("game " + t + "s");
				yield return Shot("game_" + t);
				if (t == 45 && Arg("-probe") != null)
				{
					Probe();
				}
				yield return new WaitForSecondsRealtime(t == 5 ? 10f : 15f);
			}
			Report("game end");
		}
		Debug.Log("SMOKE: done, errors " + errors);
		Application.Quit();
	}
}
