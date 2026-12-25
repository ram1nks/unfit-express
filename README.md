# Unfit Express

A physics-driven, single-player logistics comedy game where a lone courier loads unstable packages into a delivery van and drives through a city with reactive pedestrians, traffic lights and police before time runs out.

## Team and courses
**Team: Apex Deliveries**

This one repository is submitted to two courses.

| Course | Who | What is assessed |
|---|---|---|
| Game Design Studio | Team: Yakup Ramin Abdullayev and Ahmet Aydin | The game |
| Game Audio Design | Solo: Yakup Ramin Abdullayev | The game's audio: sound design, own recordings, sourcing, editing, mixer and integration (sections 10 to 12) |

The Game Audio Design teacher allowed this game to be reused. Ahmet Aydin's work belongs to Game Design Studio only.

| Name | Student No | GitHub | Role |
|---|---|---|---|
| Yakup Ramin Abdullayev | 240404007 | ram1nks | Gameplay Developer, Audio Design & Unity Integration |
| Ahmet Aydin | 2404040015 | ahmet-lab34 | UI & HUD Developer, LLM / AI Residents |

---

## 1. Concept
In **Unfit Express**, you play as an overworked courier racing against the clock in a stylized, low-poly urban district called **Porto Transit**. You load parcels into your van, drive across the city and hand each one to its customer. Crashes and fast speed bumps damage the cargo, while speeding, red lights and hitting pedestrians add fines and raise the police's suspicion. Deliver all three parcels on day one to earn day two, and end with as much money as you can.

## 2. Genre & Mood
* **Genre:** Arcade Logistics & Driving Sim
* **Mood:** Fast-paced, chaotic and lighthearted, balancing arcade driving tension with comedic cargo delivery pressure.

## 3. Core Loop
Load parcels at the depot → Drive to the customer (watching lights, speed, bumps and pedestrians) → Take the right parcel out of the van → Set it down by the customer and, if you like, chat → Read the receipt → Next day.

