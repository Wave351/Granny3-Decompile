using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

// Restoration benchmark, not part of the original game. It does nothing unless the player is started with -perftest:
//   "Granny 3 Decompiled.exe" -batchmode -perftest [quality 0-2] -logFile log.txt
// It measures the game loop without rendering, then renders the main camera off-screen at 1080p from fixed spots around the
// house. A development build also lists the most expensive profiler markers.
[DefaultExecutionOrder(31000)]
public class PerfTest : MonoBehaviour
{
	private const int Width = 1920, Height = 1080;
	private static readonly string[] Counters = { "Draw Calls Count", "SetPass Calls Count", "Shadow Casters Count", "Triangles Count" };
	private RenderTexture target;
	private Texture2D pixel;
	private Camera cam;
	private Vector3? view;
	private CharacterController walker;
	private Vector3 walkDirection;
	private float lastAlong, shortest, longestStep;
	private int steps;
	private float yaw;
	private readonly List<Vector3> spots = new List<Vector3>();

	private static string Arg(string name)
	{
		string[] a = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(a, name);
		return i < 0 ? null : i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : "";
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (Arg("-perftest") == null && Arg("-perfloop") == null)
		{
			return;
		}
		GameObject go = new GameObject("PerfTest");
		DontDestroyOnLoad(go);
		go.AddComponent<PerfTest>();
	}

	// Walks the player forward in FixedUpdate, as the game does.
	private void FixedUpdate()
	{
		if (walker != null)
		{
			walker.Move(walkDirection * 4f * Time.fixedDeltaTime);
			float along = Vector3.Dot(walker.transform.position, walkDirection);
			if (steps++ > 1)
			{
				shortest = Mathf.Min(shortest, along - lastAlong);
				longestStep = Mathf.Max(longestStep, along - lastAlong);
			}
			lastAlong = along;
		}
	}

