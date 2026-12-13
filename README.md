# MOD-ARD E010 Prototype

**Student ID:** 2500162

**Module:** MOD010308 Augmented Reality Development

**Engine/Version:** Unity 6000.3.17f1

**Programming Language:** C#

**Submission Release:**

**Submission Commit:**

---

This Unity project intends to contain a simple AR game prototype (as well as tutorial practice work). 

The main project files for the prototype submission are contained within [:/Assets/ARD-010]() and count towards LO2.

---

## Augmented Reality Design Considerations (LO2 & LO4)
*Explain the live brief, the strengths and limitations of AR, how your project does and does not address those strengths and limitations, and finally evaluating the suitability for an end-user.*

### The Live Brief
We were given a live brief to model our AR prototype around, and is paraphrased below:

- *It needs to have a wall in the middle. It needs to be an experience where two players have a wall that they can't move across. It is a pass and play experience.*
- *Each player can only see what is on their side of the wall.*
- *A minimum playspace of 3m by 3m, ideally 6m by 6m. (~4.5m^2)*
- *It needs to be friend-focused.*

Ideas were suggested for the types of puzzles we could implement:
- *Forced perspective puzzles*
- *Forced communication puzzles*

Other suggestions included:
- *Clues*
  - *Avoid giving them too many clues and understand they may hesitate to use it.*
- *Time*
  - *Have a rough idea of how long it should take to play.*
  - *Avoid giving the player an explicit countdown.*
- *"Aha!" moments*
- *Puzzles take long because players don't know the answer.*

I interpreted this to essentially be an AR escape room between two players.

### Opportunities with AR
#### Increased Immersion & Engagement
An opportunity with making an AR escape room is increased immersion. By placing the room in physical space with AR, players can move through and around the puzzle as if it were really there in front of them.

##### Placing the Puzzle
- An early iteration of this prototype used a simple raycast by the player to tap on the floor, which would hit a virtual plane, and instantiate the puzzle at the pose (position and rotation) of where the raycast hit.

- However, this did not cater to a good sense of immersion mainly because the player has no idea of what the puzzle is going to look like. 

- ***To resolve this, I implemented a puzzle "ghosting" feature which spawns the puzzle at semi-transparency so the player has an idea of what the puzzle is to better judge where they can place it.***

##### Object Materials
- Another issue with an early iteration was the material used for some of the in-game objects. As this is a prototype, the assets used are made from Unity primitives, and they used basic materials with colour, metallic, and smoothness features.

- While this was enough to convey metallics and glossiness to the player, some objects may have benefitted from more detailed materials. 

- ***So, a wooden texture was applied to a chest object in the game. Future versions of this may employ artist expertise to create objects that blend better aesthetically with the physical environment.***

##### Object Interaction
- A final issue identified here was picking up and dropping objects. An early iteration of this game just had the player tapping on a grabbable object to bind it to the camera, and then a drop button to unbind it to the camera.

- Although functional, it was not clear that you could pick up the objects. 

- ***To fix this, I implemented a feature where an object will highlight if it can be picked up, and swapped out the drop function for a throw function.***
  - *Note: There is an issue with the coffee cup object and key object where is does not highlight. This is due to the scripting requiring the object to have a material, and the coffee cup does not have a material nor a renderer attached to it's parent object. Future iterations will benefit from a dedicated model with a material on the parent object.*

#### Social Potential
Another opportunity with AR, as well as the live brief regardless, is the potential to foster social connections. The game by design is a collaborative pass and play experience that depends on two people working together.

However, I considered whether there could be a competitive element as well.

***So, I implemented an invisible timer that runs in the background while the game is played. When the game is completed, it shows you the time it took to complete it. This could be further developed into a speedrunning-leaderboard system.***

### Challenges with AR
#### Device Limitations
A challenge with AR is how limited the target device is.

##### Designing for Smartphones vs HMDs
- This game was designed and built to run on a mobile phone (Android). Mobile phones have a variety of inputs, but the one people use primarily is arguable the touchscreen as it is the shortest interaction the end-user can fulfill.

- Although it does work, it is far more limited than was an AR HMD (head-mounted display) can do. HMDs have dual motion controllers with buttons and triggers which could be interpreted as hands in the virtual world, while the camera sits on their face. With a mobile phone, however, the camera and hand-interaction share an actual space which can crowd the affordance there.

- ***While there is an opportunity to design the game around what the mobile phone is capable of rather wishing for more functionality, an attempt was made to make interaction relatively seemless by using camera-tapping to send a raycast, highlight an object to indicate tapping it will do a special action (picking up), and having a seperate dedicated "throw" button.***

#### Safety Concerns
Another challenge with AR is ensuring the player does not risk their own safety while playing. They are using their phone while moving in real space, meaning they are at least a little distracted from navigating safely.

