# Anything Else?

CART 498 · Maia Arrais

A voice-driven barista training simulation at a small Montréal café. You play the barista; the AI is a customer late for work. Clarify their order, offer an alternative, explain the wait, or set a boundary in your own words.

## Start here

The active project now uses **Unity 6000.6.11f1**. ElevenAgents **v0.1.0** is installed, its bridge is enabled, and the café has been imported and checked in Play mode. Open `Assets/Scenes/CafeEncounter.unity` and press Play. Enter a configured customer agent ID to connect the voice session.

Read [SETUP](Docs/SETUP.md) for the asset import, agent prompt, client tool, controls and microphone setup. Read [REPORT](Docs/REPORT.md) for architecture documentation and the playtest protocol.

## Included

- Tiny Café Blender environment inside `Assets/Art/TinyCafe`, including its counter and cup meshes.
- Existing character FBX inside `Assets/Art/Characters`; the first customer uses a capsule.
- A scene with a runtime barista camera, spatial customer AudioSource, ticket and restart control.
- Ticket state driven by customer-confirmation tool calls, with 12 passing state checks.
- An optional ElevenAgents bridge, compiled only after installing the compatible SDK and enabling its symbol.
- Customer prompt and tool schema for the first encounter.

## Verification status

All 12 ticket checks passed. The café Blender conversion completed in Unity 6.6; the model reference was repaired and the scene was checked in Play mode. The installed ElevenAgents bridge compiles. The camera and placeholder customer face across the counter.

Live voice is not yet tested: a customer agent ID and its prompt/client-tool configuration are still needed. The doorbell and Stable Audio Open printer WAV are still absent. The current café model is an open-front animation set, so the customer's side is visually sparse and will need scene dressing.

Remote: https://github.com/maiaarrais/AnythingElse

The project currently open in Unity is the inner copy at `/Users/maiaarrais/GitHub/AnythingElse/AnythingElse`. It has its own Git repository and the same remote as the outer copy. Use this inner repository for the current Unity changes; the outer duplicate has been preserved.
