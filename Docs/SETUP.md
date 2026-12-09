# Open the project

1. In Unity Hub choose **Add → Add project from disk**, then select this repository folder (the folder containing Assets, Packages, and ProjectSettings).
2. The active project uses **6000.6.11f1**. ElevenAgents v0.1.0 is installed and its desktop bridge is enabled. Let Unity finish importing the assets. Open `Assets/Scenes/CafeEncounter.unity` and press Play.
3. The café source is already inside `Assets/Art/TinyCafe`. Unity's `.blend` importer invokes the locally installed Blender to convert the model. Use **Anything Else → Attach imported café** if the reference needs repairing. Blender material nodes and Grease Pencil are not portable; inspect imported materials and geometry in Unity.
4. The character FBX is in `Assets/Art/Characters`. It is a reusable asset, not the speaking customer in this first encounter. The customer is a capsule across the counter.

The first-person camera is fixed behind the counter. The ticket, voice controls and placeholder customer are created when Play starts. The original Blender camera is disabled in the instantiated café.

## Import troubleshooting

The initial scaffold session could not start the editor. This was resolved after opening the moved project in Unity 6000.6.11f1: Blender-to-FBX conversion completed and the café rendered in Play mode. Its model reference has been repaired and saved.

If the `.blend` importer fails, open the copy of the café in Blender and run `Tools/export_cafe.py` from Blender's Python console (set SOURCE and OUTPUT if using another directory). The script exports static evaluated meshes with materials to `Assets/Art/TinyCafe/TinyCafe.fbx`. It writes a separate FBX, without saving changes into the `.blend`. In Unity, drag that FBX onto the scene root's **Cafe Prefab** field, replacing the `.blend` reference. The runtime has counter and floor placeholders if there is no imported prefab.

## Connect ElevenAgents

The official SDK requires **Unity 6000.3.0f1+**, .NET Standard 2.1. Do not install it into 6000.0.48f1.

1. This project is already open in Unity 6.6, which satisfies the SDK requirement. On another computer, install Unity 6000.6.11f1 through Unity Hub and open the project with it. Let Unity upgrade its generated project settings. Keep a Git checkpoint before later editor upgrades.
2. The SDK is already installed here. On a fresh setup that lacks it, choose **Anything Else → Install ElevenAgents (Unity 6.3+)**. The version check rejects earlier editors; this installs the verified release tag `v0.1.0`. On success it enables the `ANYTHING_ELSE_ELEVENLABS` scripting symbol for desktop standalone. If the domain reload interrupts that step, choose **Enable installed ElevenAgents bridge** after installation finishes. Keep the active build target macOS, Windows, or Linux for this first pass. For a macOS build, set Player Settings → Other Settings → Microphone Usage Description to “Speak to the AI customer in Anything Else.”
3. Reuse an existing agent if you have one. Otherwise create a customer agent in the ElevenLabs dashboard. Paste `Docs/CustomerPrompt.txt` as its prompt. Set **first message empty** so the barista speaks first. Register the `confirm_customer_choice` client tool using the definition in `Docs/CustomerTool.json`. Enable client events for user transcript, agent response, audio, interruption, and tools. Select and record the actual LLM and voice model in `Docs/REPORT.md`.
4. In Play mode enter the agent ID, press **Start voice**, allow the microphone, and say “Bonjour, hi!” Use headphones to avoid the customer's voice feeding back into the microphone. This starter's ID connection is for an agent that is already public. If authentication is enabled, keep it enabled and extend the bridge with a short-lived signed URL from your backend; never embed an API key in Unity. No agent security settings have been changed here.
5. Ask for the size on one run. Restart, reconnect, and offer drip coffee ready now on another. The customer should explicitly choose a small latte in the first case and small drip in the second. A restart clears the ticket and closes the old voice session, including pending connections.

## Ticket contract

