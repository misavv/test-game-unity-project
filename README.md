# Test Game — Recovered Unity Project

Recovered from `Test game.apk` (Unity 2022.3.41f1, IL2CPP, arm64-v8a).

## What's inside

- `Assets/` — scenes, prefabs, meshes, textures, audio, materials, shaders, and recovered C# scripts
- `Packages/manifest.json` — package manifest from the build
- `ProjectSettings/` — project settings recovered from `globalgamemanagers` / assets
- `_Recovery/AuxiliaryFiles/` — dumped game assemblies from the metadata (`GameAssemblies/`) and `path_id_map.json`
- `_Recovery/global-metadata.dat` — rebuilt, decrypted IL2CPP metadata (version 31.1) from the encrypted APK metadata

## Recovery notes

- The APK's `global-metadata.dat` was encrypted by GuardingPearSoftware OPS Obfuscator's global metadata protection. It was decrypted by reversing the patched loader in `libil2cpp.so` (`0x13bb550`): the custom 0x168-byte header is XORed with `(i + 6)`, and each of the seven protected sections has its own `(i + C) & 0xFF` XOR stream. The plaintext tables were then reassembled into a standard v31.1 metadata file.
- Assets and scenes were exported with AssetRipper 2.1.0.
- Script names and members are obfuscated (OPS Obfuscator); C# bodies are decompiled stubs/IL2CPP reconstructions — behaviour lives in `libil2cpp.so`, not the exported scripts.
- `Assets/Scripts/` contains 668 recovered `.cs` files across `Assembly-CSharp` and the game's script assemblies.
- The nine scenes recovered: `main scene`, `Heaven`, `household`, `courtyard`, `lair`, `monument`, `book`, `tiling`, `kids party`, `FUcked scene`.

## Large assets not stored in git

GitHub rejects individual files over 100 MB. Five `LightProbes.asset` files from the largest scenes exceed that limit (`courtyard`, `household`, `kids party`, `main scene`, `monument`) and are published as GitHub Release assets in the [`large-assets` release](https://github.com/misavv/test-game-unity-project/releases/tag/large-assets). To restore them, download the release assets and place each file back at:

- `Assets/Scenes/courtyard/LightProbes.asset`
- `Assets/Scenes/household/LightProbes.asset`
- `Assets/Scenes/kids party/LightProbes.asset`
- `Assets/Scenes/main scene/LightProbes.asset`
- `Assets/Scenes/monument/LightProbes.asset`

The scenes load without them; Unity will fall back to default lighting.
