# WizWorld Unity handoff

The editor is open on the saved `Assets/Academy/Scenes/ForgottenPassage.unity`. This work covers the hillside, breakable glass, courtyard, and hall. The browser build and publishing remain with Claude.

## What changed

All project paths below are relative to `Assets/Academy/`.

- `Editor/Build/OutsideGlass.cs` came from the earlier run. I retained the 104 separate pieces, their individual pivots, the lamp, the central blocker and both bank guards. The existing shatter sequence still receives the shard transforms.
- `Shaders/Crystal.shader` uses the earlier obsidian branch. I filtered the inner veins at screen resolution, adjusted the highlights and roughness, and added a narrow warm sky reflection. Other crystal materials keep the original branch.
- `Editor/Build/OutsideBuild.cs` calls the new scenery builders, sets up their materials, and adjusts the glass intensity, colour grading and hall lighting. The route, guide stops, climb points, hidden panel, exit and collision surfaces retain their original positions.
- `Editor/Build/OutsideMasonry.cs` generates bevelled blocks, chipped stones and curved mouldings in batches by material. They are decorative meshes over the existing colliders.
- `Editor/Build/OutsideBanks.cs` places layered mossy rock scans, loose stones, ferns, shrubs, guard walls and broken towers. It gives distant banks and grass cells distance limits. It uses the project's existing models.
- `Editor/Build/OutsideCourt.cs` adds flagstones, rails, broken upper courses, buttresses and tracery around the three arches. The centre remains open for the hidden panel.
- `Editor/Build/OutsideGallery.cs` builds the dark stone and ivory floor with brass inlay, recessed arches, illuminated niches, ceiling coffers, hanging coronas, a circular window and the exit tunnel.
- `Editor/Build/OutsideInspect.cs` extends the earlier editor checks with shader errors, collider dimensions, bank guards and ledge counts.
- The existing `Chapter.Build` routine regenerated the scene, mesh and material assets, and reflection probes. New materials include `Stone/Ridge`, `Stone/Dressed`, `Stone/Serpentine` and `Prop/AmberGlass`. The usual scene rebuild can also rewrite unrelated generated assets. No gameplay scripts, spell UI, flight code, voices or sound were edited during this handoff.

## Editor checks

The final C# refresh reloaded successfully. The scene builder returned `level saved, renderers 8243`. After the stills, the editor reported `dirty False`. The materials checked on Academy/Crystal, Academy/Stone and Academy/Prop reported no shader errors.

- In 21 hillside views the highest estimated visible count was **2,637,265 triangles**. In three hall views it was **263,770**. These are frustum estimates for the respective zone at 16:9 and LOD bias 2. They exclude occlusion and do not include other zones, characters, shadows or extra render passes. The first version with scanned banks had peaked at 3,175,476. The final scene limits distant rock and grass rendering.
- One lamp on the hillside and 19 in the hall. The glass blocker measured 10.2 × 7 × 0.7 m. Both side guards, ten ledge colliders for the two climbs, the glow, and the closed panel were present. The guide had 21 outside and 5 inside stops, with the original stops at 16 and 20.
- The [reverse view](pictures/vault_check.jpg) shows the new inner arch covering the sky gaps seen from the aisle. Check the high corners again from directly under the threshold, where very small slivers may still show.

## Pictures

- [Six views before](pictures/before_1.jpg) and [the same views after](pictures/after_1.jpg)
- [Climbing route and both ledges](pictures/after_2.jpg)
- [Courtyard and hall from several positions](pictures/after_3.jpg)
- [Glass](pictures/after_4.jpg), [hall](pictures/after_5.jpg) and [ruined wall](pictures/after_6.jpg) at 1600 × 900

## Still to check

- The approach still shows smooth patches of turf. Repeated rock shapes and stone courses can be visible at close range. The gold lines and narrow glass edges can shimmer at small resolutions. The hall has a deliberately dark exit.
- These were editor stills on the desktop renderer. I did not enter Play Mode, start the game, or make a player build. I could not test the professor's timing, actual climbing and collisions, attempts to bypass the glass, flying shards, the panel reveal, the exit trigger, or the scene in WebGPU. The decorative meshes do not add collision. Check close contact on the banks and at the side rails.
- Check distant foliage transitions in motion, the shadow atlas, first-draw cost and frame time in a browser. The editor showed a warning about reducing punctual light shadow resolution for the atlas. The triangle estimates do not measure draw time.
- No asset or package download is needed. The lighting and material references were public images of [coastal ruins](https://www.gamer.org/comprehensive-walkthrough-for-henriettas-hideaway/) and [vault interiors](https://thenerdstash.com/how-to-open-treasure-vaults-in-hogwarts-legacy/). No reference imagery or models were imported.
