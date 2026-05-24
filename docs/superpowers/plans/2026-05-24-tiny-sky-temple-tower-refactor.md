# Tiny Sky Temple — Tower Refactor Implementation Plan

> **For agentic workers:** This plan is executed in a HYBRID workflow, not a standard testable codebase.
> - **Claude writes** the C# scripts directly to `TinySkyTemple/Assets/Scripts/` (exact files below).
> - **Unity AI Assistant** does scene work: building GameObjects, attaching components, wiring Inspector references, materials, camera, lighting, build settings. Copy the fenced `UNITY AI PROMPT` blocks into the Unity Assistant.
> - **The user verifies** each phase in Unity Play mode (no automated test framework exists in this prototype; verification = manual Play-mode checks).
> - **Checkpoints** = save the scene (Cmd+S) + optional git commit (Phase 0).
> Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rebuild the prototype from "floating platforms + rotating bridge" into a 2-floor Monument Valley-style tower where the player taps a destination and walks a waypoint path, and a rotating staircase connects the route to the glowing exit. iOS-first, portrait, touch.

**Architecture:** Waypoint graph with dynamic edges. Walkable points are `Waypoint` nodes with static neighbor lists; a `RotatingSection` toggles one dynamic edge (`W_rotTop ⇢ W_exit`) when rotated to the connected angle. A central `TapInputHandler` raycasts taps (New Input System pointer, works for mouse + touch) and dispatches to either rotate the section or move the player. `PathfindingMover` runs BFS over currently-active edges and walks the player through the path positions (including Y, so it climbs).

**Tech Stack:** Unity, URP, C#, New Input System (`UnityEngine.InputSystem`), orthographic isometric camera.

---

## Waypoint Graph (Level 1)

```text
W_exit          頂層平台，發光出口（固定）
   ⇢  動態邊（RotatingSection 在正確角度時開啟）
W_rotTop        旋轉樓梯頂端（旋轉段的子物件，跟著轉）
   |  固定邊
W_rotEntry      旋轉樓梯底端 = 旋轉軸心（旋轉段子物件，但在軸心上故不位移）
   |  固定邊
W_start         底層平台，小人起點（固定）
```

- Fixed edges: `W_start—W_rotEntry`, `W_rotEntry—W_rotTop`
- Dynamic edge: `W_rotTop—W_exit` (toggled by `RotatingSection`)
- The rotating section's pivot (transform origin) MUST sit at `W_rotEntry`, so the stair swings its top (`W_rotTop`) around a fixed base. Only the connected angle docks `W_rotTop` against `W_exit`.

## File Structure

| File | Responsibility | Action |
|---|---|---|
| `TinySkyTemple/Assets/Scripts/Waypoint.cs` | A walkable node; static + dynamic neighbors | Create |
| `TinySkyTemple/Assets/Scripts/PathfindingMover.cs` | BFS pathfind + walk player along path | Create (replaces `PlayerMover.cs`) |
| `TinySkyTemple/Assets/Scripts/RotatingSection.cs` | Rotate 90° on tap; toggle dynamic edge at connected angle | Create (replaces `RotatingBridge.cs`) |
| `TinySkyTemple/Assets/Scripts/WaypointClickable.cs` | Marker linking a platform collider to its target Waypoint | Create (replaces `ClickableTile.cs`) |
| `TinySkyTemple/Assets/Scripts/TapInputHandler.cs` | Read tap, raycast, dispatch rotate/move | Create |
| `TinySkyTemple/Assets/Scripts/ExitTrigger.cs` | Exit feedback (pulse, particles, UI) | Keep unchanged |
| `TinySkyTemple/Assets/Scripts/PlayerMover.cs` | — | Delete after PathfindingMover works |
| `TinySkyTemple/Assets/Scripts/RotatingBridge.cs` | — | Delete after RotatingSection works |
| `TinySkyTemple/Assets/Scripts/ClickableTile.cs` | — | Delete after WaypointClickable works |

---

