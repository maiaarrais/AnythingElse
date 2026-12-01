# Anything Else?

CART 498 · Maia Arrais

A voice-driven barista training simulation at a small Montréal café. You play the barista; the AI is a customer late for work. Clarify their order, offer an alternative, explain the wait, or set a boundary in your own words.

## Start here

Open this folder in Unity Hub, then open `Assets/Scenes/CafeEncounter.unity`. The starter targets the installed **6000.0.48f1** editor. Live voice requires opening it with **Unity 6.3 LTS or later** and installing ElevenAgents using the guarded **Anything Else** menu.

Read [SETUP](Docs/SETUP.md) for the asset import, agent prompt, client tool, controls and microphone setup. Read [REPORT](Docs/REPORT.md) for architecture documentation and the playtest protocol.

## Included

- Tiny Café Blender environment inside `Assets/Art/TinyCafe`, including its counter and cup meshes.
- Existing character FBX inside `Assets/Art/Characters`; the first customer uses a capsule.
- A scene with a runtime barista camera, spatial customer AudioSource, ticket and restart control.
- Ticket state driven by customer-confirmation tool calls, with 12 passing state checks.
- An optional ElevenAgents bridge, compiled only after installing the compatible SDK and enabling its symbol.
- Customer prompt and tool schema for the first encounter.

## Verification status

The ticket harness passed all 12 checks. The starter C# scripts compiled against the installed Unity managed API libraries with zero warnings or errors; this is not an editor or live SDK test. Unity import and Play mode have **not** been verified: the editor could not connect to its licensing service, and a headless Blender export crashed during GPU initialization. The assets are copied into Unity's Assets directory; their successful conversion is still to be checked in the editor. No live agent ID is configured. The doorbell and Stable Audio Open printer WAV are still to be supplied. This is the project foundation, not a completed spoken-exchange milestone.

No remote repository has been published. This folder is a local Git repository.
