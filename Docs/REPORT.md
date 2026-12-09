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


## Missing live tickets (December 7, 2026)

Recent recorded failures show customer speech echoed into the user microphone channel, interrupting customer turns before any ticket tool call. The tool remained attached. Requiring completed spoken confirmation before recording a decision made updates vulnerable to those interruptions. The shared prompt/tool now record the customer's own decision first, then speak its confirmation; tool pre-speech is Off and execution remains Immediate. Suggestions from the barista still do not independently write a ticket.

Native Unity capture has no acoustic echo cancellation in this SDK. A default speaker-echo gate pauses microphone transmission during customer audio and a 450 ms tail, without depending on a possibly stale Speaking mode. Headphone users can disable the setting to allow interruptions. Eight new pure timing checks bring the suite to 84 passing checks. Unity compiled, and a live scripted-text SDK test produced actual latte/open and small-latte/accepted tool updates, visibly populated the $4.50 ticket/register and unlocked payment. This confirms the real agent-to-Unity path; a fresh spoken conversation is still needed to evaluate the user's acoustic setup.


## Native microphone noise gate (December 7, 2026)

A local level-based soft gate now processes captured native microphone blocks before network PCM encoding. Default opening level is -48 dBFS with an adjustable -65 to -20 dBFS slider; the closing threshold is 6 dB lower, with 180 ms hold, 3 ms attack and 90 ms release. The controls show raw/filtered dBFS and gate state, and allow bypass. This is deterministic signal processing, not a generative AI model or a speech/person classifier. It reduces quiet background between utterances; loud surrounding voices/transients can still open it and noise remains mixed into admitted speech.

The embedded SDK was extended with a per-session native float-buffer callback, leaving raw samples available for metering and applying explicit mute after processing. Six Unity checks passed against its real native encoding path, alongside 97 pure C# checks. Unity compiled, the controls were inspected in Play mode, and the local MacBook Pro Microphone test showed live levels through the gate. Actual speech-vs-room threshold tuning and spoken recognition still require playtesting; no ambient recording was saved. Browser/WebGL processing is not implemented.

The optimized ElevenLabs draft was also strengthened: ticket updates before speech remain in the main prompt, and Record Order Decision now triggers from concrete barista greetings/questions/offers. The optimization remains on its unpublished branch, not the Main version used by Unity.


## Daily shift loop and unavailable-order customer (December 7, 2026)

A shift now targets five served customers, with cancellations tracked separately. Each completed departure leads to a random 5–15 second break and an approaching customer whose voice session connects at the counter. Shuffled groups include every profile and prevent immediate repetition. Refunds and handoffs must finish before departure/counting. The daily run ends after the fifth successful customer's departure, with controls for a new run, ending early and manual practice. This scheduling, accounting and transform animation are deterministic Unity/C# logic; customer dialogue and acceptance/refusal remain generated by the same ElevenLabs agent.

Alex requests an unavailable cappuccino. The shared Main prompt now keeps this request off the ticket, forbids unsupported tool values and silent substitutions, and allows a customer-confirmed latte/drip alternative or a polite cancellation. Preferences, budget and response to the barista guide the decision without a fixed phrase forcing success. Alex uses the same supplied static model and Emma voice with a distinct palette. The optimized branch draft was kept compatible, while Main remains the live route.

Validation: 148 pure checks pass. An offline Unity run exercised physical arrival, cancellation held for a refund, separate counts, two paid handoffs/departures, automatic successors, quota completion and practice reset. A real-agent scripted-text check observed a cappuccino request with no ticket update, followed by an accepted medium latte recorded by client tools and payment unlocked. UI testing also confirmed arrival-triggered automatic voice connection, ending a run and practice restoration. These are not evidence of all natural spoken persuasion/refusal paths or a completed five-service human playthrough. Movement remains transform-based rather than skeletal walking.


## Compact banner redesign (December 7, 2026)

The on-screen overlays now use cream, sage and peach rounded chips, with a small cafe mark, a name-only guest selector, cup progress during shifts, and a short voice capsule. Empty receipts and permanent instruction text are hidden; an order creates a compact receipt and relevant payment/refund/handoff action. Restart, ending a shift, practice/next guest and audio diagnostics are available from small menus. This change is limited to the HUD; the cafe scene, counter and gameplay controllers were not modified.

The initial redesign compiled and was inspected in Unity with empty and populated order states, a live voice conversation, the shift progress display and options menu. Icon sizing/opacity and footer spacing refinements are saved; their final Play-mode reload is awaiting the user's current live test.


## Expanded menu and natural ordering — December 7, 2026

This section supersedes the older two-drink menu, flat size prices, four-field ticket contract, six profile variables and Alex's cappuccino request above.

Prices are fictional CAD amounts; no tax, tip, milk or iced surcharge is added.

| Drink | Small | Medium | Large | Temperature |
| --- | --- | --- | --- | --- |
| Latte | $4.50 | $5.00 | $5.50 | Hot / iced |
| Cappuccino | $4.25 | $4.75 | $5.25 | Hot |
| Americano | $3.00 | $3.50 | $4.00 | Hot / iced |
| Drip coffee | $2.75 | $3.25 | $3.75 | Hot / iced |
| Hot chocolate | $3.75 | $4.25 | $4.75 | Hot |

All drinks offer regular or nonfat dairy milk. Americano and drip can also have no milk. Unsupported combinations are rejected atomically. Matcha, tea, syrups and plant milks remain unavailable. Alex now requests matcha; Noor prefers a large hot nonfat cappuccino. Rae prefers a small iced nonfat latte. Jules's $3 budget only covers a small drip coffee.

