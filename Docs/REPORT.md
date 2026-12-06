# CART 498 production and evaluation record

## Current status

The café source converted successfully through Unity 6000.6.11f1 and was visually checked in Play mode. The scene's imported-model reference was repaired and saved. ElevenAgents v0.1.0 is installed and the bridge compiles in the editor. Customer position and camera direction were corrected. The current open-front café model leaves the customer side visually sparse.

The published Customer1 agent uses the ElevenLabs dashboard's Eleven Realtime v1 Max mode and Emma voice. The client tool confirms ticket details and decisions. The user confirmed live size updates and subsequently reported that the revised live encounter works for now. Automated ticket/scene checks are distinct from measured live evaluation; latency and individual branch results remain unmeasured.

## Generative components

| Component | Role | Architecture / evidence to retain |
| --- | --- | --- |
| ElevenLabs conversational agent | Generates spoken customer replies and structured client-tool calls | Dashboard mode: Eleven Realtime v1 Max; Emma voice. Do not infer a separate ASR/LLM/TTS architecture from SDK transcript events. Retain published prompt and actual dashboard settings. |
| ElevenLabs Sound Effects v3 | Generates printer and cancellation audio offline | Downloaded WAVs, prompts, model label, duration and prompt influence recorded in AudioGeneration.json. Underlying architecture has not been verified. |
| Unity/C# | Renders graphics, plays WAVs and maintains ticket state | Deterministic application logic, not an additional generative AI architecture. |
| Blender assets | Environment and character | Reused authored 3D media. |

The implementation uses generated dialogue and generated sound effects. The earlier Stable Audio Open plan was replaced by ElevenLabs at the user's request. Two products or media types do not establish two different architectures; any course requirement for distinct architectures still needs supporting evidence or a revised component.

## Outcome sound production

On December 3, 2026, two prompts were submitted to ElevenLabs Sound Effects v3. Each generation produced four two-second takes; take #1 of each was downloaded as WAV 48 kHz and copied unedited into `Assets/Resources/CafeAudio`. `Docs/AudioGeneration.json` records the prompts, visible settings and file hashes. Seeds were not exposed by the UI. These files are not attributed to Stable Audio Open.

A complete accepted drink-and-size order prints a ticket sound. A confirmed amendment prints again, but evidence-only updates and reconfirming the same order do not. Waiting and incomplete orders stay quiet. A departure without buying plays a soft cancellation cue and marks NO SALE; it never triggers the printer. Confirmation alone does not implement payment or drink service. The subsequent Serve action now hands over a visible cup and marks the ticket SERVED; payment is now simulated through the register before delivery.

## Timing method

Use the bridge's timing probe for an initial local estimate, then verify against a screen-and-audio recording. The estimate is the gap from the last microphone frame above a configurable level to the first customer output frame above a configurable level. It is not a guaranteed acoustic end-of-speech or speaker-onset measurement. Background noise, breaths, playback buffering and frame sampling can change it. Exclude the initial customer opening, separate estimates for overlap, and mark false interruptions manually.

For the recording method, capture microphone and customer output on separate audio tracks where possible. Mark the end of the barista waveform and start of the next customer waveform. Record at least five complete spoken turns per branch. Report the sample count, median and range, editor/hardware, network conditions, model, voice model and turn-taking settings. Preserve pauses within sentences. Never use finalized transcript time as the end of spoken input.

Test a natural pause: “I can get you a… [pause] drip coffee right now.” Record whether the customer begins before “drip coffee right now.” Repeat at 0.3, 0.6 and 1.0 second pauses. Test barista interruption of customer speech separately.

| Run | Barista approach | Customer confirmation | Ticket | Gap (ms) | Premature cut-in? |
| --- | --- | --- | --- | --- | --- |
| 1 | Ask size | Not tested | Not tested | Not measured | Not tested |
| 2 | Offer immediate drip | Not tested | Not tested | Not measured | Not tested |
| 3 | Give a realistic short wait | Not tested | Not tested | Not measured | Not tested |
| 4 | Explain wait exceeding deadline | Not tested | Not tested | Not measured | Not tested |