Only the client tool updates ticket state; the player's transcript never writes directly to it. Every update requires customer evidence and is validated before any mutation. The tool is model-driven, so a fabricated but structurally valid confirmation is still possible: compare the ticket against the audible conversation during playtests. This starter does not claim verified semantic grounding or proof that the customer spoke a tool argument. Confirmed details replace the previous snapshot. An accepted order requires a drink and size. An agreement to wait can retain an unknown size. A final ticket is locked until restart.

## Quick local state checks

`dotnet run --project Tests/AnythingElse.Tests.csproj`

The dependency-free .NET 10 harness checks ticket invariants. It does not test Unity import, microphone, SDK connection, or audible conversation. To inspect the same state transitions in Play mode without consuming voice minutes, enable **Show Development Checks** on the scene root. Those buttons are explicitly scripted tests, not AI dialogue.

## Audio

The encounter loads the doorbell and outcome WAVs from `Assets/Resources/CafeAudio`. Restart (including Start voice) plays the synthesized doorbell. A complete accepted order plays `PrinterConfirmed.wav`. Incomplete orders and waiting stay silent. A customer leaving without buying plays `OrderCancelled.wav` and retains NO SALE on the ticket. Repeated confirmations of the same drink and size do not reprint; a confirmed amendment does. Restart permits a new ticket for the same order. Inspector clip assignments override the defaults.

The two outcome clips were generated offline with ElevenLabs Sound Effects v3 and exported as unedited WAVs. They require no API calls during gameplay. Prompts and generation settings are preserved in `Docs/AudioGeneration.json`; the doorbell remains deterministically synthesized. Order confirmation represents agreement on drink and size, not payment or serving a drink.

Official SDK reference: https://elevenlabs.io/docs/eleven-agents/libraries/unity

## SDK packaging repair

ElevenAgents v0.1.0 is now embedded at `Packages/io.elevenlabs.agents`. This checked-in copy overrides the cache and is included when cloning the repository. The original Git package shipped import-visible documentation without metadata and developer test projects. Stable metadata has been added, and upstream vendor test fixtures are preserved in Unity-ignored `TestProject~` and `Tests~` folders. Runtime, Editor and Plugins files and their original metadata are unchanged. See the package's `LOCAL_PATCHES.md` for its pinned upstream commit.

Unity resolved the embedded package and compiled it. After clearing historical messages and refreshing, the Console showed zero entries. The unmodified SDK can still emit compiler warnings about its WebGL code on a future full rebuild; these are distinct from missing-metadata errors. Do not repair these files inside `Library/PackageCache`.

## macOS microphone prompt

macOS does not provide an Add button in its Microphone privacy list. Unity appears after requesting access. The conversation bridge uses Unity's explicit authorization API only in an iOS player. On macOS an explicit AVFoundation permission helper now runs before the local test or SDK capture. Merely opening Unity's microphone had returned silence without populating the permission list. An earlier unconditional authorization check could stop the connection before that input was opened.

After the script reloads, stop and restart Play mode, then press Start voice. Allow the macOS microphone prompt if it appears. If access was previously denied, enable Unity in System Settings → Privacy & Security → Microphone and restart the editor. This startup fix compiled in Unity. The user reports the microphone is enabled, and a live session registered transcripts; recognition accuracy still needs a spoken question test.

## Voice playback and live agent settings

The customer is a voice conversation. Captions are optional and start disabled. Start voice opens a new session with the agent's published system prompt, first message and voice settings; Unity does not override them. If you publish an agent change while a session is open, disconnect and reconnect to test a fresh session.

Start voice enables the customer's AudioSource, restores its volume, clears Unity's editor audio mute, and keeps audio capture running while the app is in the background. The customer's source remains spatial but uses a three-metre minimum distance for clear playback across the counter. Global operating-system output selection and volume remain under the user's control.

Use Test speakers for a short, locally synthesized tone through the same customer source. This does not contact ElevenLabs. The microphone and customer-audio bars indicate the SDK's signal levels. Recognized turns counts final speech transcripts from the server, and Voice received becomes yes after output audio activity is observed; neither proves the physical speakers are audible. Show captions temporarily to inspect what the agent heard or replied. Disconnect now displays a disconnected status instead of leaving the old Listening message on screen.

