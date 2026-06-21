# Claw Machine Simulator 🕹️

[![Unity Version](https://img.shields.io/badge/Unity-2022.3+-blue.svg?style=for-the-badge&logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/Language-C%23-green.svg?style=for-the-badge&logo=c-sharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/Platform-PC%20%2F%20Mobile-orange.svg?style=for-the-badge)](https://unity.com/)

A 3D physics-based simulation of a classic arcade claw machine built in Unity. This project focuses on realistic mechanical controls, collision handling, and joint physics to replicate the authentic crane game experience.

---

## ✨ Key Features

*   **3-Axis Claw Movement:** Smooth and responsive claw positioning across X, Y, and Z axes using standard input configurations.
*   **Physics-Driven Claw Mechanics:** Utilizes Unity's Rigidbody physics, Configurable Joints, and Hinges to simulate realistic cable swinging and claw gripping.
*   **Prize Reward Detection:** Integrated trigger zones and tag-based validation to automatically detect when a prize is successfully dropped into the collection chute.
*   **Dynamic Prize Spawning:** Clean script structure to randomize and populate the prize machine bowl with objects using distinct mesh colliders.
*   **State-Driven Game Loop:** Robust architecture managing game states including `Idle`, `MovingClaw`, `Dropping`, `Grabbing`, `Retracting`, and `PrizeEvaluation`.

---

## 🛠️ Technical Stack & Architecture

*   **Engine:** Unity Engine (C#)
*   **Physics Subsystem:** Unity 3D Physics (Rigidbodies, Mesh Colliders, Physic Materials for friction control).
*   **UI System:** Unity UI Canvas for tracking game credits, timers, and collection stats.

### Core Architecture Components
*   `ClawMovementController.cs`: Handles player inputs, claw translations, and boundary clamping.
*   `ClawGripController.cs`: Controls the opening/closing mechanics of the claw fingers and triggers the joint anchors upon contact with a prize.
*   `PrizeZone.cs`: Monitors the drop chute via trigger collision detection and fires events to award points or tickets.
*   `ArcadeManager.cs`: The central Singleton controller regulating the game economy (inserting coins, session timers, and overall game state machine).

---

## 🚀 Getting Started

Follow these steps to open and run the simulator locally:

### Prerequisites
*   Unity Hub installed.
*   **Unity 2022.3 LTS** or higher recommended.

### Setup & Installation
1. Clone the repository to your local machine:
```bash
   git clone [https://github.com/Essauwk/Claw-Machine.git](https://github.com/Essauwk/Claw-Machine.git)
```
Open Unity Hub.

Click Add -> Add project from disk.

Select the Claw-Machine folder and open it.

In the Project window, navigate to Assets/Scenes/ and open the primary gameplay scene.

Press the Play button at the top of the editor.

🕹️ Controls & Gameplay
Insert Coin / Start: Press the UI Start button to initialize the claw session timer.

Positioning: Use the Arrow Keys or WASD to position the crane directly above your target prize.

Drop & Grab: Press Spacebar to drop the claw. The claw will automatically descend, close its grip on contact, and retract.

Reward: The crane will automatically return to the drop zone. If your prize lands in the chute, your score updates!

👤 Author
Mahmoud Essa - Software & Game Developer - GitHub | LinkedIn

📄 License
This project is licensed under the MIT License - see the LICENSE file for details.
