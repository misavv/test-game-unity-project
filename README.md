# Test Game — Recovered Unity Project

Recovered from `Test game.apk` (Unity 2022.3.41f1, IL2CPP, arm64-v8a).

## What's inside

- `Assets/` — scenes, prefabs, meshes, textures, audio, materials, shaders, and recovered C# scripts
- `Packages/manifest.json` — package manifest from the build
- `ProjectSettings/` — project settings recovered from `globalgamemanagers` / assets
- `_Recovery/AuxiliaryFiles/` — dumped game assemblies from the metadata (`GameAssemblies/`) and `path_id_map.json`
- `_Recovery/global-metadata.dat` — rebuilt, decrypted IL2CPP metadata (version 31.1) from the encrypted APK metadata
- `_Recovery/Test game.apk` — original APK, stored via Git LFS (`git lfs pull` after cloning)

## Recovery notes

- The APK's `global-metadata.dat` was encrypted by GuardingPearSoftware OPS Obfuscator's global metadata protection. It was decrypted by reversing the patched loader in `libil2cpp.so` (`0x13bb550`): the custom 0x168-byte header is XORed with `(i + 6)`, and each of the seven protected sections has its own `(i + C) & 0xFF` XOR stream. The plaintext tables were then reassembled into a standard v31.1 metadata file.
- Assets and scenes were exported with AssetRipper 2.1.0.
- Script names and members are obfuscated (OPS Obfuscator); C# bodies are decompiled stubs/IL2CPP reconstructions — behaviour lives in `libil2cpp.so`, not the exported scripts.
- `Assets/Scripts/` contains 668 recovered `.cs` files across `Assembly-CSharp` and the game's script assemblies.
- The nine scenes recovered: `main scene`, `Heaven`, `household`, `courtyard`, `lair`, `monument`, `book`, `tiling`, `kids party`, `FUcked scene`.

## Current status (tested in Unity 6000.5.2f1)

Compile fixes applied so the project builds cleanly:

- Stripped `[NotObfuscatedCause]` attributes (the original build had OPS strip them; keeping them caused duplicate-attribute errors because the shipped attribute disallows multiples).
- Renamed collisions created by decompilation: `bh.ot<a>` generic parameter, `fh.key` field/method name clash, `Svyaz.Realtime.cmw` property/method clash.
- Removed the invalid `-PrivateImplementationDetails-.../-` generated data file.
- Renamed the six unreferenced placeholder scripts whose `namespace Svyaz.Realtime` collided with the `Svyaz.Realtime` MonoBehaviour class.

Play-mode test of `main scene` (batchmode): the scene opens with 35 roots, 61 transforms, 28 MonoBehaviours, 14 renderers, 1 camera, 1 light, 6 audio sources, 1 canvas. Eight seconds of play mode ran with no runtime exceptions from game scripts. One component on `GorillaPlayer` still reports `The referenced script on this Behaviour is missing` (guid `62e1ea8082d0f8ca6cfaf0160f51aec4`, not exported by AssetRipper).

What works vs the real game:

- Works: scene geometry, prefabs, meshes, materials, textures, audio clips, colliders, animation controllers, UI canvas, and component references to the 93 exported MonoBehaviour scripts. The scene renders statically and the editor Play button runs.
- Not working: all game logic. 535 of 668 `.cs` files are tiny stubs and every method body is empty or `return default/null`. No player locomotion, no Svyaz/Normal.Realtime networking, no tag-game rules, no mod menu, no OPS runtime behaviour.
- Not working: VR/XR. The recovered `ProjectSettings` has no XR Plug-in Management settings and `Packages/manifest.json` has no XR/InputSystem/TextMeshPro packages; the plugin DLLs are present but no OpenXR/Oculus loader is configured, so it runs flat in the editor.
- Not working: the five `LightProbes.asset` files above are absent from the working tree unless downloaded from the release.

## Large assets not stored in git

GitHub rejects individual files over 100 MB. Five `LightProbes.asset` files from the largest scenes exceed that limit (`courtyard`, `household`, `kids party`, `main scene`, `monument`) and are published as GitHub Release assets in the [`large-assets` release](https://github.com/misavv/test-game-unity-project/releases/tag/large-assets). To restore them, download the release assets and place each file back at:

- `Assets/Scenes/courtyard/LightProbes.asset`
- `Assets/Scenes/household/LightProbes.asset`
- `Assets/Scenes/kids party/LightProbes.asset`
- `Assets/Scenes/main scene/LightProbes.asset`
- `Assets/Scenes/monument/LightProbes.asset`

The scenes load without them; Unity will fall back to default lighting.
