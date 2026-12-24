# Granny 3 — Decompile

A Unity project of **Granny 3** by DVloper, rebuilt from the shipped Steam game (version 1.3). See the [Steam store page](https://store.steampowered.com/app/1707550/).

The released game was compiled with IL2CPP, so its C# scripts weren't in the files. They were rebuilt from Ghidra pseudocode of `GameAssembly.dll` and the Il2CppDumper metadata, using the assets AssetRipper exported. The restored logic is in 520 `.Ported.cs` files. The project compiles with 0 errors and builds as a Windows game.

> This is an unofficial fan project for study and preservation. It isn't affiliated with DVloper. All game content belongs to its owners. Please buy the game on Steam.

## Just want to play it?

Download `Granny3Decompile-v1.0.0-Windows.zip` from the [latest release](../../releases/latest), unzip it, and run `Granny 3 Decompiled.exe`.

**You need to own Granny 3 and have it installed through Steam.** The build checks your Steam libraries for it on startup and closes with a message if it isn't installed.

## What's in this repo

| Path | Contents |
| --- | --- |
| `Assets/1_Scenes` | `SplashScreen`, `Menu` and `Scene` (the game), with their Bakery lightmaps |
| `Assets/Scripts/Assembly-CSharp` | Game scripts. `Foo.cs` keeps the original serialized fields and GUID; `Foo.Ported.cs` holds the restored logic as a `partial` class |
| `Assets/Scripts/Restoration` | Not from the original: the Steam check, the lightmap restore, the frame smoothing, the F11 window switch, the UI picture shape fix, small port helpers, a headless smoke test and a benchmark |
| `Assets/Scripts/Assembly-CSharp/com/ootii` | The ootii Bone Controller runtime (head tracking), shared with the Chapter Two decompile |
| `Assets/Plugins` | `Assembly-CSharp-firstpass` (Steamworks.NET and Standard Assets) and the native Steam libraries |
| `Assets/BakeryVolumes` | Bakery light volumes, rebuilt from the original game data |
| `Assets/Editor` | Build script |
| `ProjectSettings`, `Packages` | Unity settings and package list |

Everything is in git, including textures, meshes, audio and sprites, so a clone opens as a complete project.

## Setup

1. Install **Unity 6000.5.5f1** exactly. (The original game used Unity 6000.0.68f1; this project was upgraded.)
2. Clone this repo, or download it as a zip.
3. Open the folder in Unity 6000.5.5f1. The first import takes a while.
4. Open `Assets/1_Scenes/Menu.unity` and press Play.

The Steam check is skipped in the editor. Don't copy in your own AssetRipper export: a fresh export gives the files different GUIDs, so scenes and materials can't find them.

## Building

```
Unity.exe -batchmode -quit -projectPath <this folder> -executeMethod CodexBuild.BuildWindows -logFile build.log
```

The game is built to `../../Build/Granny 3 Decompiled.exe`, using the Mono backend and the original game's icon.

## Differences from the original

- **Mono instead of IL2CPP**, 64-bit instead of 32-bit.
- **Shaders.** AssetRipper only exports placeholder shaders, so they were replaced with source versions or rewritten. `Tzar/Advanced Vertical Fog` is an approximation.
- **Baked lighting.** `BakeryRuntimeRestore` reapplies the lightmaps and light volumes on scene load. The scenes have no lighting data asset, so two settings matter: keep lightmap shader stripping on **Custom** in the Graphics settings, and lightmap encoding on **Normal** (the build script sets that one). Otherwise the walls lose their baked light. The default reflection is set to an empty custom one, because Unity's own fallback adds a grey-blue tint.
- **Window.** The game starts in borderless full screen. F11 switches to a resizable window and back.
- **Smoother on fast monitors.** The original caps the game at 60 fps when V-Sync is off, which is also what the first launch sets. The cap is now twice the monitor's refresh rate. The player still moves 75 times a second, but `SmoothFrames` draws the steps in between, so walking no longer stutters. Gameplay speed is unchanged.
- **Undistorted menus and messages.** The original squeezes or stretches most of its UI pictures to fit their boxes. `KeepPictureShape` draws them in their own proportions without moving any layout or click area.
- **Direct3D 11** is used first, as in the original; it was faster here than Unity's default, Direct3D 12.
- **Sprites.** AssetRipper lost the transparent padding on 125 UI sprites. It was restored from the original data.
- **Code taken from elsewhere.** Steamworks.NET, Post Processing v1 and other third-party code comes from upstream or from the Chapter Two decompile. 25 game and asset-pack classes identical in Chapter Two use that port.
- **Left as empty stubs**, because no scene uses them: GPU Instancer, the InstantOC scripts (`IOCcam`, `IOChud`, `IOClight`, `IOClod`), `BoidController` and `AdjustTimeScale`.