If the speaker tone is silent, check Unity's Game view audio and macOS Sound output/device/volume. If the tone works but the customer is silent, check whether Customer audio moves and whether the agent has a configured voice. If Microphone stays flat when speaking, check macOS Sound input/device/level. If input moves but recognition is wrong, compare Show captions against the actual spoken question. Use headphones to avoid customer speech feeding back into recognition.

The project was observed receiving generic assistant dialogue before the user published the customer prompt. After publishing and starting a fresh session, Unity received voice audio and the user confirmed hearing the latte opening. The test session was ended by stopping Play mode. Meaningful responses to size/alternative questions and ticket outcomes still need testing. The supplied conversational prompt alone does not define ticket updates: also configure the confirm_customer_choice client tool from Docs/CustomerTool.json and the tool instructions in Docs/CustomerPrompt.txt when testing tickets.


## Selecting and testing the microphone

In Play mode, before Start voice, use the Input button to cycle through named Unity microphone devices. Refresh inputs after connecting hardware. Test mic captures locally for ten seconds and drives the meter without an ElevenLabs session; samples stay in memory and are discarded. No recording is saved or played. The same selected device is applied explicitly to the SDK when connecting, and the SDK microphone is unmuted. Input selection is locked during a test/session.

The microphone display uses a decibel scale and a short visual decay so quiet speech is visible. Raw RMS still feeds timing measurements without display gain. A flat meter while neither Test mic nor a session is running is expected. If the local test stays flat, check macOS Sound → Input → MacBook Pro Microphone and its input volume, plus Unity's microphone permission. A moving local meter proves capture, but recognition must still be checked with a spoken question and optional captions.

Verified: scripts compiled without errors and the new controls rendered in Play mode with MacBook Pro Microphone enumerated. The local test completed with no signal, and the user confirmed the meter remains flat while speaking. The next diagnostic is the macOS Sound input meter and input volume; capture and correct recognition remain unresolved.


## macOS native permission helper

System Settings showed no Unity entry under Microphone even though macOS Sound input responded. Added a small AVFoundation helper with source at Native~/macOS/MicrophonePermission.m and a universal arm64/x86_64 dylib at Assets/Plugins/macOS/libAnythingElseMicrophone.dylib. Only macOS Editor/player import it. It checks the usage-description key and requests access only when authorization is undetermined. Unity awaits the OS decision before capturing; denial produces an actionable message. The player microphone usage description is configured too. No privacy database edits or permission resets are performed.

Rebuild from the repository root with `sh Native~/macOS/build.sh`. On this machine, the active command-line SDK was newer than the Xcode linker; the successful build used `AE_SDK_PATH=/Applications/Xcode.app/Contents/Developer/Platforms/MacOSX.platform/Developer/SDKs/MacOSX14.0.sdk sh Native~/macOS/build.sh`. Source and binary are both included.

Verification: native exports and both architectures checked; Unity compiled and invoked the helper without DLL/entry-point errors. Test mic reached the permission-wait state. The request remained undetermined and Unity was still absent from the permission list on reinspection. The helper now times out after 45 seconds and cancels on component destruction. Quit Unity and reopen the project from Unity Hub before retrying Test mic; successful permission and capture remain unresolved. No OS permission was changed. Apple documents that an undecided/denied audio permission yields silence: https://developer.apple.com/documentation/avfoundation/avcapturedevice/authorizationstatus(for:)


## Verified standalone Mac microphone test

After restarting through Hub, the Editor issue persisted. Use Anything Else → Build macOS voice test (outside Play mode) to build Builds/AnythingElseVoiceTest.app. The build completed with zero Console warnings/errors, launched successfully, and Test mic showed macOS access: allowed, Input signal detected, and a nonzero microphone meter. This verifies the player can capture the built-in microphone. The editor's permission failure remains separate and unresolved; do not assume the editor is repaired. Voice recognition and ticket outcomes in the standalone app still need a live spoken test.

