# Dedemit Ujikom — Agent Guide

## Unity project
- Unity 6 (6000.0.32f1), URP project, no namespaces
- Scenes: `Assets/Scenes/Menu.unite` (main menu) → `SampleScene.unite` (gameplay)
- MCP: `com.coplaydev.unity-mcp` installed, server at `http://127.0.0.1:8080/mcp`
- Scripts in `Assets/Script/`, no subfolders except `Jumpscare/`

## Player setup
- Uses **CharacterController** (NOT Rigidbody). Never add Rigidbody to player.
- `PlayerSpawner` runs at `[DefaultExecutionOrder(100)]` — **last** — so it doesn't get overwritten by other Start() calls
- Ensure `SaveSystem.LoadPlayer` is called with CC disabled, or not called at all (it sets `transform.position` directly)
- Camera is child of Player at `(0, 1.6, 0)` with `MouseLook` script
- `gravity = -9.81` (not -19.81)
- `PlayerSetup.cs` has `[ExecuteInEditMode]` + `[ContextMenu("Auto Setup Player")]`

## Common gotchas
- **Floor collider**: CharacterController only collides with BoxCollider, SphereCollider, CapsuleCollider, or **Convex** MeshCollider. Non-convex MeshCollider = player falls through.
- **CC.center matters**: `PlayerSetup` sets `center = (0,1,0)`. Any position calculation must account for this: `bottomY = pos.y + center.y - height/2`.
- **`SaveSystem.LoadPlayer` teleports**: Sets `transform.position` directly. Disable CC before calling, re-enable after.
- **`execute_code` Cache**: CodeDom compiler caches assemblies. Call via `GetMethod("Generate").Invoke(mg, null)` to force fresh compile.
- **`SceneManager.LoadScene("SceneName")`** — scene names are `"Menu"` and `"SampleScene"` (no `.unity` extension)
- **RESUME** (from MainMenu) loads `SampleScene` but does NOT call `LoadPlayer` — position comes from scene editor + PlayerSpawner
- **NEW GAME** calls `SaveSystem.ClearSave()` then loads `SampleScene`

## UI conventions
- Each system creates its own Canvas programmatically in Start() (HealthCanvas, StaminaCanvas, PauseCanvas)
- Buttons: gray background, blood red text
- Hearts: `♥` symbol, top-center, configurable font/size via `HealthSystem.cs`
- Stamina bar: gray fill erodes left-to-right, visible while sprinting/recovering, hides at 100%

## EnemyAI
- CharacterController-based (no NavMesh/Rigidbody)
- Y-locked: saves `fixedY` at Start, reapplies every frame
- Transform-based pathfinding toward player
- Auto-finds player by tag `"Player"`
- `EnemyFix.cs` removes Rigidbody + ensures CapsuleCollider + CharacterController
- `EnemyPhysicsFix.cs` is an alternative using Rigidbody (not compatible with EnemyAI)

## Save system
- `SaveSystem.cs` — static class, JSON via PlayerPrefs key `"PlayerSaveData"`
- `SaveSystem.SavePlayer(Transform player, Transform camera)` — saves position + rotation
- `SaveSystem.LoadPlayer(Transform player, Transform camera)` — loads position and applies via `transform.position`
- `SaveSystem.HasSaveData()` — used to show/hide RESUME button in main menu
- `SaveSystem.ClearSave()` — called on NEW GAME
- Mouse sensitivity stored in `PlayerPrefs.GetFloat("MouseSensitivity", 100f)`

## Context menu helpers (right-click component in Inspector)
| Script | Menu Item |
|--------|-----------|
| `PlayerSetup` | Auto Setup Player / Check Setup Status |
| `CameraFix` | Fix Camera Now / Check Camera Status |
| `EnemyFix` | Check Enemy Setup |
| `EnemyPhysicsFix` | Check Physics Status / Teleport to Ground |

## Wall prefab (maze)
- `THEREALDIDINGMF.prefab`: root scale `(0.5,0.5,0.5)`, child mesh localScale `(4.20,5.00,0.50)`, child localPosition `(-0.48,-0.12,-0.88)`
- Parent scale calculation: `desiredSize / baseSize` where `baseSize = rend.bounds.size` at parent scale (1,1,1)
- Compensate for child offset: `wall.transform.position = desiredCenter - (rend.bounds.center - wall.transform.position)`
- Use `BoxCollider` or convex `MeshCollider` for walls — CC won't collide with non-convex MeshColliders

## Deprecation notes
- `Object.FindObjectsOfType<T>()` → use `Object.FindObjectsByType<T>(FindObjectsSortMode.None)`
- `Object.FindObjectOfType<T>()` → use `Object.FindFirstObjectByType<T>()` or `Object.FindAnyObjectByType<T>()`
