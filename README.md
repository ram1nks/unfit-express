# Unfit Express

A physics-driven, single-player logistics comedy game where a lone courier loads unstable packages into a delivery van and navigates chaotic city streets with reactive pedestrians and rule-enforcing traffic rules before time runs out.

## Team
| Name | Student No | GitHub | Role |
|---|---|---|---|
| Yakup Ramin Abdullayev | 240404007 | ram1nks | Gameplay Developer, Audio Design & Unity Integration |
| Ahmet Aydin | 2404040015 | ahmet-lab34 | UI & HUD Developer, LLM / AI Residents |

---

## 1. Concept
In **Unfit Express**, you play as an overworked courier racing against the clock in a stylized, low-poly urban district called **Porto Transit**. You must load parcels into your delivery van and drive across city streets to complete doorstep deliveries before the timer expires. Sharp turns, hard braking, and collisions cause cargo to take damage, while reckless driving, speeding, running red lights, or hitting pedestrians raises suspicion and adds fines. Your goal is to deliver all three target parcels on time while keeping a positive net payout after fines and cargo damage.

## 2. Genre & Mood
* **Genre:** Arcade Logistics & Driving Sim
* **Mood:** Fast-paced, chaotic, and lighthearted—balancing arcade driving tension with comedic cargo delivery pressure.

## 3. Core Loop
Pick up parcels → Load them into the van → Drive to glowing green drop-off zones (avoiding collisions, red lights, and pedestrians) → Deliver parcels to doorsteps → View end-of-run balance sheet and payout.

## 4. Controls
| Key | Action |
|---|---|
| W, A, S, D | Move (on foot) / Drive & Steer (in van) |
| Mouse | Camera Look (on foot) |
| Left Shift | Sprint (on foot) |
| E | Pick Up / Load / Take Out / Deliver Cargo |
| F | Enter / Exit Delivery Van |
| Space | Jump (on foot) / Handbrake (in van) |
| H / Left Click | Vehicle Horn |
| Tab / M | Open / Close Delivery Manifest |
| R | Restart (on End Screen) |

## 5. Scope
* **Playable Size:** 1 playable city district (`PortoTransit`, ~216×216 m) with a loading depot, 24×24 road/ground network, cycling traffic lights (8 intersections), speed bumps, parked cars, 1 delivery van, 3 parcel types (Light, Heavy, Oversized), 9 reactive pedestrian NPCs, minimap, and 3 glowing doorstep delivery zones (Cottage, Pizzeria, Post Office) with a 3-minute countdown timer.
* **Out of Scope:** Multiplayer, multiple playable vehicles, vehicle customization, dynamic weather systems, and full NavMesh police vehicle chases.

## 6. Audio Vision & Setup
* **Audio Mixer (`Assets/Audio/GameAudioMixer.mixer`):** Configured with three groups: **Music**, **SFX**, and **Ambience**, routed through a centralized `AudioManager` singleton.
* **What does the world sound like?**
  A lively, slightly exaggerated arcade city soundscape featuring engine hums, horns, urban background ambience, and clear physical impact cues for parcels and vehicles.
* **What are the 3 most important sounds, and why?**
  1. **Police Siren:** Instantly warns the player that suspicion crossed the threshold and they need to slow down or drive carefully.
  2. **Box / Cargo Handling & Impact:** Confirms when packages are picked up, loaded, dropped, or taking damage without needing to look back.
  3. **Vehicle Horn & Engine Loop:** Grounds the driving feel and directly connects player input to pedestrian panic reactions.
* **How does sound help the player play? (Listening-only cues)**
  * **Off-Screen Alert:** Hearing the siren start lets the player know immediately when suspicion crosses the threshold (≥ 40).
  * **Cargo Feedback:** Crisp pickup/drop foley and scrape sounds confirm parcel handling and rough driving.
  * **Delivery & Penalty Confirmation:** Distinct UI chimes confirm menu interactions, drop-offs, or traffic violations without forcing the player to read HUD text mid-drive.