	// How evenly the drawn camera moves while walking at a constant speed: 0% is perfectly smooth.
	private IEnumerator WalkSmoothness(string label, bool interpolate)
	{
		SmoothFrames.Interpolate = interpolate;
		walker = FindAnyObjectByType<UnityStandardAssets.Characters.FirstPerson.FPSControllerNEW>().GetComponent<CharacterController>();
		Camera main = Camera.allCameras.First(c => c.name == "Main Camera");
		walkDirection = Vector3.forward;
		steps = 0;
		shortest = 99f;
		longestStep = 0f;
		float room = 0f;
		for (int i = 0; i < 16; i++)
		{
			Vector3 d = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward;
			float free = Physics.SphereCast(walker.bounds.center, 0.3f, d, out RaycastHit hit, 20f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 20f;
			if (free > room)
			{
				room = free;
				walkDirection = d;
			}
		}
		List<float> speeds = new List<float>();
		handObjectMoves holder = FindAnyObjectByType<handObjectMoves>(FindObjectsInactive.Include);
		Renderer item = holder.transform.Find("TeddyHand").GetComponent<Renderer>();
		item.gameObject.SetActive(true);
		List<Vector3> held = new List<Vector3>();
		Vector3 last = Vector3.zero;
		float lastTime = -1f;
		Camera.CameraCallback record = c =>
		{
			if (c == main)
			{
				if (lastTime >= 0f)
				{
					speeds.Add(Vector3.Dot(c.transform.position - last, walkDirection) / (Time.time - lastTime));
				}
				// Where the item is really drawn, seen from the camera.
				held.Add((Vector3)item.localToWorldMatrix.GetColumn(3) - (Vector3)c.cameraToWorldMatrix.GetColumn(3));
				last = c.transform.position;
				lastTime = Time.time;
			}
		};
		Vector3 start = walker.transform.position;
		yield return new WaitForSeconds(0.1f);
		Camera.onPreRender += record;
		yield return new WaitForSeconds(Mathf.Clamp((room - 1f) / 4f, 0.2f, 1.5f));
		Camera.onPreRender -= record;
		walker.enabled = false;
		walker.transform.position = start;
		walker.enabled = true;
		walker = null;
		float mean = speeds.Average();
		float deviation = Mathf.Sqrt(speeds.Average(v => (v - mean) * (v - mean)));
		Debug.Log("PERF WALK " + label + ": speed " + mean.ToString("F2") + " m/s, unevenness " + (deviation / mean * 100f).ToString("F0") + "%, frames " + speeds.Count + ", frames standing still " + speeds.Count(v => v < 0.01f) + ", free " + room.ToString("F1") + " m, real steps " + shortest.ToString("F4") + "-" + longestStep.ToString("F4") + " m");
		held.RemoveRange(0, held.Count / 4);
		Debug.Log("PERF HELD " + label + ": item moves " + (held.Max(v => (v - held[0]).magnitude) * 1000f).ToString("F2") + " mm against the camera, biggest jump between frames " + (held.Skip(1).Select((v, i) => (v - held[i]).magnitude).Max() * 1000f).ToString("F2") + " mm");
		item.gameObject.SetActive(false);
		SmoothFrames.Interpolate = true;
		yield return new WaitForSeconds(0.3f);
	}

	private void LateUpdate()
	{
		AudioListener.volume = 0f;
		if (view != null && cam != null)
		{
			cam.transform.SetPositionAndRotation(view.Value, Quaternion.Euler(0f, yaw, 0f));
		}
	}

	// Measures the real, on-screen game loop: frame times, and how long the CPU and GPU were busy (-perfloop).
	private IEnumerator Measure(string label, float seconds)
	{
		List<float> times = new List<float>();
		FrameTiming[] timing = new FrameTiming[1];
		double cpu = 0, render = 0, gpu = 0;
		int timed = 0, gc = GC.CollectionCount(0);
		float end = Time.realtimeSinceStartup + seconds;
		yield return null;
		while (Time.realtimeSinceStartup < end)
		{
			yield return null;
			times.Add(Time.unscaledDeltaTime * 1000f);
			FrameTimingManager.CaptureFrameTimings();
			if (FrameTimingManager.GetLatestTimings(1, timing) == 1)
			{
				timed++;
				cpu += timing[0].cpuMainThreadFrameTime;
				render += timing[0].cpuRenderThreadFrameTime;
				gpu += timing[0].gpuFrameTime;
			}
		}
		times.Sort();
		int n = times.Count;
		float average = times.Average();
		timed = Mathf.Max(1, timed);
		Debug.Log("PERF REAL " + label + ": " + (1000f / average).ToString("F0") + " fps, median " + times[n / 2].ToString("F1") + " ms, 99% " + times[n * 99 / 100].ToString("F1") + " ms, worst " + times[n - 1].ToString("F0") + " ms, over 25 ms: " + times.Count(t => t > 25f) + "/" + n
			+ " | main " + (cpu / timed).ToString("F1") + ", render thread " + (render / timed).ToString("F1") + ", gpu " + (gpu / timed).ToString("F1") + " ms | GCs " + (GC.CollectionCount(0) - gc)
			+ " | " + SceneManager.GetActiveScene().name + " " + string.Join("/", Camera.allCameras.Select(c => c.name)) + " lights " + FindObjectsByType<Light>(FindObjectsSortMode.None).Count(l => l.enabled)
			+ " | " + Screen.width + "x" + Screen.height + " q" + QualitySettings.GetQualityLevel() + " vsync " + QualitySettings.vSyncCount + " cap " + Application.targetFrameRate + " timeScale " + Time.timeScale);
	}

#if UNITY_STANDALONE_WIN
	[DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindowW(string type, string title);
	[DllImport("user32.dll")] private static extern bool PostMessageW(IntPtr window, uint message, IntPtr w, IntPtr l);
	[DllImport("user32.dll")] private static extern int GetWindowLongW(IntPtr window, int index);
	[DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

	private static void Window(string label, IntPtr window)
	{
		int style = GetWindowLongW(window, -16);
		RectTransform canvas = FindObjectsByType<Canvas>(FindObjectsSortMode.None).First(c => c.isRootCanvas).transform as RectTransform;
		Debug.Log("PERF WINDOW " + label + ": " + Screen.width + "x" + Screen.height + " " + Screen.fullScreenMode + ", title bar " + ((style & 0xC00000) == 0xC00000) + ", resizable border " + ((style & 0x40000) != 0) + ", camera " + Camera.allCameras[0].pixelWidth + "x" + Camera.allCameras[0].pixelHeight + ", menu canvas " + canvas.rect.width.ToString("F0") + "x" + canvas.rect.height.ToString("F0"));
	}

	private static void PressF11(IntPtr window)
	{
		PostMessageW(window, 0x100, (IntPtr)0x7A, (IntPtr)0x00570001);
		PostMessageW(window, 0x101, (IntPtr)0x7A, unchecked((IntPtr)(int)0xC0570001));
	}

	// Presses F11 and drags the window size through Windows itself (-windowtest).
	private IEnumerator WindowTest()
	{
		SceneManager.LoadScene("Menu");
		yield return new WaitForSecondsRealtime(4f);
		IntPtr window = FindWindowW("UnityWndClass", Application.productName);
		Window("start", window);
		PressF11(window);
		yield return new WaitForSecondsRealtime(1.5f);
		Window("after F11", window);
		foreach (Vector2Int size in new[] { new Vector2Int(1000, 800), new Vector2Int(1500, 700) })
		{
			SetWindowPos(window, IntPtr.Zero, 60, 60, size.x, size.y, 0x14);
			yield return new WaitForSecondsRealtime(1f);
			Window("resized to " + size.x + "x" + size.y + " outside", window);
		}
		PressF11(window);
		yield return new WaitForSecondsRealtime(1.5f);
		Window("F11 again", window);
		PressF11(window);
		yield return new WaitForSecondsRealtime(1.5f);
		Window("F11 a third time", window);
		PressF11(window);
		yield return new WaitForSecondsRealtime(1f);
		Debug.Log("PERF done");
		Application.Quit();
	}
#endif

	// Points one of the game's "what am I looking at" rays at an object, from in front of it or above it.
	private static bool Aim(Transform ray, string name, LayerMask mask)
	{
		foreach (Collider target in FindObjectsByType<Collider>(FindObjectsSortMode.None).Where(c => c.name == name))
		{
			for (int i = 0; i < 72; i++)
			{
				Vector3 from = Quaternion.Euler(-15f - 15f * (i / 24), i % 24 * 15f, 0f) * Vector3.forward * 2f;
				ray.position = target.bounds.center + from;
				ray.rotation = Quaternion.LookRotation(-from);
				if (Physics.Raycast(ray.position, ray.forward, out RaycastHit hit, 4.5f, mask) && hit.collider == target)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Opens and plays the piano, and tries the safe without and with its key (-usetest). Silent: the volume is 0.
	private IEnumerator UseTest()
	{
		AudioListener.volume = 0f;
		SceneManager.LoadScene("Scene");
		yield return new WaitForSecondsRealtime(4f);
		FindAnyObjectByType<StartNewDay>().skipIntro();
		yield return new WaitForSecondsRealtime(16f);
		Transform ray = new GameObject("TestRay").transform;
		OpenDoorsSystem doors = FindAnyObjectByType<OpenDoorsSystem>();
		PickUpSystem items = FindAnyObjectByType<PickUpSystem>();
		doors.doorRay = ray.gameObject;
		bool aimed = Aim(ray, "PianoLucka", doors.layerMask);
		GameObject lid = GameObject.Find("PianoLucka");
		Quaternion closed = lid.transform.localRotation;
		yield return null;
		yield return null;
		Debug.Log("PERF USE piano lid: aimed " + aimed + ", hand button " + doors.openDoorButton.activeSelf);
		doors.openTheDoor = true;
		yield return new WaitForSeconds(2f);
		Debug.Log("PERF USE piano lid: now " + lid.name + ", turned " + Quaternion.Angle(closed, lid.transform.localRotation).ToString("F0") + " degrees, sound " + Describe(doors.pianoOpenLjud));
		doors.openTheDoor = false;
		aimed = Aim(ray, "PlayPianoColl", doors.layerMask);
		yield return null;
		yield return null;
		AudioSource speaker = doors.GetComponent<AudioSource>();
		speaker.Stop();
		Debug.Log("PERF USE piano keys: aimed " + aimed + ", hand button " + doors.openDoorButton.activeSelf + ", playing " + speaker.isPlaying);
		doors.openTheDoor = true;
		yield return new WaitForSeconds(0.3f);
		Debug.Log("PERF USE piano keys: playing " + speaker.isPlaying + ", Granny's noise trigger " + doors.GrannyHearPianoSound.activeSelf + ", sound " + Describe(doors.playPianoLjud));
		yield return new WaitForSeconds(1f);
		EnemyAIGranny granny = FindAnyObjectByType<EnemyAIGranny>(FindObjectsInactive.Include);
		Debug.Log("PERF USE piano keys: Granny heard it " + granny.grannyHearObject + ", noise spots " + GameObject.FindGameObjectsWithTag("noiseobject").Length);

		items.SeeRay = ray.gameObject;
		aimed = Aim(ray, "Safedoor", items.layerMask);
		yield return null;
		yield return null;
		bool ready = items.readyPickUp;
		items.pickUp = true;
		yield return null;
		yield return null;
		Debug.Log("PERF USE safe without key: aimed " + aimed + ", ready " + ready + ", message " + items.NeedSafekeyText.activeSelf);
		yield return new WaitForSeconds(3.5f);
		Debug.Log("PERF USE safe without key: message gone after 3 s " + !items.NeedSafekeyText.activeSelf);
		items.gameController.GetComponent<InventorySystem>().handsafekey = true;
		items.pickUp = true;
		yield return new WaitForSeconds(1f);
		Debug.Log("PERF USE safe with key: key in the lock " + items.safekeyInPlace.activeSelf);
		Debug.Log("PERF done");
		Application.Quit();
	}

	private static string Describe(AudioClip clip)
	{
		return clip == null ? "MISSING" : clip.name + " " + clip.length.ToString("F2") + " s";
	}

	private IEnumerator RealLoop()
	{
		Application.runInBackground = true;
#if UNITY_STANDALONE_WIN
		if (Arg("-windowtest") != null)
		{
			yield return WindowTest();
			yield break;
		}
#endif
		if (Arg("-usetest") != null)
		{
			yield return UseTest();
			yield break;
		}
		Debug.Log("PERF " + SystemInfo.graphicsDeviceType + " real loop, " + Screen.currentResolution);
		if (Arg("-walkonly") != null)
		{
			SceneManager.LoadScene("Scene");
			yield return new WaitForSecondsRealtime(4f);
			FindAnyObjectByType<StartNewDay>().skipIntro();
			yield return new WaitForSecondsRealtime(16f);
			yield return WalkSmoothness("smoothing off", false);
			yield return WalkSmoothness("smoothing on", true);
			Uncap();
			Application.targetFrameRate = 60;
			yield return WalkSmoothness("60 fps, smoothing off", false);
			yield return WalkSmoothness("60 fps, smoothing on", true);
			Debug.Log("PERF done");
			Application.Quit();
			yield break;
		}
		yield return Measure("splash", 4f);
		SceneManager.LoadScene("Menu");
		yield return Measure("menu start", 3f);
		yield return Measure("menu", 4f);
		SceneManager.LoadScene("Scene");
		yield return Measure("scene start", 4f);
		for (int i = 0; i < 4; i++)
		{
			yield return Measure("intro " + i, 4f);
		}
		StartNewDay day = FindAnyObjectByType<StartNewDay>();
		if (day != null)
		{
			day.skipIntro();
		}
		for (int i = 0; i < 4; i++)
		{
			yield return Measure("after intro " + i, 4f);
		}
		SmoothFrames.Paused = false;
		yield return Measure("cell, player's settings", 4f);
		yield return WalkSmoothness("player's cap, smoothing off", false);
		yield return WalkSmoothness("player's cap, smoothing on", true);
		Uncap();
		Application.targetFrameRate = 60;
		yield return WalkSmoothness("60 fps, smoothing off (original)", false);
		yield return WalkSmoothness("60 fps, smoothing on", true);
		Uncap();
		yield return Measure("cell uncapped", 4f);
		cam = Camera.allCameras.OrderBy(c => c.depth).First(c => c.name == "Main Camera");
		FindSpots();
		for (int i = 0; i < spots.Count; i++)
		{
			view = spots[i];
			yaw = i * 90f;
			yield return Measure("room " + spots[i], 2f);
		}
		view = null;
		Debug.Log("PERF done");
		Application.Quit();
	}

	private static void Uncap()
	{
		SmoothFrames.Paused = true;
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = -1;
	}

	private void Sync()
	{
		RenderTexture previous = RenderTexture.active;
		RenderTexture.active = target;
		pixel.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
		RenderTexture.active = previous;
	}

	private void FindSpots()
	{
		// Evenly spread points on the NavMesh, at eye height; the same every run.
		NavMeshTriangulation nav = NavMesh.CalculateTriangulation();
		List<Vector3> all = new List<Vector3>();
		for (int i = 0; i + 2 < nav.indices.Length; i += 3)
		{
			Vector3 center = (nav.vertices[nav.indices[i]] + nav.vertices[nav.indices[i + 1]] + nav.vertices[nav.indices[i + 2]]) / 3f + Vector3.up * 1.6f;
			if (Physics.Raycast(center, Vector3.up, 6f, ~0, QueryTriggerInteraction.Ignore) && center.x > -12f && center.x < 32f && center.z > -8f && center.z < 34f)
			{
				all.Add(center);
			}
		}
		spots.Add(cam.transform.position);
		while (spots.Count < 12 && all.Count > 0)
		{
			Vector3 best = all[0];
			float bestDistance = -1f;
			foreach (Vector3 p in all)
			{
				float d = spots.Min(s => (s - p).sqrMagnitude);
				if (d > bestDistance)
				{
					bestDistance = d;
					best = p;
				}
			}
			spots.Add(best);
		}
	}

	private IEnumerator RenderAll(string label, bool perSpot)
	{
		Uncap();
		Vector3 position = cam.transform.position;
		Quaternion rotation = cam.transform.rotation;
		double sumCpu = 0, sumTotal = 0, worst = 0;
		long[] sums = new long[Counters.Length];
		for (int s = 0; s < spots.Count; s++)
		{
			double cpu = 0, total = 0;
			ProfilerRecorder[] recorders = Counters.Select(c => ProfilerRecorder.StartNew(ProfilerCategory.Render, c)).ToArray();
			for (int yaw = 0; yaw < 4; yaw++)
			{
				yield return null;
				cam.transform.SetPositionAndRotation(spots[s], Quaternion.Euler(0f, yaw * 90f, 0f));
				cam.targetTexture = target;
				cam.Render();
				Sync();
				Stopwatch watch = Stopwatch.StartNew();
				for (int i = 0; i < 6; i++)
				{
					cam.Render();
				}
				cpu += watch.Elapsed.TotalMilliseconds / 6;
				Sync();
				total += watch.Elapsed.TotalMilliseconds / 6;
				cam.targetTexture = null;
				cam.transform.SetPositionAndRotation(position, rotation);
				yield return null;
				for (int i = 0; i < recorders.Length; i++)
				{
					sums[i] += recorders[i].LastValue / 7;
				}
			}
			foreach (ProfilerRecorder r in recorders)
			{
				r.Dispose();
			}
			sumCpu += cpu / 4;
			sumTotal += total / 4;
			worst = Math.Max(worst, total / 4);
			if (perSpot)
			{
				Debug.Log("PERF   spot " + s + " " + spots[s] + " main " + (cpu / 4).ToString("F2") + " ms, finished " + (total / 4).ToString("F2") + " ms");
			}
		}
		int n = spots.Count;
		string counts = string.Join(", ", Counters.Select((c, i) => c.Replace(" Count", "") + " " + sums[i] / (n * 4)));
		Debug.Log("PERF RENDER " + label + ": main " + (sumCpu / n).ToString("F2") + " ms, finished " + (sumTotal / n).ToString("F2") + " ms, worst spot " + worst.ToString("F2") + " ms | " + counts);
	}

	private IEnumerator Loop(string label)
	{
		Uncap();
		yield return null;
		Stopwatch watch = Stopwatch.StartNew();
		int frames = Time.frameCount, gc = GC.CollectionCount(0);
		float longest = 0f;
		while (watch.Elapsed.TotalSeconds < 4)
		{
			yield return null;
			longest = Mathf.Max(longest, Time.unscaledDeltaTime);
		}
		frames = Time.frameCount - frames;
		Debug.Log("PERF LOOP " + label + ": " + (watch.Elapsed.TotalMilliseconds / frames).ToString("F2") + " ms per frame without rendering, longest " + (longest * 1000f).ToString("F1") + " ms, GCs " + (GC.CollectionCount(0) - gc) + ", fixed step " + Time.fixedDeltaTime);
	}

	private IEnumerator Markers()
	{
		if (!Debug.isDebugBuild)
		{
			yield break;
		}
		List<ProfilerRecorderHandle> handles = new List<ProfilerRecorderHandle>();
		ProfilerRecorderHandle.GetAvailable(handles);
		List<KeyValuePair<string, ProfilerRecorder>> list = new List<KeyValuePair<string, ProfilerRecorder>>();
		foreach (ProfilerRecorderHandle h in handles)
		{
			ProfilerRecorderDescription d = ProfilerRecorderHandle.GetDescription(h);
			if (d.UnitType == ProfilerMarkerDataUnit.TimeNanoseconds)
			{
				list.Add(new KeyValuePair<string, ProfilerRecorder>(d.Name, new ProfilerRecorder(h, 1, ProfilerRecorderOptions.Default)));
			}
		}
		foreach (KeyValuePair<string, ProfilerRecorder> p in list)
		{
			p.Value.Start();
		}
		foreach (bool render in new[] { false, true })
		{
			double[] sums = new double[list.Count];
			const int frames = 120;
			for (int f = 0; f < frames; f++)
			{
				if (render)
				{
					cam.targetTexture = target;
					cam.Render();
					cam.targetTexture = null;
				}
				yield return null;
				for (int i = 0; i < sums.Length; i++)
				{
					sums[i] += list[i].Value.LastValue;
				}
			}
			foreach (int i in Enumerable.Range(0, sums.Length).OrderByDescending(x => sums[x]).Take(60))
			{
				Debug.Log("PERF MARK " + (render ? "render " : "loop ") + (sums[i] / frames / 1e6).ToString("F3") + " ms " + list[i].Key);
			}
		}
		foreach (KeyValuePair<string, ProfilerRecorder> p in list)
		{
			p.Value.Dispose();
		}
	}

	private IEnumerator Toggles()
	{
		Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.enabled).ToArray();
		Debug.Log("PERF LIGHTS " + string.Join(", ", lights.GroupBy(l => l.type + "/" + l.shadows + "/" + l.renderMode).Select(g => g.Key + " x" + g.Count())));
		ShadowQuality shadows = QualitySettings.shadows;
		QualitySettings.shadows = ShadowQuality.Disable;
		yield return RenderAll("no shadows", false);
		QualitySettings.shadows = shadows;

		Array.ForEach(lights, l => l.enabled = false);
		yield return RenderAll("no lights", false);
		Array.ForEach(lights, l => l.enabled = true);

		MonoBehaviour[] effects = cam.GetComponents<MonoBehaviour>().Where(b => b.enabled && b.GetType().Name.Contains("PostProcessing")).ToArray();
		Array.ForEach(effects, b => b.enabled = false);
		yield return RenderAll("no post effects (" + effects.Length + ")", false);
		Array.ForEach(effects, b => b.enabled = true);

		ParticleSystemRenderer[] particles = FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None).Where(r => r.enabled).ToArray();
		Array.ForEach(particles, r => r.enabled = false);
		yield return RenderAll("no particles (" + particles.Length + ")", false);
		Array.ForEach(particles, r => r.enabled = true);

		Renderer[] fog = FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && (r.name.StartsWith("Fog") || r.name.StartsWith("LAv") || (r.sharedMaterial != null && r.sharedMaterial.shader.name.Contains("Fog")))).ToArray();
		Array.ForEach(fog, r => r.enabled = false);
		yield return RenderAll("no fog meshes (" + fog.Length + ")", false);
		Array.ForEach(fog, r => r.enabled = true);

		RenderTexture full = target;
		target = new RenderTexture(Width / 4, Height / 4, 24, RenderTextureFormat.ARGB32) { antiAliasing = full.antiAliasing };
		yield return RenderAll("quarter size", false);
		target = full;
	}

	private IEnumerator Start()
	{
		if (Arg("-perfloop") != null)
		{
			yield return RealLoop();
			yield break;
		}
		SceneManager.LoadScene("Scene");
		yield return new WaitForSecondsRealtime(5f);
		StartNewDay day = FindAnyObjectByType<StartNewDay>();
		if (day != null)
		{
			day.skipIntro();
		}
		yield return new WaitForSecondsRealtime(20f);
		if (int.TryParse(Arg("-perftest"), out int quality))
		{
			QualitySettings.SetQualityLevel(quality, true);
		}
		int samples = Mathf.Max(1, QualitySettings.antiAliasing);
		target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = samples };
		pixel = new Texture2D(1, 1, TextureFormat.RGB24, false);
		cam = Camera.allCameras.OrderBy(c => c.depth).First(c => c.name == "Main Camera");
		Debug.Log("PERF " + SystemInfo.graphicsDeviceType + ", quality " + QualitySettings.names[QualitySettings.GetQualityLevel()] + ", MSAA " + samples + ", cameras " + string.Join("/", Camera.allCameras.Select(c => c.name)));
		FindSpots();
		int own = 0;
		Camera.CameraCallback count = c => own++;
		Camera.onPreRender += count;
		yield return Loop("start");
		Camera.onPreRender -= count;
		Debug.Log("PERF cameras drawn by the loop itself: " + own);
		yield return RenderAll("warm-up", false);
		yield return RenderAll("all", true);
		if (Arg("-toggles") != null)
		{
			yield return Toggles();
			yield return RenderAll("all again", false);
		}
		yield return Markers();
		Debug.Log("PERF done");
		Application.Quit();
	}
}
