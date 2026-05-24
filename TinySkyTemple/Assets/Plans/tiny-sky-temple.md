# Project Overview
- Game Title: Tiny Sky Temple
- High-Level Concept: A peaceful minimalist sky-temple puzzle game with isometric view and simple click-to-move mechanics.
- Players: Single player
- Inspiration: Monument Valley, minimalist puzzle games.
- Tone / Art Direction: Peaceful, pastel, minimalist.
- Target Platform: PC
- Screen Orientation / Resolution: Landscape
- Render Pipeline: URP (based on project settings)

# Game Mechanics
## Core Gameplay Loop
- Player clicks on platforms to move there.
- Player clicks on the Rotating Bridge to change its orientation, opening new paths.
- Reaching the Exit Glow completes the level.

## Controls and Input Methods
- Mouse Click: Select platforms to move or interact with the bridge.

# UI
- A simple "Level Complete" message displayed on screen or logged when the exit is reached. For this prototype, a simple UI Text or a log with a visual effect (particle-like primitive) will suffice.

# Key Asset & Context
- **Scripts**:
    - `PlayerMover.cs`: Handles smooth movement to a target position.
    - `ClickableTile.cs`: Detects clicks on platforms and tells the player to move there.
    - `RotatingBridge.cs`: Rotates the bridge when clicked.
    - `ExitTrigger.cs`: Detects the player and triggers completion.
- **Materials**:
    - `Mat_Platform`: Warm white.
    - `Mat_Bridge`: Lavender.
    - `Mat_Exit`: Pale gold (emissive).
    - `Mat_Player`: Simple contrasting color (e.g., Soft Red or Teal).

# Implementation Steps
1. **Script Development**:
    - Create `PlayerMover.cs` with `MoveTo(Vector3 target)` function.
    - Create `ClickableTile.cs` to detect mouse clicks.
    - Create `RotatingBridge.cs` to handle 90-degree rotations.
    - Create `ExitTrigger.cs` for the goal.
2. **Material Setup**:
    - Create pastel materials in `Assets/Materials`.
3. **Scene Setup**:
    - Create `Level01.unity`.
    - Configure Main Camera: Orthographic, Isometric position/rotation.
    - Setup lighting and background color.
4. **Environment Building**:
    - Place Start, A, B, Bridge, C, and Exit platforms using cubes/spheres.
    - Assign scripts and materials.
5. **Player Setup**:
    - Create Player sphere at Start platform.
    - Attach `PlayerMover.cs`.
6. **Validation**:
    - Test movement and bridge rotation.

# Verification & Testing
- Click Platform A: Player should move smoothly.
- Click Bridge: Bridge should rotate 90 degrees.
- Click Platform C (after rotation): Player should move.
- Reach Exit: "Level Complete" should appear.