## 7. Sound List
| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|---|---|---|---|---|---|---|
| 1 | Van engine loop (`VanEngineLoop.wav`) | SFX | Speed | While driving the delivery van (3D Mono, Loop, pitch by speed) | Freesound (`lumamorph`) | Conveys vehicle speed and acceleration | **Implemented** |
| 2 | Vehicle horn (`VehicleHorn.wav`) | SFX | Key press (`H` / LMB) | Player presses horn inside van (3D Mono) | Freesound | Alerts pedestrians and triggers flee behavior | **Implemented** |
| 3 | Box pickup (`BoxPickup.wav`) | Foley | Key press (`E`) | Picking up a parcel (3D Mono, pitch/vol variation) | Own recording (Yakup Ramin Abdullayev) | Gives weight and tactile feedback to lifting parcels | **Implemented** |
| 4 | Box drop / load (`BoxDrop.wav`) | Foley | Key press (`E`) | Dropping, loading into van, or delivering cargo (3D Mono, pitch/vol variation) | Own recording (Yakup Ramin Abdullayev) | Confirms parcel placement and impact weight | **Implemented** |
| 5 | Footsteps (`Footstep_Single.wav`) | Foley | Movement | Courier walking/sprinting on foot (3D Mono, random pitch/vol) | Freesound (`audioninja001`) | Grounds character movement on asphalt/concrete | **Implemented** |
| 6 | City street ambience (`CityAmbience.wav`) | Ambience | Always on (2D Loop) | Outdoor city streets (2D Stereo, Streaming) | Freesound (`be_a_hero_not_a_patriot`) | Establishes lively urban background atmosphere | **Implemented** |
| 7 | Manifest / UI click (`UIClick.wav`) | UI | UI click | Opening/closing manifest (`Tab`/`M`) or menus (2D Stereo) | Freesound (`packsmithy`) | Crisp interface interaction feedback | **Implemented** |
| 8 | Tire screech / brake | SFX | Speed / Key press (`Space`) | Sharp turns or handbrake (3D Mono) | Planned | Signals loss of traction and high cargo-slide risk | Planned |
| 9 | Vehicle crash / bump | SFX | Collision | Van collides with walls, props, or cars (3D Mono) | Planned | Audio feedback for driving collisions | Planned |
| 10 | Van door open / close | Foley | Key press (`F`) | Entering or exiting the delivery van (3D Mono) | Own recording (Yakup Ramin Abdullayev) | Tactile mechanical feedback for boarding | Planned |
| 11 | Cardboard box scrape | Foley | Collision / Speed | Parcels sliding/taking damage inside the van (3D Mono) | Own recording (Yakup Ramin Abdullayev) | Warns player of shifting cargo behind them | Planned |
| 12 | Police siren | SFX | Game state (Suspicion ≥ 40) | Suspicion threshold reached (3D/2D Loop) | Planned | Warns player of active police alert | Planned |
| 13 | Pedestrian shout / gasp | Voice / SFX | Distance (3D) | Van approaches fast or honks nearby (3D Mono) | Planned | Confirms pedestrian AI entered flee state | Planned |
| 14 | Warehouse hum ambience | Ambience | Enter area | Inside loading depot area (2D Stereo) | Planned | Distinguishes depot zone from open streets | Planned |
| 15 | Upbeat arcade background music | Music | Game state (Gameplay) | Active delivery run (2D Stereo Loop) | Planned | Maintains energetic, comedic pacing | Planned |
| 16 | Delivery success chime | UI | Enter area | Parcel delivered in doorstep drop-zone (2D Stereo) | Planned | Positive reward feedback for completed delivery | Planned |
| 17 | Traffic fine / damage alert | UI | Game state | Running red light or parcel taking damage (2D Stereo) | Planned | Immediate negative feedback for penalty events | Planned |

## 8. Credits & Licences
* **UI, HUD & AI Residents:** Designed and developed by Ahmet Aydin. The HUD, manifest and end screen build on first versions by Yakup Ramin Abdullayev.
  * **User interface:** Main menu, pause, How to deliver, settings (volume, mouse sensitivity, display and graphics), credits, delivery manifest with city map, and the end-of-run receipt, all in one shipping-label style. Includes the UI artwork and the `Tools > Unfit Express > Build UI` editor tool that generates the screens.
  * **HUD:** Next-stop card with direction arrow, countdown timer, fine and damage stickers, minimap with road route, cargo condition tags, speed and net-payout panel, suspicion gauge with police warning, key hints, interaction prompts, and adjustable HUD size.
  * **LLM / AI residents:** Three customers (Odete, Tonino and Iris) the player can talk to, each with their own personality and memory of the conversation, who react to parcel condition, remaining deliveries and fines. Replies stream from a local language model (Ollama, `qwen3.5:4b`), with prewritten lines when the AI is unavailable. Setup is in [`AI_RESIDENTS.md`](AI_RESIDENTS.md).
* **Own Foley Recordings (`BoxPickup.wav`, `BoxDrop.wav`):** Recorded by Yakup Ramin Abdullayev.
* **Freesound Assets:**
  * `VanEngineLoop.wav` — *eight-cylinder-engine-idling.wav* by `lumamorph` (Freesound)
  * `Footstep.wav` / `Footstep_Single.wav` — *footsteps-concrete-asphalt.wav* by `audioninja001` (Freesound)
  * `CityAmbience.wav` — *city-ambience-pedestrian-subway-outside-night-distant-traffic-trains-and-railway-station-announcements-stereo-preview.wav* by `be_a_hero_not_a_patriot` (Freesound)
  * `UIClick.wav` — *soft-click-synth-soft-satisfying-idle-game-sounds.wav* by `packsmithy` (Freesound)
  * `VehicleHorn.wav` — Freesound (link/licence to be added)
```[cite: 26]
