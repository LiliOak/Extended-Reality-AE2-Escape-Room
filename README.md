# Project: Perceptual Dungeon - An XR Escape Room

**Duration:** University Coursework (3 Months)  
**Tools:** Unity, C#, Meta XR Interaction Toolkit, Meta Quest 3

## Gameplay

<img width="475" height="257.5" alt="image" src="https://github.com/user-attachments/assets/03a8dea8-472a-479a-a228-aa0b3a5f8868" />

## Project Overview


"Perceptual Dungeon" is a VR escape room built for the Meta Quest 3. The project focused on designing and implementing core XR interactions - locomotion, perceptual manipulation, and multi-modal input - to create a cohesive and immersive horror-puzzle experience. The goal was to leverage the unique capabilities of VR to create puzzles that would be impossible in the real world.


## Technical & Design Breakdown

### 1. Locomotion Design: Context-Aware Movement

We implemented a hybrid locomotion system to maximize both comfort and immersion, adapting the technique to the context of each puzzle.

- **Room-Scale for Presence:** The initial puzzle chamber was designed to fit a standard 4m x 4m play area. This allowed users to physically walk and crouch to explore, leveraging natural movement to foster a strong sense of **Place Illusion (PI)** and eliminate artificial motion, a known cause of cybersickness [3, 4].

- **Arm-Cycling for Large-Scale Navigation:** For the expansive final maze, we implemented an arm-swinging (arm-cycling) technique. This was chosen because it maps a natural physical motion to virtual movement, providing a more embodied and less nauseating experience than joystick-based smooth locomotion [1, 2]. This technique was critical for creating a maze larger than the user's physical space without breaking immersion.

### 2. Perceptual & Sensory Manipulation: Engineering Impossible Puzzles

We used XR's ability to manipulate perception to create the core "wow" moments of the experience.

- **Dynamic World Scaling:** The most significant manipulation occurs after the maze puzzle. Upon completion, the entire environment scales up around the player, creating the visceral illusion that they have been shrunk to the size of a toy. This directly leverages the egocentric nature of VR to create a disorienting, unforgettable effect that is impossible outside of XR.

- **Multi-Sensory Fear Induction:** The spider chase sequence uses a layered approach:
  - **Haptic Feedback:** A heartbeat-like rumble intensifies as the spider approaches, mimicking physiological panic and increasing presence [6].
  - **3D Spatial Audio:** Spider hisses and clicks are rendered in 3D space, allowing users to locate the threat without direct line-of-sight, building tension and aiding spatial awareness.
  - **Horror Genre Leverage:** VR's immersive nature amplifies fear responses, making the horror theme a tool for enhancing user engagement and emotional impact [7, 8].

### 3. XR-Specific Interactions: Choosing the Right Input Modality

We deliberately matched input modalities to the cognitive and physical demands of each puzzle.

- **Hand Tracking for Intuitive Selection:** The number-lock puzzle used bare-hand tracking to push buttons. This provided a direct, natural metaphor for interaction, reducing the cognitive load for a simple selection task and increasing the sense of direct manipulation [9, 10].

- **Controllers for Precision & Feedback:** For the buzzwire and roll-a-ball puzzles, we used controllers. They provided:
  - **Haptic Feedback:** Delivered a sharp "buzz" on failure, mimicking the tactile feedback of the real-world game and improving performance through sensory reinforcement [6].
  - **Precision & Affordance:** The physical joystick offered finer control for the ball maze than hand-tracking could, and its familiar design provided clear affordances for interaction [10].

### 4. Value-Added Elements: A Cohesive Horror Experience

Beyond the core mechanics, we focused on atmosphere and narrative payoff.

- **Atmosphere & Ambiance:** A consistent horror aesthetic—low lighting, eerie soundscapes, and a derelict dungeon setting—was used to build tension from the start, a critical factor for memorable escape rooms [11].

- **The Spider Chase Climax:** This sequence acts as the narrative and sensory climax. By combining the perceptual manipulations (audio, haptics) with a direct threat, we created a "4D cinema" style moment that peaks the user's senses, resulting in a highly memorable and impactful escape [11, 12].


## References

[1] [MazeRunVR: An Open Benchmark for VR Locomotion Performance](https://dl.acm.org/doi/abs/10.1145/3334480.3383035)  
[2] [Evaluating the effects of four VR locomotion methods](https://dl.acm.org/doi/10.1145/3225153.3225175)  
[3] [Cybersickness: Perception of Self-Motion in Virtual Environments](https://doi.org/10.1162/pres.1992.1.3.311)  
[4] [Walking > walking-in-place > flying, in virtual environments](https://doi.org/10.1145/311535.311589)  
[6] [A comparison of the effects of haptic and visual feedback on presence in virtual reality](https://www.sciencedirect.com/science/article/pii/S107158192100135X)  
[7] [A multi-method approach to compare presence, fear induction and desensitization in survival horror games](https://www.sciencedirect.com/science/article/pii/S1875952122000623)  
[8] [Exploring User Reactions and Mental Models Towards Perceptual Manipulation Attacks in Mixed Reality](https://www.usenix.org/conference/usenixsecurity23/presentation/cheng-kaiming)  
[9] [Enhancing Presence in Virtual Reality](https://publicationslist.org/data/melslater/ref-344/bjop.12305.pdf)  
[10] [A Comparative Study of Hand Gesture and Controller Input](https://ieeexplore.ieee.org/abstract/document/10269728)  
[11] [Designing for Atmosphere in Immersive Experiences](https://journals.sagepub.com/doi/full/10.1177/15554120231190648)  
[12] [Understanding the 4D Cinema Experience](https://dl.acm.org/doi/abs/10.1145/2543698.2543703)
