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
  A lively, slightly exaggerated arcade city soundscape featuring engine hums, horns, basic urban background ambience, and clear physical impact cues for parcels and vehicles.
* **What are the 3 most important sounds, and why?**
  1. **Police Siren:** Instantly warns the player that they have triggered a pursuit and need to evade or slow down.
  2. **Box / Cargo Impact:** Tells the player when packages are taking damage or sliding inside the van without needing to look back.
  3. **Vehicle Horn & Engine Loop:** Grounds the driving feel and directly connects player input to pedestrian panic reactions.
* **How does sound help the player play? (Listening-only cues)**
  * **Off-Screen Police Alert:** Hearing the siren start lets the player know immediately when suspicion crosses the threshold, even if the police car is behind them.
  * **Cargo Safety:** Thud and impact sounds inform the player that their driving is too rough and parcels are taking damage.
  * **Delivery & Penalty Confirmation:** Distinct UI chimes confirm successful drop-offs or traffic violations without forcing the player to read HUD text mid-drive.

## 7. Sound List
| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|---|---|---|---|---|---|---|
| 1 | Van engine loop | SFX | Speed | While driving the delivery van | Internet (Link) | Conveys vehicle movement and acceleration | Planned |
| 2 | Vehicle horn | SFX | Key press (`H` / LMB) | Player presses horn inside van | Internet (Link) | Alerts pedestrians and triggers flee behavior | Planned |
| 3 | Vehicle crash / bump | SFX | Collision | Van collides with walls, props, or cars | Internet (Link) | Audio feedback for driving collisions | Planned |
| 4 | Box pickup / drop thud | Foley | Key press (`E`) / Collision | Picking up, dropping, or bumping cargo | Own recording | Gives tactile weight to parcel handling and damage | Planned |
| 5 | Police siren | SFX | Game state (Chase) | Police enters pursuit state | Internet (Link) | Warns player of active police chase | Planned |
| 6 | City street ambience | Ambience | Always on (2D Loop) | Throughout the city level | Internet (Link) | Fills background silence with light urban atmosphere | Planned |
| 7 | Delivery success / fine chime | UI | Enter area / Game state | Parcel delivered or traffic fine triggered | Internet (Link) | Clear positive/negative feedback for score events | Planned |

## 8. Credits & Licences
* *Links and CC0 / Royalty-Free licences will be added here once the final audio files are imported.*
