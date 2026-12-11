# Unfit Express

A physics-driven, single-player logistics comedy game where a lone courier loads unstable packages into a delivery van and navigates chaotic city streets with reactive pedestrians and rule-enforcing police before time runs out.

## Team
| Name | Student No | GitHub | Role |
|---|---|---|---|
| Yakup Ramin Abdullayev | 240404007 | ram1nks | Gameplay Developer, Audio Design & Unity Integration |

---

## 1. Concept
In **Unfit Express**, you play as an overworked courier racing against the clock in a stylized, low-poly urban district called Porto Transit. You must load parcels into your delivery van and drive across city streets to complete doorstep deliveries before the timer expires. Because parcels are physically simulated, sharp turns and collisions cause cargo to slide or take damage, while reckless driving or running red lights alerts police patrols. Your goal is to deliver at least two target parcels on time while keeping a positive net payout after fines and cargo damage.

## 2. Genre & Mood
* **Genre:** Physics-Based Logistics & Driving Sim
* **Mood:** Fast-paced, chaotic, and lighthearted—balancing arcade driving tension with comedic cargo delivery pressure.

## 3. Core Loop
Pick up parcels → Load them into the van → Drive to drop-off zones (avoiding collisions and police) → Deliver parcels to doorsteps → View end-of-run payout and score.

## 4. Controls
| Key | Action |
|---|---|
| W, A, S, D | Move (on foot) / Drive & Steer (in van) |
| Left Shift | Sprint (on foot) |
| E | Pick Up / Drop Cargo / Enter & Exit Van |
| Space | Jump (on foot) / Handbrake (in van) |
| H / Left Click | Vehicle Horn |
| Tab / M | Open Delivery Manifest / Map |

## 5. Scope
* **Playable Size:** 1 playable city level with a loading depot, city roads, 1 delivery van, 3 parcel types, pedestrian NPCs, 1 police patrol car, and 3 delivery drop-zones (~5–10 minutes per run).
* **Out of Scope:** Multiplayer, multiple playable vehicles, vehicle customization, and complex dynamic weather systems.

## 6. Audio Vision
* **What does the world sound like?**
  A lively, slightly exaggerated arcade city soundscape featuring engine hums, horns, urban background ambience, and clear physical impact cues for parcels and vehicles.
* **What are the 3 most important sounds, and why?**
  1. **Police Siren:** Instantly warns the player that they have triggered a pursuit and need to evade or slow down.
  2. **Box / Cargo Impact:** Tells the player when packages are taking damage or sliding inside the van without needing to look back.
  3. **Vehicle Horn & Engine Loop:** Grounds the driving feel and directly connects player input to pedestrian panic reactions.
* **How does sound help the player play? (Listening-only cues)**
  * **Off-Screen Police Alert:** Hearing the siren start lets the player know immediately when suspicion crosses the threshold, even if the police car is behind them.
  * **Cargo Safety:** Thud and scrape sounds inform the player that their driving is too rough and parcels are taking damage.
  * **Delivery & Penalty Confirmation:** Distinct UI chimes confirm successful drop-offs or traffic violations without forcing the player to read HUD text mid-drive.

## 7. Sound List
| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|---|---|---|---|---|---|---|
| 1 | Van engine loop | SFX | Speed | While driving the delivery van (3D) | Internet (Link) | Conveys vehicle speed and acceleration | Planned |
| 2 | Vehicle horn | SFX | Key press (`H` / LMB) | Player presses horn inside van (3D) | Internet (Link) | Alerts pedestrians and triggers flee behavior | Planned |
| 3 | Tire screech / brake | SFX | Speed / Key press (`Space`) | Sharp turns or handbrake (3D) | Internet (Link) | Signals loss of traction and high cargo-slide risk | Planned |
| 4 | Vehicle crash / bump | SFX | Collision | Van collides with walls, props, or cars (3D) | Internet (Link) | Audio feedback for driving collisions | Planned |
| 5 | Van door open / close | Foley | Key press (`E`) | Entering or exiting the delivery van (3D) | Own recording (Yakup Ramin Abdullayev) | Tactile mechanical feedback for boarding | Planned |
| 6 | Box pickup / drop thud | Foley | Key press (`E`) / Collision | Picking up, dropping, or bumping cargo (3D, pitch variation) | Own recording (Yakup Ramin Abdullayev) | Gives weight to parcel handling and impact | Planned |
| 7 | Cardboard box scrape | Foley | Collision / Speed | Parcels sliding inside the van bed (3D) | Own recording (Yakup Ramin Abdullayev) | Warns player of shifting cargo behind them | Planned |
| 8 | Footsteps (concrete) | Foley | Movement | Courier walking/sprinting on foot (3D, random pitch/vol) | Internet (Link) | Grounds character movement on streets | Planned |
| 9 | Police siren | SFX | Game state (Chase) | Police enters pursuit state (3D) | Internet (Link) | Warns player of active police chase | Planned |
| 10 | Pedestrian shout / gasp | Voice / SFX | Distance (3D) | Van approaches fast or honks nearby (3D) | Internet (Link) | Confirms pedestrian AI entered flee state | Planned |
| 11 | City street ambience | Ambience | Always on (2D Loop) | Outdoor city streets (2D) | Internet (Link) | Establishes lively urban background atmosphere | Planned |
| 12 | Warehouse hum ambience | Ambience | Enter area | Inside loading depot area (2D/3D) | Internet (Link) | Distinguishes depot zone from open streets | Planned |
| 13 | Upbeat arcade background music | Music | Game state (Gameplay) | Active delivery run (2D Loop) | Internet (Link) | Maintains energetic, comedic pacing | Planned |
| 14 | Delivery success chime | UI | Enter area | Parcel placed in doorstep drop-zone (2D) | Internet (Link) | Positive reward feedback for completed delivery | Planned |
| 15 | Traffic fine / damage alert | UI | Game state | Running red light or parcel taking damage (2D) | Internet (Link) | Immediate negative feedback for penalty events | Planned |
| 16 | Manifest / UI button click | UI | UI click | Opening/closing manifest (`Tab`/`M`) or menus (2D) | Internet (Link) | Crisp interface interaction feedback | Planned |

## 8. Credits & Licences
* *Links and CC0 / Royalty-Free licences will be added here once the final audio files are imported.*