Open the app, choose MacBook Pro Microphone, and click Test mic. Once its ten-second local check finishes, press Start voice and ask the customer what size they want. The local test saves no recordings and contacts no external service; Start voice uses ElevenLabs.


## Confirmed Unity Hub microphone attribution failure

The macOS tccd log identified the responsible process as com.unity3d.unityhub and rejected its microphone request because the Hub lacks com.apple.security.device.audio-input. The requesting Editor is com.unity3d.UnityEditor5.x. Read-only inspection of both Mach-O signatures confirmed the Editor has audio-input permission entitlement and the Hub does not. Resetting the Editor microphone entry alone did not solve the issue.

Quit the open Unity Editor, then double-click Tools/Open-Unity.command in Finder. It reads the required Editor version from ProjectSettings/ProjectVersion.txt and opens this project directly through macOS LaunchServices, passing -projectPath explicitly. It makes no changes to the Hub, app signatures, entitlements, or privacy database. In the directly launched Editor, run Play → Test mic, allow the microphone prompt, then test Start voice with “What size?” Verified: the launcher opened AnythingElse in Unity 6000.6.11f1; the user saw and allowed the prompt. Editor HUD showed macOS access: allowed. After stopping/restarting Play mode to clear the old permission wait, the user confirmed the microphone meter moves inside Unity. Open through this launcher while the Hub entitlement issue persists. The user also confirmed Start voice followed by “What size?” produces the expected spoken reply inside Unity Play mode. The Editor voice pipeline is verified when launched directly; the Hub launch path remains defective.


## Authored café scene

CafeEncounter now contains the visual environment in the saved scene, visible without entering Play mode. Tiny Café furnishings are reused: counter, espresso station, cups, table/chairs, plants, door and back wall. The added public café area has a ceiling, oak floor, sage paneling, framed street windows, a menu, pendant lights, payment terminal and ticket printer.

The supplied FBX is instantiated as the player’s first-person body and an adapted customer across the counter. The customer has the apron removed and a blue shirt. Because the FBX has rigid meshes rather than a skeleton, arm poses are saved as separate generated meshes; the original FBX and .blend are unchanged. The customer has a restrained idle sway; facial lip-sync and full-body animations are not implemented.

The main camera sits at the player barista’s eye position behind the counter, with their own hands visible. The player’s head is hidden only from that camera. There is no separate colleague barista or floating window greeting. Both customer sleeves have fitted openings with the distorted source cuffs removed. Hold right mouse in Game view to look around (release to use the UI), including toward the espresso station. The ticket remains on the upper right, and voice controls sit along the bottom. Voice settings opens input selection, local microphone/speaker tests, captions and agent ID. The existing ElevenLabs agent and ticket-state logic are reused; the customer audio emitter is placed near the model's mouth.

Use Anything Else → Build café visual scene outside Play mode to regenerate the authored layout. This replaces only the generated Café — authored environment root and saves CafeEncounter. Do not use it after hand-editing that root without saving a copy. A pre-authoring scene backup is in Library/AnythingElse/CafeEncounter.before-visual.unity. ScenePreview.png and SceneOverview.png show the rendered view and layout.


Choice-driven encounter (December 3, 2026): Customer1 has the `confirm_customer_choice` client tool attached and published. Its first message is empty so the player greets first. The customer makes decisions from their motivations and the actual conversation; offering drip is not required to succeed. The game reacts to confirmed tool updates, never to keywords in the barista transcript. A refusal keeps the current drink. Accepting a different drink changes the ticket and clears an unconfirmed size. Confirmed orders and agreements to wait can still be revised. Only leaving closes the encounter and marks NO SALE, preserving the previously confirmed order on the cancelled receipt.

The customer nods at order confirmation, moves aside when agreeing to wait, and moves away after a farewell when leaving. Departure uses a simple transform motion because the supplied character is unrigged. The customer disappears outside the counter area and voice disconnects; Restart restores position, visibility, and a blank ticket. Full walking or facial animation is not implemented. In Play mode, Anything Else → Check customer scene reactions verifies these transitions locally without contacting ElevenLabs. Test outcomes describe the scene contract, not required dialogue or forced agent choices.