## Phase 0: Safety Net (optional but recommended)

### Task 0: Initialize git so Unity AI scene edits are reversible

**Files:** Create `TinySkyTemple/.gitignore`

- [ ] **Step 1: Create a Unity .gitignore**

Create `TinySkyTemple/.gitignore`:

```gitignore
[Ll]ibrary/
[Tt]emp/
[Oo]bj/
[Bb]uild/
[Bb]uilds/
[Ll]ogs/
[Uu]serSettings/
.vscode/
.DS_Store
*.csproj
*.sln
```

- [ ] **Step 2: Init and first commit**

```bash
cd TinySkyTemple
git init
git add Assets ProjectSettings Packages .gitignore
git commit -m "chore: snapshot prototype before tower refactor"
```

Expected: a commit created with the current (v1) state, so any Unity AI change can be rolled back with `git checkout -- .`.

---

## Phase 1: Project Config — iOS / Portrait / Touch

### Task 1: Set platform, orientation, and confirm input system

**Files:** ProjectSettings (handled by Unity AI)

- [ ] **Step 1: Run this in Unity AI**

```text
UNITY AI PROMPT:
Configure this project for an iOS-first portrait prototype:
1. Set the active build target to iOS (if the iOS module is installed; if not, report that and leave it on the current target).
2. In Player Settings, set Default Orientation to "Portrait" (not auto-rotation).
3. Confirm the project is using the New Input System (Active Input Handling = "Input System Package" or "Both"). If it is set to "Input Manager (Old)", switch it to "Both".
4. In the Game view, add/select a portrait aspect ratio resolution that matches an iPhone (e.g., 1170 x 2532, iPhone 13/14) so I can preview the framing.
Report exactly what you changed.
```

- [ ] **Step 2: Verify**

In Unity: Game view is portrait, Player Settings shows Portrait orientation, Edit > Project Settings > Player > Active Input Handling includes the Input System Package. Report back before continuing.

---

## Phase 2: Write the C# Scripts (Claude writes these directly)

> These are written to disk by Claude. After they compile in Unity (no Console errors), proceed. If Unity reports a compile error, fix the script before moving on.

### Task 2: Create `Waypoint.cs`

**Files:** Create `TinySkyTemple/Assets/Scripts/Waypoint.cs`

- [ ] **Step 1: Write the file**

```csharp
using System.Collections.Generic;
using UnityEngine;

// A walkable node in the level graph.
// Static neighbors are always connected. Dynamic neighbors are toggled at
// runtime by a RotatingSection when it reaches its connected angle.
public class Waypoint : MonoBehaviour
{
    [Tooltip("Always-connected neighbors. Add the other endpoint on BOTH waypoints to keep edges bidirectional.")]
    public List<Waypoint> neighbors = new List<Waypoint>();

    private readonly HashSet<Waypoint> activeDynamic = new HashSet<Waypoint>();

    public void SetDynamicNeighbor(Waypoint other, bool connected)
    {
        if (other == null) return;
        if (connected) activeDynamic.Add(other);
        else activeDynamic.Remove(other);
    }

    public IEnumerable<Waypoint> CurrentNeighbors()
    {
        foreach (var n in neighbors)
            if (n != null) yield return n;
        foreach (var n in activeDynamic)
            if (n != null) yield return n;
    }
}
```

- [ ] **Step 2: Verify it compiles**

In Unity, wait for recompile. Expected: no Console errors mentioning `Waypoint`.

### Task 3: Create `WaypointClickable.cs`

**Files:** Create `TinySkyTemple/Assets/Scripts/WaypointClickable.cs`

- [ ] **Step 1: Write the file**

```csharp
using UnityEngine;

// Attach to a platform's collider. Links the tapped surface to the Waypoint
// the player should walk to.
public class WaypointClickable : MonoBehaviour
{
    public Waypoint waypoint;
}
```

- [ ] **Step 2: Verify it compiles** — no Console errors.

### Task 4: Create `PathfindingMover.cs`

