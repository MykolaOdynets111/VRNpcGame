# Mixamo & Unity How-To

1. Download animations from https://www.mixamo.com/ (FBX for Unity).
2. In Unity, select each clip:
   - Rig: Humanoid, Avatar Definition = Create From This Model
   - Animation: Loop Time (for Idle/Walk), Root Transform Position (Y) → Bake Into Pose.
3. Open `NPC_Animator.controller` and drag your clips:
   - Idle (default state), Walk (transition when speed > 0.1), Talk (trigger on dialog).
4. In `NPCController.cs`, assign references in the Inspector if needed.