## Gameplay Video
[Watch the gameplay video (Level 1, 3:20)](https://drive.google.com/file/d/1bcrelWiZHubglNA7T59ihvI3mNLYSPrn/view?usp=sharing)

## 4. How to Run
From a clean Windows 10 or 11 PC (64-bit). Unity is not needed to play.

1. Download the build (v1.1):[ https://github.com/ram1nks/unfit-express/releases/tag/v1.1](https://github.com/ram1nks/unfit-express/releases/download/v1.1/ApexDeliveries_Final_Build.zip)
2. Right-click the zip and choose **Extract All**. Do not run the game from inside the zip.
3. To have the customers talk with AI, set up Ollama first (once per PC, needs internet):
   1. Install Ollama from <https://ollama.com/download> (about 2 GB).
   2. Open PowerShell and run `ollama pull qwen3.5:4b` (about 3.3 GB).
   3. Leave Ollama running (its icon sits in the system tray). If it is not running, start it with `ollama serve`.
4. Open the extracted folder and double-click the game's `.exe`. If Windows SmartScreen appears, choose **More info**, then **Run anyway**.
5. The game starts at the Main Menu. **How to deliver** shows the rules and controls.

**Without Ollama or the model** the game still plays to the end: customers answer with prewritten lines and the chat shows why.

To open the project instead: install Unity **6000.3.19f1**, add the folder in Unity Hub and press **Play**.

## 5. The AI Feature
| | |
|---|---|
| Where it runs | Locally, on the player's PC. No internet or API key once downloaded |
| Model | `qwen3.5:4b` (Apache License 2.0), served by Ollama at `http://127.0.0.1:11434` |
| What the player does | Delivers a parcel, or presses **T** next to a customer, and types in English |
| What it changes | The customer's words and mood, an extra charge for a badly damaged parcel, and a fine for swearing |
| What the code checks | Reply format, length (2 sentences, 200 characters), allowed moods, charge limits |
| If it fails | A prewritten line is used; the game never waits on the model to keep running |

More in [`AI_RESIDENTS.md`](AI_RESIDENTS.md).

## 6. Unity Version and Packages
Unity **6000.3.19f1** (Unity 6.3). Main packages: Universal Render Pipeline 17.3.0, Input System 1.19.0, Unity UI 2.0.0, Unity Recorder 5.1.8 (trailer only). The full list is in [`Packages/manifest.json`](Packages/manifest.json).
## 7. Controls
| Key | Action |
|---|---|
| W, A, S, D | Walk (on foot) / Drive and steer (in van) |
| Mouse | Look around (on foot) |
| Left Shift | Sprint (on foot) |
| Space | Handbrake (in van) |
| F | Get in or out of the van |
| E | Pick up, load, open the van's cargo list, deliver |
| 1, 2, 3 (or numpad) | Take that parcel from the open cargo list |
| H / Left Click | Horn (in van) |
| Tab / M | Delivery manifest with city map |
| T | Talk to a customer, then type and press Enter |
| Esc | Leave a conversation / Pause / Back in menus |
| C | Next day (receipt, after delivering all three) |
| R | Run it again (receipt) |

Menus also work with the arrow keys or W/S, and with a gamepad's stick, D-pad and B (back). Driving and walking are keyboard and mouse only.

## 8. Rules and Economy

### Parcels and days
| Parcel | Weight | Day one: customer, pay | Day two: customer, pay |
|---|---|---|---|
| Light | 5 kg | Cottage (Odete), 100 | Rosa's House (Dona Rosa), 150 |
| Heavy | 25 kg | Pizzeria (Tonino), 180 | City Hall (Bartolomeu), 250 |
| Oversized | 50 kg | Post Office (Iris), 300 | Greta's House (Greta), 400 |

* **Time:** 3:00 on day one, 3:30 on day two. Each second left after all three deliveries pays 2.
* **Day two** opens only after all three parcels are delivered on day one. If time runs out, day one is played again.
* **Money** carries over to day two, including a debt. Deliveries, fines, damage and time start again. Starting from the Main Menu resets the money.

### Driving
* The van builds speed gradually, up to 50 km/h.
* Holding more than about 40 km/h for 1.5 s is speeding (at most one fine every 8 s).

### Fines and penalties
| Offence | Cost | Suspicion |
|---|---|---|
| Speeding | 25 | +8 |
| Red light | 40 | +15 |
| Hitting a pedestrian | 120 | +50 |
| Police ticket | 80 | none, it clears suspicion |
| Swearing at a resident | 100 | none, the chat closes |
| Badly damaged parcel (30% or more) | 15 to 50, taken by the customer | none |

### Cargo damage
* Damage comes only from **crashes** (growing with the impact) and from **speed bumps** taken above 30 km/h.
* Heavier parcels take more: the multiplier is 1 (light), 1.5 (heavy) and 2 (oversized). Damage lowers the pay for that parcel.

### Police
* Suspicion fades by 1 every 3 s. From 40 the HUD shows a police warning.
* Above 60 a police car chases the van. When it catches up the van is stopped, an officer walks over and writes a ticket for 15 s. The clock keeps running.

### Residents
* Residents speak English only. A Turkish message gets a warning, a second one ends the chat (no fine).

## 9. Scope
* **Playable size:** one city district (about 216×216 m) used on two days, with a loading depot, a road grid, traffic lights at 8 intersections, speed bumps, parked cars, 1 delivery van, 3 parcel types, 9 pedestrians, a police chase, a minimap, 6 delivery customers and two levels.
* **Out of scope:** multiplayer, multiple playable vehicles, vehicle customization, dynamic weather and police path finding (the police car follows the van's trail).

## 10. Audio Vision & Setup
* **Audio Mixer (`Assets/Audio/GameAudioMixer.mixer`):** Configured with three groups: **Music**, **SFX**, and **Ambience**, routed through a centralized `AudioManager` singleton.
* **What does the world sound like?**
  A lively, slightly exaggerated arcade city soundscape featuring engine hums, horns, urban background ambience, and clear physical impact cues for parcels and vehicles.
* **What are the 3 most important sounds, and why?**
  1. **Police Siren:** Tells the player that a police car is coming and the van is about to be stopped.
  2. **Box / Cargo Handling & Impact:** Tells the player when packages are picked up, loaded, dropped, or taking damage without needing to look back.
  3. **Vehicle Horn & Engine Loop:** Grounds the driving feel and directly connects player input to pedestrian panic reactions.
* **How does sound help the player play? (Listening-only cues)**
  * **Off-Screen Alert:** Hearing the siren tells the player that a police car is coming for the van (suspicion above 60).
  * **Cargo Feedback:** Crisp pickup/drop foley and scrape sounds report parcel handling and rough driving.
  * **Delivery & Penalty Feedback:** Distinct UI chimes mark menu interactions, drop-offs, or fines without forcing the player to read HUD text mid-drive.

## 11. Sound List
| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|---|---|---|---|---|---|---|
| 1 | Van engine loop (`sfx_van_engine_loop_01.wav`) | SFX | Speed | While driving the delivery van (3D Mono, Loop, pitch by speed) | Freesound (`Lumamorph`, CC BY 4.0) | Conveys vehicle speed and acceleration | **Implemented** |
| 2 | Vehicle horn (`sfx_van_horn_01.wav`) | SFX | Key press (`H` / LMB) | Player presses horn inside van (3D Mono) | Freesound (`14FValtrovaT`, CC BY-NC 3.0) | Alerts pedestrians and triggers flee behavior | **Implemented** |
| 3 | Box pickup (`sfx_box_pickup_01.wav`) | Foley | Key press (`E`) | Picking up a parcel (3D Mono, pitch/vol variation) | Own recording (Yakup Ramin Abdullayev) | Gives weight and tactile feedback to lifting parcels | **Implemented** |
| 4 | Box drop / load (`sfx_box_drop_01.wav`) | Foley | Key press (`E`) | Dropping, loading into van, or delivering cargo (3D Mono, pitch/vol variation) | Own recording (Yakup Ramin Abdullayev) | Marks parcel placement and impact weight | **Implemented** |
| 5 | Footsteps (`sfx_courier_footstep_01.wav`) | Foley | Movement | Courier walking/sprinting on foot (3D Mono, random pitch/vol) | Freesound (`audioninja001`) | Grounds character movement on asphalt/concrete | **Implemented** |
| 6 | City street ambience (`amb_city_loop_01.wav`) | Ambience | Always on (2D Loop) | Outdoor city streets (2D Stereo, Streaming) | Freesound (`be_a_hero_not_a_patriot`) | Establishes lively urban background atmosphere | **Implemented** |
| 7 | Manifest / UI click (`ui_menu_click_01.wav`) | UI | UI click | Opening/closing manifest (`Tab`/`M`) or menus (2D Stereo) | Freesound (`packsmithy`, CC BY 4.0) | Crisp interface interaction feedback | **Implemented** |
| 8 | Tire screech (`sfx_tire_screech_01.wav`) | SFX | Skidding | Sharp turns, braking at speed or handbrake (3D Mono, Loop) | Freesound (`SGAK`) | Signals loss of traction and high cargo-slide risk | **Implemented** |
| 9 | Vehicle crash (`sfx_van_crash_01.wav`) | SFX | Collision | Van hits walls, props or cars (3D Mono) | Freesound (`squareal`) | Audio feedback for driving collisions | **Implemented** |
| 10 | Van door (`sfx_van_door_01.wav`) | Foley | Key press (`F`) | Entering or exiting the delivery van (3D Mono) | Freesound (`YleArkisto`, CC BY 4.0) | Tactile mechanical feedback for boarding | **Implemented** |
| 11 | Cargo damage knock (`sfx_cargo_scrape_01.wav`) | Foley | Collision / Speed | Parcels taking damage inside the van (3D Mono) | Freesound (`gusgus26`) | Warns player that the cargo behind them was hurt | **Implemented** |
| 12 | Police siren (`sfx_police_siren_01.wav`) | SFX | Game state (police chase) | While the police chase the van, until the officer reaches it (Loop) | Freesound (`craigsmith`) | Warns the player that the police are coming | **Implemented** |
| 13 | Pedestrian shout, man and woman (`voice_pedestrian_shout_01.wav`, `voice_pedestrianfemale_shout_01.wav`) | Voice / SFX | Distance (3D) | Pedestrian flees, hurries or is hit (3D Mono) | Freesound (`klankbeeld`, `thanvannispen`, CC BY 4.0) | Shows that the pedestrian noticed the van | **Implemented** |
| 14 | Warehouse ambience (`amb_warehouse_loop_01.wav`) | Ambience | Enter area | Inside loading depot area (2D Stereo, Loop) | Freesound (`caseymoura`, CC BY 3.0) | Distinguishes depot zone from open streets | **Implemented** |
| 15 | Background music (`music_city_loop_01.wav`) | Music | Game start | Menu and delivery runs (2D Stereo, Loop) | Freesound (`Seth_Makes_Sounds`) | Maintains energetic, comedic pacing | **Implemented** |
| 16 | Delivery success chime (`ui_delivery_chime_01.wav`) | UI | Delivery | Parcel delivered at a doorstep (2D Stereo) | Freesound (`Qvantor`) | Positive reward feedback for completed delivery | **Implemented** |
| 17 | Fine / wrong address alert (`ui_fine_alert_01.wav`) | UI | Game state | Any fine, or delivering to the wrong address (2D Stereo) | Freesound (`Breviceps`) | Immediate negative feedback for penalty events | **Implemented** |

All project sounds are 48 kHz / 16-bit WAV, peak -1 dB, named `category_object_action_01`.

## 12. Credits & Licences
* **Game audio (Game Audio Design, and the audio work of the team project):** Yakup Ramin Abdullayev.
* **UI, HUD & AI Residents (Game Design Studio):** designed and developed by Ahmet Aydin. The HUD, manifest and end screen build on first versions by Yakup Ramin Abdullayev.
  * **User interface:** Main menu, pause, How to deliver, settings (volume, mouse sensitivity, display and graphics), credits, delivery manifest with city map, and the end-of-run receipt, all in one shipping-label style. Includes the UI artwork and the `Tools > Unfit Express > Build UI` editor tool that generates the screens.
  * **HUD:** Next-stop card with direction arrow, countdown timer, fine and damage stickers, minimap with road route, cargo condition tags, speed and net-payout panel, suspicion gauge with police warning, key hints, interaction prompts, and adjustable HUD size.
  * **LLM / AI residents:** customers the player can talk to, each with their own personality and memory of the conversation, who react to parcel condition, remaining deliveries and fines. Replies stream from a local language model, with prewritten lines when the AI is unavailable.
* **Own Foley Recordings (`sfx_box_pickup_01.wav`, `sfx_box_drop_01.wav`):** Recorded by Yakup Ramin Abdullayev.
* **Freesound Assets:**
  * `sfx_van_engine_loop_01.wav`: [Eight-cylinder engine idling.wav](https://freesound.org/people/Lumamorph/sounds/636066/) by `Lumamorph`, **CC BY 4.0** (converted and level-matched)
  * `sfx_courier_footsteps_01.wav` / `sfx_courier_footstep_01.wav`: [footsteps-concrete-asphalt.wav](https://freesound.org/people/audioninja001/sounds/455056/) by `audioninja001`, CC0
  * `amb_city_loop_01.wav`: [city ambience, pedestrian subway, outside, night](https://freesound.org/people/be_a_hero_not_a_patriot/sounds/332783/) by `be_a_hero_not_a_patriot`, CC0
  * `ui_menu_click_01.wav`: [Soft click, synth (Soft & Satisfying Idle Game Sounds)](https://freesound.org/people/packsmithy/sounds/876571/) by `packsmithy`, **CC BY 4.0** (converted and level-matched)
  * `sfx_van_horn_01.wav`: [Short-horn.wav](https://freesound.org/people/14FValtrovaT/sounds/419698/) by `14FValtrovaT`, **CC BY-NC 3.0** (<https://creativecommons.org/licenses/by-nc/3.0/>, non-commercial use only)
* **Freesound sounds added for the final build** (trimmed, level-matched and, where noted, looped from the site's MP3 previews):

| File | Original sound | Author | Licence |
|---|---|---|---|
| `music_city_loop_01.wav` | [Easy Going Music Loop](https://freesound.org/people/Seth_Makes_Sounds/sounds/691837/) | `Seth_Makes_Sounds` | CC0 |
| `amb_warehouse_loop_01.wav` | [ambience warehouse.wav](https://freesound.org/people/caseymoura/sounds/445490/) (looped) | `caseymoura` | **CC BY 3.0** |
| `ui_delivery_chime_01.wav` | [Purchase Ka-Ching](https://freesound.org/people/Qvantor/sounds/878619/) | `Qvantor` | CC0 |
| `ui_fine_alert_01.wav` | [Buzzer sounds (Wrong answer / Error)](https://freesound.org/people/Breviceps/sounds/493163/) | `Breviceps` | CC0 |
| `sfx_tire_screech_01.wav` | [car screech.wav](https://freesound.org/people/SGAK/sounds/467794/) (looped) | `SGAK` | CC0 |
| `sfx_van_crash_01.wav` | [Car Crash](https://freesound.org/people/squareal/sounds/237375/) | `squareal` | CC0 |
| `sfx_van_door_01.wav` | [Sliding door of a van](https://freesound.org/people/YleArkisto/sounds/332853/) | `YleArkisto` | **CC BY 4.0** |
| `sfx_cargo_scrape_01.wav` | [Cardboard hit 01.wav](https://freesound.org/people/gusgus26/sounds/121187/) | `gusgus26` | CC0 |
| `sfx_police_siren_01.wav` | [R18-45-European Siren.wav](https://freesound.org/people/craigsmith/sounds/479900/) (looped) | `craigsmith` | CC0 |
| `voice_pedestrian_shout_01.wav` | [man screaming HEY breaking voice.wav](https://freesound.org/people/klankbeeld/sounds/368824/) | `klankbeeld` | **CC BY 4.0** |
| `voice_pedestrianfemale_shout_01.wav` | [women_scream_AAA.aiff](https://freesound.org/people/thanvannispen/sounds/9429/) | `thanvannispen` | **CC BY 4.0** |

CC BY 3.0: <https://creativecommons.org/licenses/by/3.0/>. CC BY 4.0: <https://creativecommons.org/licenses/by/4.0/>.

### Art assets
All 3D packs are free packs from the Unity Asset Store, used under the [Standard Unity Asset Store EULA](https://unity.com/legal/as-terms).

**Third-party assets (3D packs, fonts and sounds by other authors) stay under their own licences. This repository grants no rights to them: please do not reuse or redistribute them from here.**

| Pack | Publisher | Licence | In the game |
|---|---|---|---|
| [Low Poly Houses Free Pack](https://assetstore.unity.com/packages/slug/243926) | Palmov Island | Unity Asset Store EULA | Yes |
| [Low Poly Environment](https://assetstore.unity.com/packages/slug/315184) | Sky Den Games | Unity Asset Store EULA | Yes |
| [Low Poly Character Collection 3](https://assetstore.unity.com/packages/slug/388758) | Hodaart | Unity Asset Store EULA | Yes |
| [FREE Cartoon Car Pack - Simple Vehicles](https://assetstore.unity.com/packages/slug/282425) | OlyPoly | Unity Asset Store EULA | Yes |
| [Free Pack - Boxes](https://assetstore.unity.com/packages/slug/422134) | PolyOne Studio | Unity Asset Store EULA | Yes |

| Font | Author | Licence |
|---|---|---|
| Archivo | The Archivo Project Authors | SIL Open Font License 1.1 |
| Permanent Marker | Font Diner, Inc. | Apache License 2.0 |

The UI artwork in `Assets/UI` was made for this project.
## 13. Known Bugs and Limits
* Hitting a kerb side-on counts as a crash and can damage the cargo.
* The police car has no collision: it can pass through vehicles and objects.
* The warning from suspicion 40 to 60 has no sound; the siren plays only during a chase.
* The courier cannot jump.
* The Freesound sounds added for the final build were made from the site's high-quality MP3 previews and converted to WAV, so they are not lossless originals.
* The horn is **CC BY-NC 3.0**: fine for coursework, not for commercial release.
* `sfx_courier_footsteps_01.wav` is in the project but not used.
* `Tools > Unfit Express > Place Residents` places only the day-one residents; do not run it on `PortoTransit_Level2`.

## 14. AI Disclosure
| AI tool | Used for |
|---|---|
| Claude (Anthropic) | Writing and editing C# scripts, debugging, UI tooling, editing and level-matching sound files, documentation |
| `qwen3.5:4b` through Ollama | In the game only: the customers' replies, generated while you play |

No other AI tools were used. Scripts written or changed with Claude say so in their first line, for example `// Written with Claude; edited by Ramin: van driving physics`.
