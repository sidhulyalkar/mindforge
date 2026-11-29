# Open-source game-system integration audit

Updated: November 29, 2026.

## Decision

Rather than building every mechanics system from scratch, Lucky Seven uses a **working, public 2D platformer controller** with explicit license and pinned upstream revision, adapting only the animal-specific parts.

| Candidate | Evidence | Decision |
|---|---|---|
| [Tarodev Ultimate 2D Controller](https://github.com/Matthew-J-Spencer/Ultimate-2D-Controller) | MIT license in repo, tested demo published by author, coyote/buffer and acceleration in source; pin `31b4ee189ed3e0e7ff85ce09db276bda96903d3e` | **Vendored** original `PlayerController.cs` and `ScriptableStats.cs` with MIT license; small local squirrel-specific diff |
| [University of Games 2D Platformer Toolkit](https://github.com/universityofgames/2d-platformer-toolkit) | Modular camera, checkpoints and pickups, but README specifies **Unity 6000.0+**, while Lucky Seven targets 2022.3; no root LICENSE appeared in inspected file list | **Do not copy** until version compatibility and redistribution license are verified |
| [Brackeys 2D Character Controller](https://github.com/Brackeys/2D-Character-Controller) | Public example; README says based on Unity's legacy Standard Assets | **Do not copy** without provenance and license review; mixing two locomotion motors adds risk |
| Existing Mindforge `NeuralEvent v2` | Versioned event contract, quality and calibration semantics; same owner | Reuse **interface shape**, not pre-existing boss/level scenes |

## Exact code reuse

Vendored in `Assets/Scripts/Vendor/Tarodev`:

- `PlayerController.cs`: upstream jump buffering, coyote timing, acceleration/deceleration, frame input, gravity shaping, collision checks and movement application.
- `ScriptableStats.cs`: upstream tuning asset, plus two locally added glide parameters.
- `LICENSE`: complete upstream MIT text, including copyright.
- `PROVENANCE.md`: upstream revision and local modifications.

New Lucky Seven code:

- `LuckyGlade.cs`: procedural forest scene and creature appearance, locomotion configuration, gate/bridge/seed placement, camera and game loop. **No longer has a bespoke player-motion FixedUpdate**.
- `LuckyWorldRules.cs`: testable independent sense-gating and collection invariants.
- `LuckyBrainGate.cs` / `LuckyUdpBridge.cs`: native EEG-derived event authority; no raw EEG in game.
- Editor/PlayMode tests and scene builder.
  
## Integration boundaries

1. Tarodev owns run, jump, grounding and glide velocity. No second script writes Rigidbody velocity except an explicit death/finish reset.
2. The BCI state controls environmental affordances, never fast motor movement. Future animal abilities are adapter modules, not modifications to the decoder.
3. Gate colliders must stay closed for the wrong sense even if the squirrel glides over a platform. Gates temporarily stay open if an in-progress transition would overlap the player's collider.
4. Keyboard mode is labelled a demo, not a fake neural success.
5. License text must remain when distributing the source project. Third-party code and upstream commit must be credited in public documentation.
6. Reuse code, not a proprietary game's art, level design, names or soundtrack.

## Unfinished technical gates

- **Not run:** actual Unity 2022.3 compile/import, test runner, WebGL player build.
- **Not run:** real hardware display timing, classification, gaze/artifact controls.
- **Still needed:** proper palette-independent sense cues, tutorial, forgiving ledges, playtest metrics, audio/animation and gamepad usability.
- **Validation first:** verify the Tarodev legacy-input axes (`Horizontal`, `Vertical`, `Jump`) exist in the generated Unity project; if missing, add explicit settings rather than suppress runtime warnings.

### Practical next reusable systems

Adopt one subsystem at a time, only with verified licenses and reproducible import on Unity 2022.3: Cinemachine for camera composition, then a checkpoint save system, then a lightweight game state/event bus. **Do not** import an entire unrelated game into the project.