Voice settings shows confirmation-tool status and a level-based estimated reply gap. A spoken response without a ticket update indicates a tool/configuration issue; do not fill the ticket by searching the barista transcript for keywords. Automated state checks cover both branches, but each published-agent path still needs a live microphone run. The dashboard currently uses Realtime mode, Eleven Realtime v1 Max, with Emma; report the actual speech pipeline rather than assuming a separate ASR/LLM/TTS stack.


## Speech animation, cash register and coffee service

The authored scene includes a cash register with the current drink/size and service status. After the customer confirms a complete order, a labelled takeaway cup appears on the pickup mat. Collect exact cash with **P** or the Collect button, then press **E** or click Serve to hand it over. Paid complete orders marked accepted or waiting are eligible; unpaid, incomplete, cancelled and already served orders cannot be served. The cup size and label follow the latest confirmed ticket.

The handoff raises a rigid arm assembly and moves the cup to the receiving hand over 1.2 seconds. The ticket marks SERVED and locks the delivered order, while the customer receives a contextual game-state update through the existing ElevenLabs session. After a short pause and any current speech, the customer departs with the cup. Restart restores the customer and arm, removes the delivered cup, and clears the ticket. Payment now uses a simulated exact-cash exchange. Making change, drink preparation and a skeletal walk cycle are not implemented.

`CafeSpeechAnimation` uses the customer's output audio level to smoothly open a small stylized mouth opening and returns to the supplied smile in silence. The static FBX has separate mouth meshes; this is amplitude-driven animation, not phoneme/viseme lip sync. The original FBX is unchanged.

Use **Anything Else → Add register and coffee service** in edit mode to rebuild just these scene props. In Play mode, **Anything Else → Check speech animation and service** runs the offline integration check; it must not interrupt a live voice session. Checks cover opening/closing the mouth, the visible cup and register, handoff, departure, and restart. A fresh live conversation is still needed to assess natural lip timing and the agent's reaction to delivery.


## Little Café scene corrections

The visible café name is **Little Café**, including the receipt HUD, cash register and menu generator. The decorative red mug and its coffee surface are hidden. The register was brought 0.34 metres toward the barista and shifted inward so its drawer and display remain in frame.

The customer's torso uses the original shirt geometry with the outstretched sleeve regions trimmed, fitted short sleeves and recessed shoulder joins. This avoids deforming the torso when lowering the T-pose arms. The receiving sleeve follows the handoff arm. The source character FBX is unchanged. **Anything Else → Fix Little Café scene** reapplies these targeted changes in edit mode without rebuilding the room.


## Cash payment and refunds

After a complete confirmed order, **P / Collect** records the menu total and animates a cash token into the opening register drawer. Once the drawer closes, **E / Serve** becomes available. Menu prices are flat for the current prototype: latte $4.50 and drip $2.75 for all sizes; no tax, surcharges, tips or change calculation. This is entirely in-game currency. The register mechanism sound is locally synthesized and is not an ElevenLabs-generated effect.

A customer can still change their mind after paying. A changed drink or size invalidates the old payment and requires its exact amount to be returned with **R / Return** before a new charge or coffee handoff. A customer cancelling a paid order waits for the refund before departing. Invalid tool updates do not change payment state; duplicate payments, refunds and delivery are rejected. Restart clears this encounter's simulated payment, pending refund, drawer and cash token. Keyboard shortcuts pause while Voice settings is open.

Payment/refund completion sends the active ElevenLabs session a contextual world-state update. It does not fabricate spoken barista dialogue or use the customer's generated text as proof of payment. A live microphone run is still required to judge the agent's response to those updates. **Anything Else → Check payment and refunds** runs the offline Play-mode integration check; run it separately from the service check and with no active voice conversation.

## Planned customer variety

