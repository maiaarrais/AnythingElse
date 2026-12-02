# CART 498 production and evaluation record

## Current status

The café source converted successfully through Unity 6000.6.11f1 and was visually checked in Play mode. The scene's imported-model reference was repaired and saved. ElevenAgents v0.1.0 is installed and the bridge compiles in the editor. Customer position and camera direction were corrected. The current open-front café model leaves the customer side visually sparse.

The supplied ElevenLabs agent ID is configured and appears in Play mode. Its dashboard prompt and client tool configuration have not been inspected; no live speech exchange has been tested, and no generative printer WAV has been produced. The spoken-exchange milestone and full course architecture/media requirement remain unverified. Earlier licensing/import blockers applied to the initial scaffold session and are now resolved for the open editor.

## Generative components

| Component | Role | Architecture / evidence to retain |
| --- | --- | --- |
| ElevenAgents speech recognition | Player audio becomes a transcript | Record configured ASR provider/model; recognition is an input stage |
| ElevenAgents language model | Produces customer dialogue text and structured tool calls | Record exact model, provider, settings and prompt. Document its actual architecture from its model card rather than guessing |
| ElevenLabs voice model | Synthesizes the generated reply aloud | Record exact voice ID and TTS model. Do not assert a proprietary architecture not disclosed by its provider |
| Stable Audio Open 1.0 (planned) | Generates a short printer sound offline | Text-conditioned latent diffusion: T5 text conditioning, diffusion transformer, waveform autoencoder. Save model version, prompt, seed, inference settings, unedited output and edited WAV |
| Unity/C# | Renders graphics, plays WAVs and maintains ticket state | These deterministic systems are not additional generative AI architectures |
| Blender assets | Authored environment and character | Reused authored 3D media; not AI-generated in this project |

The planned media types are generated dialogue text and generated audio. The report should identify the language model's documented generation architecture separately from Stable Audio Open's audio diffusion architecture. Two products, or two voices, do not by themselves establish two architectures. The generated printer effect must actually exist and be used before documenting it as completed.

The current ElevenAgents route is a speech-to-text → language model → text-to-speech pipeline. It gives a spoken input/output experience, but should not be described as a single native audio-to-audio network.

## Printer production

Suggested prompt: “A small thermal receipt printer feeds one short café order ticket, dry motor whirr and crisp paper cut, close recording, no speech, no music.” Generate a short clip with Stable Audio Open; trim silence, normalize without clipping, and export WAV into `Assets/Audio`. Retain generation settings and the original output separately. Unity simply plays this exported asset when the ticket changes. A synthesized placeholder or recorded Foley must not be attributed to Stable Audio Open.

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
- [Stable Audio Open architecture](https://stability.ai/news-updates/stable-audio-open-research-paper)
- [Stable Audio Open 1.0 model card](https://huggingface.co/stabilityai/stable-audio-open-1.0)