**Files:** Create `TinySkyTemple/Assets/Scripts/PathfindingMover.cs`

- [ ] **Step 1: Write the file**

```csharp
using System.Collections.Generic;
using UnityEngine;

// Walks the player smoothly along a waypoint path found via BFS over the
// currently-active edges. Captures world positions at request time, so it
// respects whatever rotation state the level is in when the tap happens.
public class PathfindingMover : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public Waypoint startWaypoint;

    private Waypoint current;
    private readonly Queue<Vector3> pathQueue = new Queue<Vector3>();
    private bool isMoving;
    private Vector3 targetPos;

    void Start()
    {
        current = startWaypoint;
        if (current != null)
            transform.position = current.transform.position;
    }

    void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            transform.position = targetPos;
            if (pathQueue.Count > 0)
                targetPos = pathQueue.Dequeue();
            else
                isMoving = false;
        }
    }

    // Tap a destination waypoint. If reachable on the current graph, walk there.
    public void MoveTo(Waypoint destination)
    {
        if (current == null || destination == null || isMoving) return;

        List<Waypoint> path = FindPath(current, destination);
        if (path == null) return; // unreachable: do nothing

        pathQueue.Clear();
        for (int i = 1; i < path.Count; i++) // index 0 is current position
            pathQueue.Enqueue(path[i].transform.position);

        if (pathQueue.Count > 0)
        {
            targetPos = pathQueue.Dequeue();
            isMoving = true;
            current = destination;
        }
    }

    private List<Waypoint> FindPath(Waypoint from, Waypoint to)
    {
        var queue = new Queue<Waypoint>();
        var cameFrom = new Dictionary<Waypoint, Waypoint>();
        queue.Enqueue(from);
        cameFrom[from] = null;

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (node == to)
                return Reconstruct(cameFrom, to);

            foreach (var next in node.CurrentNeighbors())
            {
                if (!cameFrom.ContainsKey(next))
                {
                    cameFrom[next] = node;
                    queue.Enqueue(next);
                }
            }
        }
        return null;
    }

    private List<Waypoint> Reconstruct(Dictionary<Waypoint, Waypoint> cameFrom, Waypoint to)
    {
        var path = new List<Waypoint>();
        var cur = to;
        while (cur != null)
        {
            path.Add(cur);
            cur = cameFrom[cur];
        }
        path.Reverse();
        return path;
    }
}
```

- [ ] **Step 2: Verify it compiles** — no Console errors.

### Task 5: Create `RotatingSection.cs`

**Files:** Create `TinySkyTemple/Assets/Scripts/RotatingSection.cs`

- [ ] **Step 1: Write the file**

```csharp
using UnityEngine;

// A staircase section that rotates 90 degrees per tap around its own pivot.
// When its Y rotation reaches connectedYAngle (within tolerance), it opens the
// dynamic edge between edgeA and edgeB so the path connects.
public class RotatingSection : MonoBehaviour
{
    public float rotationSpeed = 120f;

    [Tooltip("Y euler angle (degrees) at which the path connects.")]
    public float connectedYAngle = 0f;

    [Tooltip("Tolerance in degrees for considering it connected.")]
    public float angleTolerance = 5f;

    [Header("Dynamic edge to toggle (e.g. W_rotTop and W_exit)")]
    public Waypoint edgeA;
    public Waypoint edgeB;

    private Quaternion targetRotation;
    private bool isRotating;

    void Start()
    {
        targetRotation = transform.rotation;
        UpdateEdge();
    }

    void Update()
    {
        if (!isRotating) return;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            transform.rotation = targetRotation;
            isRotating = false;
            UpdateEdge();
        }
    }

    // Called by TapInputHandler when the section is tapped.
    public void Rotate()
    {
        if (isRotating) return;
        targetRotation *= Quaternion.Euler(0, 90f, 0);
        isRotating = true;
        SetEdge(false); // disconnect mid-rotation so you can't cross while it moves
    }

    private void UpdateEdge()
    {
        float y = transform.eulerAngles.y;
        float delta = Mathf.Abs(Mathf.DeltaAngle(y, connectedYAngle));
        SetEdge(delta <= angleTolerance);
    }

    private void SetEdge(bool connected)
    {
        if (edgeA == null || edgeB == null) return;
        edgeA.SetDynamicNeighbor(edgeB, connected);
        edgeB.SetDynamicNeighbor(edgeA, connected);
    }
}
```