Use the CUSTOMER selector before starting voice. Rae is a rushed commuter, Camille is a friendly regular, Jules is indecisive with a $3 budget, and Noor is particular about a large latte. The profiles share Customer1 and its Emma voice, with distinct clothing/hair palettes on the supplied character model. Each fresh session sends six DynamicVariables: customer_name, customer_personality, customer_situation, preferred_drink, preferred_size and customer_budget. The published prompt in CustomerPrompt.txt references these variables. Profiles influence decisions without prescribing acceptance, waiting or cancellation.

After service, the customer finishes the handoff, gives a brief farewell and leaves. Unity allows a short speech pause, with a six-second maximum before starting departure; new speech cannot freeze an exit already in progress. Pending refunds and handoff completion still block departure. A clear barista goodbye ending an unserved encounter is interpreted by the agent, which is instructed to confirm cancellation through the ticket tool and wait for any refund. After she leaves and the voice session closes, Next customer cycles profiles; the selector can also choose one directly.

Reference: https://elevenlabs.io/docs/eleven-agents/customization/personalization


## Ticket recovery and speaker echo (December 7, 2026)

A connected voice does not itself write the ticket. The agent must call confirm_customer_choice for its own decision. The published prompt now calls that tool before speaking the confirmation, with pre-tool speech Off and execution Immediate, so an interrupted reply does not lose the update. A barista suggestion still cannot write a customer choice. Evidence is the customer confirmation to be spoken after tool success.

Prevent speaker echo is enabled in Voice settings: microphone transmission pauses while customer audio plays and for a short tail, then resumes automatically. Wait until her reply finishes before speaking. With headphones, disable the setting if you want to interrupt her. This is turn-taking protection rather than acoustic echo cancellation.

For an explicit live test in Play mode, use Anything Else > Check live voice ticket (uses ElevenLabs credits). It skips active conversations, starts Rae, sends synthetic greeting/size questions through the actual SDK session, verifies real tool updates unlock payment, then disconnects. Results: Library/AnythingElse/voice-ticket-checks.txt. This does not test microphone recognition. Start voice creates a new encounter after the test.


## Microphone noise gate (December 7, 2026)

Voice settings now includes a Microphone noise gate toggle and threshold slider. It is enabled by default at -48 dBFS, adjustable from -65 to -20 dBFS. Test mic shows raw and filtered levels and whether the gate is OPEN, CLOSED or BYPASSED. Start with the room quiet: move the threshold right (less negative) until the gate closes on background noise. Speak at your normal distance and lower it left if quiet words fail to open the gate. Tune for the actual microphone; -48 dBFS is a starting point, not a measured room calibration. Settings apply locally in the current Play session.

Captured native samples pass through a soft gate before PCM16 encoding and network transmission. Opening uses the configured level, closing uses a threshold 6 dB lower to prevent chatter, with a 180 ms hold, 3 ms attack and 90 ms release. This preserves short pauses and softens transitions. Raw metering remains available. Speaker-echo muting still overrides the processed samples. The local Test mic uses the same gate for its filtered level display.

The gate is level-based. It does not identify a person, direction or intent, remove noise while speech opens the gate, or reject equally loud background speech/keyboard transients. A microphone close to the player helps separate their level from surrounding sounds. WebGL/browser capture is outside this native hook and would need its own processing path.

The embedded SDK has a small local extension: ConversationOptions.InputAudioProcessor is forwarded through NativeSessionLauncher to UnityMicrophoneInput, which processes a reusable copy of each raw block before encoding. Preserve this extension when upgrading the package. The default null processor preserves the original SDK behavior. No vendor binary was changed.

Offline native encoding verification: Anything Else > Check microphone noise gate (offline), results at Library/AnythingElse/noise-gate-checks.txt. The check opens neither a real microphone nor a network session; it verifies silence, speech-level pass-through, raw-buffer preservation, bypass and final mute on the actual native encoder path. The pure C# suite now has 97 passing checks. Actual room rejection and spoken recognition need the user's playtest.

## Optimized prompt draft

