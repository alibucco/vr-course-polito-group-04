# 1984: MEMORY HOLE

### Ministry of Truth Training Simulation

*An immersive educational experience inspired by George Orwell's* **1984**

## SYNOPSIS

### WELCOME, RECRUIT.

*1984: Thinkpol* is a first-person educational desktop experience, designed for students and newcomers to George Orwell’s *1984*. It does not ask players to rebel against the Party. Instead, it places them inside its machinery and asks them to become one of the people who keeps it alive.
The experience unfolds through a sequence of Ministry simulations, each set in a different environment and focused on a different form of oppression. At first, every task appears routine: follow instructions, inspect the space, complete the procedure. As players move from one simulation to the next, however, they slowly discover what those procedures mean for the people subjected to them.
Rooms, objects, sounds, and traces left behind become pieces of someone else’s life. A private memory can become evidence; a hidden object can become a crime. Players explore these environments, interact with what they find, make choices, and carry out actions that become increasingly difficult to accept.
The spaces are cold, brutalist, and almost empty. Concrete walls, isolated lights, red accents, telescreens, and cameras create the feeling that privacy has already disappeared. Recorded announcements, Ministry messages, and impersonal evaluations make every action feel watched and judged.

Each simulation raises the emotional stakes. What begins as obedience becomes discomfort; what seems like duty becomes complicity. By embodying an agent of the oppressive system, players experience Orwell’s world not only as a dystopia to study, but as a place where fear, control, and the loss of humanity can be felt from within.


## Assignment 0: WORKING DOCUMENT

