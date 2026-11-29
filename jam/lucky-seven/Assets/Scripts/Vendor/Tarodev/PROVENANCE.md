# Tarodev Ultimate 2D Controller provenance

Vendored from [Matthew-J-Spencer/Ultimate-2D-Controller](https://github.com/Matthew-J-Spencer/Ultimate-2D-Controller), MIT License.

- Pinned upstream commit: `31b4ee189ed3e0e7ff85ce09db276bda96903d3e`
- Upstream files: `Scripts/PlayerController.cs`, `Scripts/ScriptableStats.cs`
- Copyright: 2022 Matthew Spencer.
- Upstream license in `LICENSE` (preserved verbatim).
- Do not vendor `PlayerAnimator.cs`: it depends on particle and animator prefab references that this game does not supply.
- Local modifications: runtime configuration for generated levels, safe respawn motion reset, scaled capsule grounding, squirrel gliding gravity, and corrected inspector Range.
- These files compile as part of the `LuckySeven.Runtime` assembly because they are stored underneath `Assets/Scripts/`.
- The controller uses the legacy Unity Input Manager `Horizontal`, `Vertical`, `Jump` inputs. Unity project's input settings must supply them.
- The gameplay code in `LuckyGlade.cs` belongs to Lucky Seven and configures the controller, game UI, world-state gates and collectible rules.

The MIT license requires preservation of its copyright and license text in copies/substantial portions, including distributable source projects.