The optimize-system-prompt branch (agtbrch_9801m98vp4ese4xrg8dfmypbw32e) now retains an always-active instruction to call confirm_customer_choice before speaking each choice/change, using Record Order Decision. Its trigger explicitly covers barista greetings, drink/size questions, clarification, prices/waits/availability and alternatives; it excludes served coffee and directs an unserved farewell to Leave Without Buying. The shortened persona/payment/served rules, two procedures and prompt-attached menu document were reviewed. These remain draft changes on that branch; Main and Unity's default agent routing were not switched. Publishing/merging and testing that optimized version are separate from the verified Main agent ticket flow.


## Daily shift and unavailable orders (December 7, 2026)

Click Start shift in the top panel to begin a daily run. The target is five successfully served customers. A customer approaches the counter and the voice session connects automatically when they arrive; greet them first. After their final departure, a random 5–15 second break runs before the next visitor approaches. The target counts completed service after handoff and departure; Left without buying is counted separately, so cancellations do not advance the quota. Pending refunds block departure and the next visitor. Customers are drawn from shuffled groups covering all five personalities without immediate repeats. The final customer leaves before the shift-complete summary appears. New shift resets the run; End shift stops a run early; Practice returns to manual selection.

Practice remains the initial mode, so entering Play does not open the microphone automatically. During a shift, manual profile selection/Next customer are disabled. Restart encounter restarts the current visitor without changing the run's counters. A manual reconnect during a shift preserves the ticket/payment snapshot and informs the agent of that state. Connection failures do not count as cancellations or generate a stream of new sessions; use Start voice to retry the current visitor, or End shift.

Alex is the fifth profile, Wants a cappuccino. Cappuccino cannot be sold by this game: the shared Main prompt now permits the initial request but keeps the ticket blank until Alex actually accepts latte or drip. The barista can explain the drinks and prices; Alex can agree or leave. There is no required persuasion phrase or fixed success outcome. If an alternative is chosen, its size must still be confirmed before payment. All profiles currently reuse the supplied static character model and Emma voice with different palettes.

Validation: 148 pure C# checks pass. An offline Unity shift check (Library/AnythingElse/check-shift.request) exercised arrival, refund hold, separate cancellation accounting, two successful handoffs/departures, automatic next visits, quota completion and return to practice. It temporarily uses a two-service goal and short breaks, then restores defaults. Results: Library/AnythingElse/shift-checks.txt. A real-agent test using synthetic barista text verified Alex requested cappuccino, left the ticket blank, then accepted a medium latte through actual client tools; results: unavailable-voice-checks.txt. UI Start shift also verified physical arrival and automatic voice connection, followed by End shift and Practice. A complete five-service spoken run and natural refusal branch still need playtesting.

The working Main agent prompt was published for unavailable requests. The inactive optimize-system-prompt branch's shortened prompt and Record Order Decision procedure were also updated with the exception, as draft edits; no merge or traffic routing change was made.


## Compact on-screen HUD (December 7, 2026)

The large title/role, customer, shift and status banners were replaced with small cream/sage chips. The cafe and counter geometry, camera, materials, menu board and gameplay logic were not changed for this redesign. The guest chip shows only the name; opening it reveals personality selection in practice. Start shift stays at the top right; an active shift shows small cup progress indicators. The adjacent ellipsis menu holds served/left results, restart, End shift, Practice/Next guest and Audio settings.

The blank receipt is hidden until a drink or cancellation exists. Its compact card shows drink, size, total and one status. Collection/refund/handoff prompts appear only when available. A small bottom capsule holds the turn indicator, microphone activity, Talk/Disconnect and Audio. Full connection diagnostics, captions and noise-gate controls remain behind Audio.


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


## Encounter polish — December 8, 2026

Main's prompt and shared confirm_customer_choice tool wording now require one spoken confirmation per barista turn. Successful ticket updates return a silent bookkeeping acknowledgement; evidence is an audit of the choice, not a script to repeat after the tool. Validation errors still return to the agent. The optimized branch remains a separate, unpublished draft; reconcile these rules before publishing it.