## Completion check

The first milestone is complete only after two different freely spoken barista responses produce two different audible customer decisions and matching tickets, followed by a clean restart and repeat. Scripted buttons and state-unit tests do not satisfy this milestone.

## Sources

- [ElevenAgents Unity SDK: requirements, events, tools and audio](https://elevenlabs.io/docs/eleven-agents/libraries/unity)
- [ElevenLabs Sound Effects](https://elevenlabs.io/docs/eleven-creative/playground/sound-effects)


## Character and service animation (December 3, 2026)

The supplied character is a static model without an authored facial/skeletal animation rig. Mouth movement is procedural and driven by the existing voice bridge's customer output level; it opens and closes smoothly rather than predicting speech phonemes. Receiving coffee rotates a grouped static arm assembly and moves a labelled takeaway cup from the pickup mat into the customer's hand. Cup dimensions represent the confirmed size, while the label distinguishes latte and drip. These are deterministic Unity animations, not additional generative models.

A visible cash register shows confirmed order details and service/cancellation status. A complete confirmed and paid order can be served by E or the Serve button. Delivery is terminal: subsequent changes and duplicate serving are rejected. A contextual world-state update informs the live customer that the drink was received; no barista speech is fabricated. The customer then departs carrying the cup after the handoff and any current speech. Restart clears the delivered state and restores the arm and customer.

Validation: 39 pure C# ticket/sound/service checks pass. Unity Play-mode checks verify mouth opening and silence, the register and matching cup, handoff completion, carrying, departure and restart. Renders were inspected and register typography and hand/cup alignment refined. The new live voice animation and contextual delivery response still need a microphone playtest. Coffee preparation and skeletal walking remain outside the implemented interaction.


## In-game payment (December 3, 2026)

Confirmed orders now require simulated exact cash before serving. Prices match the current menu: $4.50 latte and $2.75 drip; all sizes currently share each drink's price. The cash drawer opens and closes while a generic cash token moves between the customer and register. The mechanism sound is deterministic local synthesis. A paid order can be amended or cancelled, but its exact prior payment becomes a refund due before recollection or departure. These state transitions remain deterministic Unity/C# logic.

Validation: 57 pure C# ticket/sound/service/payment checks pass. Unity Play-mode checks verify drawer travel, unpaid-service blocking, duplicate-charge blocking, refund/recollection, cancellation awaiting refund and restart during an exchange. The existing speech/handoff check was updated for its payment prerequisite and re-run. Drawer renders were inspected. Live conversational responses to payment/refund contextual updates are not yet verified. No real financial integration, tax, size surcharge, making change or tip model is present.

## Customer personalities and departure (December 3, 2026)

Four selectable profiles now share the published Customer1 agent: Rae (rushed commuter), Camille (friendly regular), Jules (indecisive, $3 budget) and Noor (particular about the order). Six session variables provide identity, personality, situation, preferred drink/size and spending limit. Their choices remain generated from the conversation; profiles do not force an outcome. Hair and clothing palettes distinguish the profiles using the same static model and Emma voice. A next-customer control resets the encounter after departure.

Served customers now leave after the physical handoff and a short speech grace period, with a six-second limit if voice mode remains Speaking. Once departure starts, subsequent speech cannot stop movement. Refund and handoff prerequisites remain enforced. The shared prompt explicitly distinguishes a served departure from cancelling a purchase and asks for a short farewell rather than prolonging the interaction. It was published through the ElevenLabs dashboard with the existing voice/model retained.

Validation: 76 pure C# checks pass, including departure timing/readiness and profile variables. Unity integration passed profile selection, palette application, clean order/payment resets, coffee handoff, departure and restart. A live Camille connection registered a recognized turn and successful drip-coffee ticket update. Complete live conversations and the other profiles still require playtesting; personality consistency is not established by these checks.