- [ ] **Step 2: Verify it compiles** — no Console errors.

### Task 6: Create `TapInputHandler.cs`

**Files:** Create `TinySkyTemple/Assets/Scripts/TapInputHandler.cs`

- [ ] **Step 1: Write the file**

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

// Single tap dispatcher. Reads the unified pointer (mouse OR touch via the New
// Input System), raycasts from the camera, and either rotates a tapped section
// or moves the player to a tapped waypoint.
public class TapInputHandler : MonoBehaviour
{
    public Camera cam;
    public PathfindingMover player;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;
        if (!pointer.press.wasPressedThisFrame) return;

        Vector2 screenPos = pointer.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(screenPos);

        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;

        var section = hit.collider.GetComponentInParent<RotatingSection>();
        if (section != null)
        {
            section.Rotate();
            return;
        }

        var clickable = hit.collider.GetComponent<WaypointClickable>();
        if (clickable != null && clickable.waypoint != null && player != null)
        {
            player.MoveTo(clickable.waypoint);
        }
    }
}
```

- [ ] **Step 2: Verify it compiles** — no Console errors. If Unity complains it cannot find `UnityEngine.InputSystem`, the Input System package is missing — STOP and tell the user (do not auto-install packages).

---

## Phase 3: Build the Tower Scene (Unity AI)

### Task 7: Rebuild Level01 as a connected 2-floor tower with waypoints

**Files:** `TinySkyTemple/Assets/Scenes/Level01.unity` (Unity AI)

- [ ] **Step 1: Clear the old layout**

```text
UNITY AI PROMPT:
In Assets/Scenes/Level01.unity, we are refactoring from scattered platforms into one connected tower.
1. Delete the 3 Decor_Pillar objects.
2. Delete the old RotatingBridge object.
3. Delete the old PlatformA and PlatformB if present.
4. Keep: Player, ExitGlow, Main Camera, lights, Post Processing Volume, LevelCompleteCanvas, EventSystem.
Report what was removed.
```

- [ ] **Step 2: Build the connected tower geometry**

```text
UNITY AI PROMPT:
Build a connected 2-floor sky-temple tower in Level01.unity using primitives. All walkable surfaces should read as ONE building, not separate floating blocks. Suggested layout (adjust for nice proportions, keep it compact and centered for a portrait camera):

1. "BasePlatform": a Cube scaled ~(2,1,2) at position (0,0,0). This is the bottom floor. Material: Mat_Platform (warm white).
2. "ExitPlatform": a Cube scaled ~(2,1,2) at position (0,3,2.5). This is the top floor. Material: Mat_Platform. Move the existing ExitGlow to sit on top of ExitPlatform (around (0,3.6,2.5)).
3. "RotatingSection": a staircase-like long Cube (or a stack of 3 small steps) that bridges from the base level up toward the exit. CRITICAL: set its transform pivot/origin at its BOTTOM-FRONT edge near the base, at world ~(0,0.5,1). The stair should rise from that pivot up to ~(0,3,2). Material: Mat_Bridge (lavender).
   - Add a BoxCollider covering the whole stair.
4. Give BasePlatform and ExitPlatform a BoxCollider each (for tap raycasts).

The idea: the RotatingSection pivots at its base; rotating it swings its TOP end. In one orientation the top docks against ExitPlatform; in others it points into empty space.