CafeMenu is the shared source for ticket prices, register totals, menu board, on-demand HUD price card and the session's cafe_menu variable. Click little café at top left to open the price card. The board stays behind the barista. Cup size, printed label and hot lid versus iced straw follow the ticket. The receipt displays temperature and milk. A paid change to any of the four choices requires the full previous payment to be refunded before recollection/service, even when the price stays the same.

Main agent prompt published with natural complete orders allowed: customers may volunteer multiple choices in one sentence, answer multiple questions together and only clarify missing details. confirm_customer_choice has SIX required string fields: drink (latte, cappuccino, americano, drip, hot_chocolate or empty), size, temperature (hot/iced or empty), milk (regular/nonfat/none or empty), outcome and evidence. Accepted requires all four valid choices; open can retain unknown choices as empty strings. Waiting does not unlock payment without complete choices. The tool runs immediately, pre-tool speech off, waits for response with a 10-second timeout. Unity supplies NINE dynamic variables: customer_name, customer_personality, customer_situation, preferred_drink, preferred_size, preferred_temperature, preferred_milk, customer_budget and cafe_menu. Main preview defaults updated. Emma and Eleven Realtime v1 Max retained.

The optimized branch's prompt, Record Order Decision procedure and prompt-attached menu source were updated for this contract as draft only; branch traffic remains zero and it was not merged. Main remains live at 100%.

Validation: 184 pure C# checks passed. Unity service integration completed for a medium iced nonfat latte ($5.00), iced straw/hot-lid visibility, paid milk amendment refund/recollection, handoff, departure and reset. The board and HUD menu/receipt were visually inspected. Actual ElevenLabs client-tool smoke tests completed using synthetic barista text: Rae confirmed a small iced nonfat latte ($4.50); Alex initially requested matcha with a blank ticket, then accepted a medium iced regular latte ($5.00). Human spoken playthrough of all new options remains pending.


## Cup appearance — December 7, 2026

Replaced the intersecting cylinder sleeve with a tapered fitted mesh. Hot drinks use warm cream paper, a sage sleeve and a rounded molded lid. Iced drinks use a clear shell/lid, visible drink, four ice pieces and a paper straw; latte and black coffee have different liquid colors. Both use simple Little Café branding in place of dense order text; full choices remain on the receipt. Hot/iced close-up and player-camera renders inspected. Size scaling and existing handoff root retained.


## December 8 encounter fixes

Main prompt and shared tool wording now request one confirmation across speech and tool acknowledgement. Noor and Rae live tests used synthetic barista text through the actual published agent and client tools: each populated a complete ticket with one response, completed payment and handoff, gave one farewell, and disconnected at the start of walking away. No duplicate playback suppression was added. These two successful samples do not guarantee all stochastic conversation paths.

Departure retains refund/handoff prerequisites and its farewell grace. The voice session closes at the beginning of exit, and reconnect is blocked during the walk. Optional reflection captures the guest's real initial/closing replies, profile priority and outcome, without grading or inferring emotion; scene capture/reset checks and the live Rae panel passed.

Audio includes a local five-second quiet-room calibration (90th percentile level +8 dB, bounded -65 to -20 dBFS). The UI completed a real microphone run and displayed room -50 dB / gate -42 dB. No recording is saved or sent by calibration. Normal speech and intended-speaker separation in a noisy room remain user playtests; a level gate cannot separate equally loud speakers.

191 core checks, six native encoder checks and offline service integration passed. Live tests validate the agent/tool path, not microphone recognition. Saved tool setup examples were brought up to date with all six fields and the full menu.

December 8 shift regression: offline Unity check COMPLETE, covering refund hold, separate no-sale accounting, different automatic arrivals, two paid handoffs/departures, quota completion and return to practice with no active voice.


## Barista-led size question and app exit — December 8

Customers no longer volunteer their size in response to a general greeting or order question. The preset profile size is omitted from the model prompt; the customer chooses an affordable size only after the barista asks or offers an explicit size for acceptance. The opening tool snapshot keeps size empty and outcome open; the customer answer updates the ticket in the same turn. The receipt can show the selected drink while size is still pending, and payment stays locked until all options are confirmed. Main prompt published with these instructions.

Payment does not create a ready coffee. After payment, the barista decides when to press B/Prepare coffee. Preparation lasts three seconds with no cup displayed; only then does the cup appear and E/Hand over become available. Delays before preparation can be discussed naturally. A change or cancellation invalidates preparation and hides the cup; refunds and recollection must settle before preparing again. Preparation and ready state updates explicitly tell the agent that no handoff occurred. This is a simple preparation step, not a recipe minigame.

The ellipsis menu now includes Quit app in standalone builds. It stops the voice connection and exits; the button is disabled in the Unity Editor. Command-Q also remains available on Mac.

Final verification: payment/refund, preparation/service and daily-shift checks COMPLETE. Actual Main agent with synthetic barista text: Noor and Rae waited for a size question, then updated the real ticket and unlocked payment; payment alone displayed no cup; explicit preparation, handoff and departure passed. Distinct transcript segments are allowed; repeated size confirmations and duplicate transcript content are checked. Release Mac app rebuilt with zero warnings/errors and relaunched. Full human spoken app playthrough and in-game Quit click remain user checks; native automation could not reliably operate the fullscreen menu.