##### Backwards Movement Warning
- An early iteration of this game had no consideration for safety.
- ***Now, in the submission version of this game, the game will detect whether the phone is moving backwards and flash a warning on the screen to not walk backwards.***

##### Preview the Puzzle during Placement
- An early iteration of this game gave the player no indication of how big the puzzle was going to be. This was an issue as they player may end up placing the puzzle in a way where part of it goes through a physical wall, and they risk walking into that wall trying to get it.
- ***To fix this, I implemented functionality to check whether the puzzle intersects a tracked plane wall. If it does, that likely means the area they want to play in is not large enough, and the game tells them to find another spot to place their puzzle.***

#### Physical Comfort
Another concern with AR is the physical comfort of the experience. For this game on a mobile phone, the players would be holding up the phone to look around the virtual world. Engaging with the game this way for a longer time risks the player getting fatigued from holding their arms up.

***This game has some puzzle elements nearer to the ground, meaning they will only have to look down for a majority of the game. This keeps them from holding their arms up too high for too long and helps to ensure comfort.***

#### Environmental Dependence
Another challenge with AR is the dependence on the physical environment for tracking. While there are different types of tracking, this game uses camera-based tracking which depends on distinct visual cues from the physical environment to detect different edges and surfaces.

***To ensure the camera-based tracking can work as effectively as possible, the player is adviced during the setting phase where tracking begins to trace the edges of walls and floors for a better tracking outcome. Tracking then continues to improve in the background while they play.***

### User-Centred Design
#### The UI Elements
...

#### The Keypad
...

#### The Perspective Puzzle (Word Code) Clues
...

---

## How the AR Game Works (LO1)
*Explain how the four technologies (planes, tracking, raycasting, and anchors) are utilised, as well as how the puzzle game actually operates.*

### Unity AR SDK Components
| Component | Purpose |
|-|-:|
| [AR Plane Manager (Unity Docs)](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/plane-detection/arplanemanager.html) | "...detects and tracks flat surfaces in the physical environment."|
| [AR Raycast Manager (Unity Docs)](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/raycasts/arraycastmanager.html) | "...performs ray casts in your app." |
| [AR Anchor Manager (Unity Docs)](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/anchors/aranchormanager.html) | "...tracks anchors." |

Unity handles most of the AR technology via its **AR Foundation** which has calls to Google's ARCore for Android devices and Apple#s ARKit for iOS devices. 

Tracking is handled implicitly using input from the device's camera and motion sensors (accelerometer and gyroscope) to match it's real-world position in a virtual simulated environment.

This AR project in Unity has, as all AR projects should, in it's hierarchy:
- **AR Session:** This refers to an instance of AR happening on device and connects to device-specific AR frameworks.
- **XR Origin:** This represents where the physical device is in the virtual world. It parents the main camera as it and the device are typically bound together in the real world.

**XR Origin** as three manager components attached to it:
- **AR Plane Manager:** The plane manager handles the creation of planes, virtual surfaces meant to map with real-world surfaces detected while tracking. In this project, planes are initially used to detect your environment for puzzle placement suitability by checking whether the puzzle will intersect with the walls. This helps to ensure the puzzle will be accessible in the physical world.
- **AR Raycast Manager:** The raycast manager handles the creation of rays from the device and forward until it hits an object. They are used primarily in this project for interacting with objects by tapping on them on the mobile screen.
- **AR Anchor Manager:** The anchor manager is responsible for tracking anchors. It is used to hold the puzzle root in place while you play and tracking improves, rather than placing the puzzle on a plane that may change while tracking improves.

The three managers are mostly called by [XRManager.cs](/Assets/ARD-010/Scripts/XRManager.cs), which handles most of the AR-specific functionality of the game.

### Student-Authored Scripts
#### AR & Game Management

| Script | Purpose |
|-|-:|
| [XRManager.cs]() | |
| [GameManager.cs]() | |
| [PuzzleManager.cs]() | |
| [InventoryManager.cs]() | |
| [ObjectController.cs]() | |

#### Puzzle Specific Components
| Script | Purpose |
|-|-:|
| [ChestController.cs]() | |
| [Codebox.cs]() | |
| [KeyBehaviour.cs]() | |
| [Keypad.cs]() | |
| [KeypadButton.cs]() | | 

---

## Build and Run Instructions

This project is designed for an **Android** build.
1. Open the Unity project.
2. Go to `File > Build Profiles`
3. In the Build Profiles window, select `Android` and switch to that platform.
4. Plug in your Android device you want to build to.
   - You may need to trust the computer on the Android device, enable debugging in developer settings, and set connection mode to file transfer.
5. Once connected, select your device in the `Run Device` menu.
6. Once selected, click `Build and Run` then wait for the game to compile and copy to your connected device.