Report the final positions, scales, and the RotatingSection's pivot location.
```

- [ ] **Step 3: Create the four waypoints**

```text
UNITY AI PROMPT:
Create 4 empty GameObjects as waypoints, each with the Waypoint component (script already exists in Assets/Scripts/Waypoint.cs). Position each at the spot where the player should STAND (slightly above the surface, at the player's center height ~0.5 above the platform top):

- "W_start": on top of BasePlatform, ~(0, 1.0, 0).
- "W_rotEntry": a CHILD of RotatingSection, placed at the rotation pivot / bottom of the stair, ~(0,1.0,1) in world space. Because it sits at the pivot it must not move when the section rotates.
- "W_rotTop": a CHILD of RotatingSection, at the TOP of the stair, world ~(0,3.6,2). This one swings when the section rotates.
- "W_exit": on top of ExitPlatform next to ExitGlow, ~(0,3.6,2.5).

Report each waypoint's world position and parent.
```

- [ ] **Step 4: Wire the static edges (neighbors)**

```text
UNITY AI PROMPT:
Wire the Waypoint.neighbors lists to form these bidirectional static edges (add each endpoint to BOTH waypoints' neighbors list):
- W_start <-> W_rotEntry
- W_rotEntry <-> W_rotTop
Do NOT add W_rotTop <-> W_exit here; that one is the dynamic edge handled by RotatingSection.
Report the neighbors list of each waypoint.
```

- [ ] **Step 5: Configure the RotatingSection component & dynamic edge**

```text
UNITY AI PROMPT:
On the RotatingSection object, add the RotatingSection component (Assets/Scripts/RotatingSection.cs) and configure:
- edgeA = W_rotTop
- edgeB = W_exit
- connectedYAngle = 0
- angleTolerance = 5
- rotationSpeed = 120
Then set the RotatingSection object's initial Y rotation to 270 (so it starts disconnected; ONE tap of +90 brings it to 0 = connected). Verify in the Scene view that at Y=0 the stair's top (W_rotTop) visually docks next to ExitPlatform/W_exit, and at Y=270 it points away. If the docking direction is wrong, adjust connectedYAngle to whichever 90-degree multiple actually docks the stair to the exit, and set the initial rotation to (connectedYAngle - 90) mod 360.
Report the initial rotation and confirmed connectedYAngle.
```

- [ ] **Step 6: Attach clickables and player/input components**

```text
UNITY AI PROMPT:
1. On BasePlatform: add WaypointClickable (Assets/Scripts/WaypointClickable.cs) with waypoint = W_start.
2. On ExitPlatform: add WaypointClickable with waypoint = W_exit.
3. On the RotatingSection's stair collider object: it should be tappable to rotate. The TapInputHandler detects RotatingSection via GetComponentInParent, so just ensure the stair has a BoxCollider and the RotatingSection component is on it or its parent. (Do NOT add WaypointClickable to the stair.)
4. On the Player: remove the old PlayerMover component if present; add PathfindingMover (Assets/Scripts/PathfindingMover.cs) with startWaypoint = W_start and moveSpeed = 2.5. Keep the Player's Rigidbody and SphereCollider.
5. Create an empty GameObject "InputManager"; add TapInputHandler (Assets/Scripts/TapInputHandler.cs) with cam = Main Camera and player = the Player's PathfindingMover.
Report the component setup on Player, BasePlatform, ExitPlatform, RotatingSection, and InputManager.
```

- [ ] **Step 7: Verify the core loop in Play mode (manual)**

Enter Play mode and confirm:
1. Tap BasePlatform → player stays / moves to W_start (already there).
2. Tap the lavender stair → it rotates 90°.
3. After it docks at the exit side, tap ExitPlatform → player walks W_start → W_rotEntry → W_rotTop → W_exit (climbs up).
4. Before rotating (wrong angle), tapping ExitPlatform does nothing (unreachable).
5. Reaching the exit fires the "Level Complete" feedback (pulse, particles, UI).

If movement doesn't follow the path, check waypoint neighbor wiring; if rotation doesn't connect, adjust `connectedYAngle`/initial rotation per Task 7 Step 5. Report results.

---

## Phase 4: Art & Camera Pass (Unity AI)

### Task 8: Portrait isometric framing + Monument Valley look

**Files:** `Level01.unity` (Unity AI)

- [ ] **Step 1: Camera framing**

```text
UNITY AI PROMPT:
Set up the Main Camera for a portrait isometric Monument Valley look:
1. Orthographic camera, rotation (30, 45, 0) for an isometric angle.
2. Frame the whole tower vertically centered in a PORTRAIT aspect (taller than wide). Adjust orthographic size so the base and the exit are both comfortably in frame with breathing room above and below.
3. Background: solid soft pastel sky color (light blue ~#D6EAF8) OR a gentle vertical gradient if easy.
Report camera position, rotation, and orthographic size.
```

- [ ] **Step 2: Lighting & palette polish**

```text
UNITY AI PROMPT:
Polish the scene for a calm, low-noise pastel look:
1. Soft, mostly flat lighting: one directional light at a gentle angle, low intensity, soft shadows (or shadows off for a flatter MV look). Raise ambient light so shadows are pale, not harsh.
2. Confirm materials: Mat_Platform = warm white, Mat_Bridge = lavender, Mat_Exit = pale gold emissive (ExitGlow). Adjust if any look too saturated.
3. Optionally add 2-3 cloud planes/soft white shapes FAR in the background (well behind the tower, not near the path) for floating feel. Keep them subtle.
Report what you changed.
```

- [ ] **Step 2 verify:** In portrait Game view the scene reads as one calm pastel tower, no harsh shadows, no distracting foreground objects. Report a screenshot or description.

---

## Phase 5: Cleanup & Final Playtest

### Task 9: Delete dead v1 scripts and final tuning

- [ ] **Step 1: Delete obsolete scripts (only after Phase 3 verified working)**

```bash
cd TinySkyTemple/Assets/Scripts
rm PlayerMover.cs PlayerMover.cs.meta
rm RotatingBridge.cs RotatingBridge.cs.meta
rm ClickableTile.cs ClickableTile.cs.meta
```

Then in Unity, confirm no Console errors (no remaining references to the deleted components).

- [ ] **Step 2: Feel tuning (manual)**

In Play mode, tune for the "calm, elegant" target:
- `PathfindingMover.moveSpeed`: try 2.0–3.0 for a slow, peaceful walk.
- `RotatingSection.rotationSpeed`: try 90–150 for a graceful turn.
- `ExitTrigger.pulseSpeed`/`pulseAmount`: keep gentle.

- [ ] **Step 3: Full loop playtest against Success Criteria**

Confirm against GDD v2 Success Criteria:
- Portrait, plays start-to-finish.
- Reads as a tower with MV-style minimalism.
- "Rotate → path connects → walk up → glow" feels smooth.
- No blocking bugs.

- [ ] **Step 4: Commit (if git initialized in Phase 0)**

```bash
cd TinySkyTemple
git add Assets ProjectSettings
git commit -m "feat: tower refactor with waypoint pathfinding and rotating staircase"
```

---

## Self-Review Notes

- **Spec coverage:** High concept (tower) → Phase 3; rotating-floor mechanic → Task 5/7; waypoint tap-to-move → Task 4/7; iOS portrait touch → Phase 1 + TapInputHandler; art direction → Phase 4; exit feedback → reuses existing ExitTrigger (kept). All GDD v2 sections map to a task.
- **No placeholders:** all scripts are complete; all prompts are concrete.
- **Type consistency:** `Waypoint.SetDynamicNeighbor`, `CurrentNeighbors`, `PathfindingMover.MoveTo(Waypoint)`, `RotatingSection.Rotate()`, `WaypointClickable.waypoint`, `TapInputHandler.player/cam` are referenced consistently across tasks.
- **Known tuning point:** the exact `connectedYAngle` and initial rotation depend on how Unity AI orients the stair; Task 7 Step 5 includes the adjustment procedure.
