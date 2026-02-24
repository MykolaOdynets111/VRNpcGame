# Unity AI NPC Template (Cinematic Business Heroine)

This is a **starter Unity project** set up for importing your 3D heroine (FBX/GLB),
adding Mixamo animations (Idle / Walk / Talk), and wiring **real‑time dialogue** stubs.

Works with Unity **2021.3+** or **2022/2023 LTS** (URP not required).

---

## Quick Start

1. **Open the Project**
   - Unzip this archive.
   - Open the folder in **Unity Hub** → *Open* → choose this directory.

2. **Import Your Model**
   - Put your FBX/GLB into: `Assets/Resources/Character/` (create the `Character` folder if missing).
   - In the FBX Importer: *Rig* → **Humanoid**, *Create Avatar*.
   - If using Mixamo, keep the **T-Pose/A-Pose** consistent.

3. **Import Animations (Mixamo)**
   - Drop Idle/Walk/Talk FBXs into `Assets/Resources/Animations/`.
   - For each clip: *Rig* → Humanoid; *Animation* → check **Loop Time** (for idle/walk).

4. **Assign Animator**
   - Select your model in the *Hierarchy*.
   - Add **Animator** and assign `NPC_Animator.controller` (Assets/Resources/Controllers/).
   - Drag animation clips into the Animator states: Idle, Walk, Talk.

5. **Add Scripts**
   - Add **NPCController.cs** and **DialogueManager.cs** components to your NPC GameObject.
   - Press **Play** → Press **T** to toggle *Talk* state; **W**/**S** to move forward/back.

6. **Hook up AI (Optional)**
   - Open `DialogueManager.cs` and follow the TODOs to connect your preferred LLM (OpenAI/Local).
   - Set your API key in `Assets/Resources/ai_settings.json` (automatically loaded).

7. **Lip Sync (Optional, Free)**
   - Export dialogue audio WAV from your TTS.
   - Run **Rhubarb Lip Sync** to generate phonemes (JSON/Visemes).
   - Use `SimpleLipSync.cs` to drive mouth blendshapes or jaw bone.

---

## Folder Map

```
Assets/
  Scenes/
    DemoScene.unity
  Scripts/
    NPCController.cs
    DialogueManager.cs
    SimpleLipSync.cs
  Resources/
    ai_settings.json
    Controllers/
      NPC_Animator.controller   (placeholder – set up in Unity)
    Animations/                 (place Mixamo clips here)
    Character/                  (place your FBX here)
  Materials/
Docs/
  HOWTO_Mixamo.md
```

---

## Notes

- The provided **DemoScene** contains a plane, light, and a placeholder spawn point named `NPC_Spawn`.
- For **transparent PNGs**/billboards (2.5D), you can use them as UI or quads; this template assumes a **3D Humanoid**.
- No third‑party packages required. Everything is **MIT licensed** for your game.

Enjoy! 🚀