[Open the living A0 document](https://docs.google.com/document/d/1eLbUYFEiOthodwEE9L-YCi8bgh6uRNUWNQqJSzcR38c/edit?usp=sharing)

## Assignment 1: Blockout reference

For A1, the team will block out the apartment room shown in the three
references below, drawn from the graphic novel by Derrien and Torregrossa
and Michael Radford's film adaptation of *1984*. The room is a restricted,
lived-in domestic space with a prominent surveillance screen, worn walls,
and simple furnishings.

<p align="center">
  <img src="Docs/reference-graphic-novel-derrien-torregrossa-02.png"
       alt="Apartment reference from the graphic novel"
       width="600">
</p>

<p align="center">
  <img src="Docs/reference-michael-radford-film-1984-01.jpg"
       alt="Apartment reference from Michael Radford's 1984 — first view"
       width="600">
</p>

<p align="center">
  <img src="Docs/reference-michael-radford-film-1984-02.jpg"
       alt="Apartment reference from Michael Radford's 1984 — second view"
       width="600">
</p>

## Assignment 2: Textures, assets and lighting
External Assets
| Asset or pack | Creator | Source | Used in the project |
| --- | --- | --- | --- |
| Old Knife | clintbellanger | [Sketchfab](https://sketchfab.com/3d-models/old-knife-1e87a7112b9e465c9d236bb9debc9048) | Knife |
| Old used Dinnerware | PNLACARA | [Sketchfab](https://sketchfab.com/3d-models/old-used-dinnerware-43dec63fce444e1080a2a85ababdf472) | Fork |
| Soviet Old Chair | Skilletik | [Sketchfab](https://sketchfab.com/3d-models/soviet-old-chair-92ce37374bc64229a3caef78e54a5fac) | Chair |
| Mechanical Table | Mehdi Shahsavan| [Sketchfab](https://sketchfab.com/3d-models/mechanical-table-6da03934179a4347ae835e79bc9fccef) | Desk |
| PlateA | BotondBencsik| [Sketchfab](https://sketchfab.com/3d-models/platea-1ca4e736a7184b628544f07f7d614971) | Plate |
| An old metal cup | Netiks | [Sketchfab](https://sketchfab.com/3d-models/an-old-metal-cup-880d9ae0c16b4b59a3af97c93e0627a2) | Mug |
| Kitchen counter with sink | Zlat | [Sketchfab](https://sketchfab.com/3d-models/kitchen-counter-with-sink-ad9518f2a396411b8052d45575201dae) | Sink |
| Old Kitchen Shelf | Coozy |  [Sketchfab](https://sketchfab.com/3d-models/old-kitchen-shelf-5da9ec510dfe453b8504e5fd206b062c) | Shelf |
| Gas Stove | Lyskilde | [Sketchfab](https://sketchfab.com/3d-models/gas-stove-056ccf898f9e49acb6e3e370deabf184) | Stove |
| Pan | Mark.Arthur | [Sketchfab](https://sketchfab.com/3d-models/pan-164c6ec5890f4e349b277e05ca7a5057) | Pan number 1 |
| Kitchen Pan | Simal Mai | [Sketchfab](https://sketchfab.com/3d-models/kitchen-pan-a7b510c1abd245b08a8f49cc80421fdd) | Pan number 2 | 
| Rusty Bed | UrNgons | [Sketchfab](https://sketchfab.com/3d-models/rusty-bed-e162e6533b224d769edb54cf55f7a62b) | Bed | 
| Folded Wrinkled Paper | pozo3d | [Sketchfab](https://sketchfab.com/3d-models/folded-wrinkled-paper-9a1d10ebb9a241ffa37b6f6df4adc1f0?utm_source=chatgpt.com) | Map |
| Generic Historical Hardback Book | cedeon | [Sketchfab](https://sketchfab.com/3d-models/generic-historical-hardback-book-0283a4e6c0364efc812e11ac5473137c) | BooK |
| Polaroid Photo Sample | Edoardo Galati | [Sketchfab](https://sketchfab.com/3d-models/polaroid-photo-sample-fe1d05e189dc4da197f6ba2717abe182) | Polaroid Photo |
| broken mirror | morff | [Sketchfab](https://sketchfab.com/3d-models/broken-mirror-5542db6ae060468f8f8525842546aec7) | Mirror |
| Old table | EricKos | [Sketchfab](https://sketchfab.com/3d-models/old-table-c1391f05e2a046ef9bd91945caf75fb8?utm_source=chatgpt.com) | Table |

## Assignment 3: Interaction

**Scene to open:** `Assets/Scenes/A3-Interaction.unity`  
**Setup:** Single scene. The scene carries forward the furnished apartment environment and lighting developed for A2.  
**Project type:** Desktop

### Four decisions

- **Sensor:** A `SphereCastAll` projected from the first-person camera detects interactables in front of the player. The small radius makes targeting small objects practical without removing the need to look at them.
- **Signifier:** Inspectable evidence uses a red Fresnel edge glow while targeted. Narrative reveal objects deliberately avoid this generic cue: the mirror is found as part of the room investigation, while the mattress is intended to be signalled by an ultraviolet clue.
- **Contract:** `IInteractable`, extended by focus, click, and scroll interfaces. `PlayerInteractor` only communicates through these contracts, without checking concrete object types.
- **Feedback:** Each interaction confirms itself through a visible state change: the television knob rotates and produces a red screen flicker; the door swings open; the desk drawers slide outward; the mirror slides aside; the mattress lifts to expose a hidden book; and evidence moves into the centre of the player's view with a dossier panel.

### Interactable objects (non-VR projects)

| Object | Class | How to trigger it | What happens |
| --- | --- | --- | --- |
| Television knob | `TVKnobInteractable` | Target it and scroll with the mouse wheel or trackpad | The knob rotates through discrete steps and triggers a red flicker on the television screen. |
| Door | `DoorInteractable` | Target it and left-click | The door swings open from its hinge and can be clicked again to close. |
| Left desk drawer | `DrawerInteractable` | Target it and left-click | The left drawer slides outward; click again to return it to its closed position. |
| Right desk drawer | `DrawerInteractable` | Target it and left-click | The right drawer slides outward; click again to return it to its closed position. |
| Mirror | `MirrorRevealInteractable` | Target it and left-click | The mirror slides aside, revealing a concealed Polaroid. |
| Polaroid | `InspectableInteractable` | Target it and left-click; press `Esc` to return | The complete 3D Polaroid moves into the centre of the player's view and displays a Ministry evidence dossier. |
| Map | `InspectableInteractable` | Hold `C` to crouch beneath the central table, then left-click; press `Esc` to return | The hidden 3D map moves into the inspection view and displays its own dossier. |
| Mattress | `MattressRevealInteractable` | Target the mattress and left-click | The mattress and blanket lift together, exposing the concealed book below. |
| Book | `InspectableInteractable` | Reveal it by lifting the mattress, then left-click; press `Esc` to return | The prohibited book moves into the inspection view and displays its evidence dossier. |

### Notes for the reviewer

Use the desktop first-person controller. The television uses mouse-wheel/trackpad scrolling; evidence, the door, and reveal objects use the left mouse button. Hold `C` to crouch below the central table. `Esc` closes an active evidence inspection. The interaction sequence deliberately progresses from environmental discoveries (mirror, mattress) to inspectable pieces of evidence (Polaroid, map, book).

## Assignment 4: Responsive Feedback

**Scene to open:** `Assets/Scenes/A4-Feedback.unity`
**Built on:** A3 scene, <what changed or was added>

### Audio on interactions
| Interaction (object) | Sound | Mixer group |
| --- | --- | --- |
| Drawer opening and closing | Wooden sliding sound | SFX |
| Map inspection | Paper rustling | SFX |
| Book inspection | Page rustling | SFX |
| Polaroid inspection | Distant memory | SFX |
| Mirror interaction | Scraping and movement sound | SFX |
| Mattress interaction | Fabric rustling | SFX |
| Evidence release | Object impact sound | SFX |
| Memory Hole activation | Mechanical movement and warning alarm | SFX |
| Door opening and closing | Door movement sound | SFX |

### Physics behavior
- **What it is:** Collectible objects fall under gravity and 
  collide with the surrounding environment when released by 
  the player.
- **Where it lives:** The book, the Polaroid photograph, 
  and the map.
- **Linked to an interaction?** Yes, the evidence collection 
  and release interaction.
- **How to see it:** Enter Play mode, collect one of the 
  three objects, and press Esc to release it. Observe the 
  object falling and colliding with the floor.

### Sequenced animation (at least two chained steps)
- **What it is:** The operating cycle of the Memory Hole,
  a mechanism used to destroy collected evidence.
- **Steps, in order:**
  1. The lever moves down and the hatch closes simultaneously.
  2. The red warning light flashes for a few seconds,
     indicating that the destruction process is underway.
  3. The hatch opens and the lever returns to its initial
     position simultaneously.
  4. The mechanism returns to its idle state, ready for
     another activation.
- **Built with:** An Animator state machine using Animation
  Clips and supporting C# scripts.
- **Linked to an interaction?** Yes, the evidence disposal
  interaction at the Memory Hole.
- **How to see it:** Enter Play mode and collect one of the
  three collectible objects (the book, the Polaroid photograph,
  or the map) by clicking on it. Press E to exit the inspection
  view and carry the object in the player's left hand.
  Approach the Memory Hole and interact with it to trigger
  the animation sequence.

### Soundscape
- **Audio Mixer asset:** Assets\Audio\Ambient.mixer
- **Groups:** SFX, Environment.
- **Ambience:** A continuous ambient sound plays throughout the environment, reinforcing the oppressive atmosphere of the room.
- **Object sound effects (beyond interactions):** Television static noise
- **Snapshots (optional):** None

### Notes for the reviewer
Use the desktop first-person controller. The television
knobs are operated using mouse-wheel or trackpad scrolling,
while other interactive objects are activated using the
left mouse button.

Interact with the mattress and the mirror to reveal the
hidden book and Polaroid photograph, respectively.
Hold `C` to crouch under the central table and discover
the map.

Press `E` to exit the evidence inspection view and carry
the object in the player's left hand, or press `Esc` to
release the carried object. Collected evidence can be
disposed of by interacting with the Memory Hole.
