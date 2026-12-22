# Day 1 Unity setup

The scripts in Assets/Scripts are a first playable prototype. Unity has not yet been used to compile or test them.

## 1. Open a Unity project

1. Install the same Unity version on both computers.
2. If the repository cannot be selected as a new project location because it is nonempty, create a Universal 3D project in a separate folder. Copy its Packages and ProjectSettings folders into this repository, and merge its Assets contents into the existing Assets folder. Preserve Scripts. Open the repository through Unity Hub's Add/Open option.
3. In Edit > Project Settings > Player, set Active Input Handling to Both or Input Manager (Old). Restart the editor if prompted. These scripts use the legacy input axes.
4. Save a scene at Assets/Scenes/CombatArena.unity.

## 2. Create the arena

1. Add a Plane named Ground at (0, 0, 0), scale (3, 1, 3).
2. Add an empty GameObject named Player at (0, 0.05, 0).
3. Add Character Controller, Third Person Controller, Health and Elemental Combat to Player using Add Component.
4. Set Character Controller Center to (0, 1, 0), Height to 2 and Radius to 0.4.
5. Optionally add a Capsule as a child of Player at local position (0, 1, 0). Remove the child's Capsule Collider so the controller handles collisions.
6. Select Main Camera and add Orbit Camera. Drag Player into its Target field.
7. Select Player and drag Main Camera into Third Person Controller's Camera Transform and Elemental Combat's Aim Camera fields.

## 3. Add an enemy

1. Add a Capsule named Enemy at (0, 1, 8). Keep its collider.
2. Add Health and Enemy Behavior. Drag Player into Enemy Behavior's Player field.
3. Save the scene.

## 4. Add the HUD

1. Create an empty GameObject named ArenaManager.
2. Add the Arena HUD component.
3. Drag Player into Player Health and Combat, and Enemy into Enemy Health. Unity selects the matching components.
4. Add CombatArena to the scene list in File > Build Profiles > Scene List (or Build Settings > Scenes In Build on older versions). Restart uses the scene list.
5. Save the scene.

## 5. Test

Press Play and click the Game view. WASD moves, mouse looks, Space jumps, and left Shift sprints. Select elements with 1–4 and click while aiming at the enemy. Fire deals 25 damage, ice slows, electricity deals 18 damage and wind pushes. Escape releases the cursor. Stop and restart Play to reset the encounter.

The HUD shows health, the selected element and a center crosshair. Defeat the enemy to win, or let it approach to test defeat. Press R on the result screen to restart. Enemy movement is simple and does not navigate around obstacles.

## 6. Divide the work

Person 1 owns the scene, player setup and camera. Person 2 owns combat and enemy behavior and tests those scripts in a separate scene if both are editing simultaneously. Commit the Unity-generated .meta files along with Assets, Packages and ProjectSettings. Do not commit Library or Temp.