After a completed handoff or settled cancellation, the departure gate still waits for its brief farewell opportunity (with its existing six-second maximum). Voice now closes as the walk away begins, and Talk cannot reconnect during that walk. Refund and handoff requirements remain in force. The agent has at most one closing reply; a second bye or state update does not require another reply.

Audio > Calibrate room runs a five-second local quiet-room microphone sample. Stay silent, then use Test mic and speak normally at playing distance. Calibration uses the 90th percentile input level plus 8 dB, bounded to the existing -65 to -20 dBFS control range. It enables the gate and shows the measured ambient and selected threshold. Only level samples are collected for calibration; no recording is saved or sent. Test mic remains the separate ten-second speech check. A level gate cannot distinguish the player from equally loud surrounding speech.

The ellipsis menu offers Reflect on last guest after a visit completes. This optional panel keeps the last guest's actual first and closing response, their profile priority and the service result, followed by three reflection questions. It does not grade the player or infer happiness. Missing closing speech is explicitly labelled. The snapshot survives the next encounter reset, remains only in memory and adds no permanent banner.

The published persona rules now ask for reactions grounded in the encounter: urgency, price concerns, clarification, availability and alternatives before service; relief, gratitude, continued hurry or polite dissatisfaction afterwards as appropriate. A craving does not guarantee a happy ending.

Validation helpers must run separately: check-service.request checks offline handoff and reflection; check-conversation-fixes.request exercises Noor and Rae using synthetic barista text, the actual published ElevenLabs agent, real ticket tools/payment/handoff and departure; check-shift.request checks the offline shift lifecycle. Results are in Library/AnythingElse. The live helper uses ElevenLabs credits and does not validate human microphone recognition.

December 8 shift regression: offline Unity check COMPLETE, covering refund hold, separate no-sale accounting, different automatic arrivals, two paid handoffs/departures, quota completion and return to practice with no active voice.


## Presentation Mac app

Anything Else > Build presentation app exports a release Apple silicon build to Builds/Presentation/Anything Else.app using the current Mac build target settings. Stop Play mode first. The folder contains build-result.txt and READ ME.txt with launch and rehearsal instructions. The December 8 build succeeded with zero errors/warnings and was launched on this Mac; live ElevenLabs customer audio was observed. Complete human spoken shift and app-specific room calibration remain rehearsal checks. Internet is required. This arm64 build is for Apple silicon Macs; Intel Macs and Windows need separate compatible builds.


## Barista-led size question and app exit — December 8

Customers no longer volunteer their size in response to a general greeting or order question. The preset profile size is omitted from the model prompt; the customer chooses an affordable size only after the barista asks or offers an explicit size for acceptance. The opening tool snapshot keeps size empty and outcome open; the customer answer updates the ticket in the same turn. The receipt can show the selected drink while size is still pending, and payment stays locked until all options are confirmed. Main prompt published with these instructions.

Payment does not create a ready coffee. After payment, the barista decides when to press B/Prepare coffee. Preparation lasts three seconds with no cup displayed; only then does the cup appear and E/Hand over become available. Delays before preparation can be discussed naturally. A change or cancellation invalidates preparation and hides the cup; refunds and recollection must settle before preparing again. Preparation and ready state updates explicitly tell the agent that no handoff occurred. This is a simple preparation step, not a recipe minigame.

The ellipsis menu now includes Quit app in standalone builds. It stops the voice connection and exits; the button is disabled in the Unity Editor. Command-Q also remains available on Mac.

Final verification: payment/refund, preparation/service and daily-shift checks COMPLETE. Actual Main agent with synthetic barista text: Noor and Rae waited for a size question, then updated the real ticket and unlocked payment; payment alone displayed no cup; explicit preparation, handoff and departure passed. Distinct transcript segments are allowed; repeated size confirmations and duplicate transcript content are checked. Release Mac app rebuilt with zero warnings/errors and relaunched. Full human spoken app playthrough and in-game Quit click remain user checks; native automation could not reliably operate the fullscreen menu.
