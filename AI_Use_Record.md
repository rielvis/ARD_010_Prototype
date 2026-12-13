# AI Use Record (ARD-010)
### *Research & Troubleshooting*
#### Q: How do I set up an AR project in Unity 6?
- *Outlined step-by-step how to create a Unity 6 project, how to install AR packages, how to enable XR plug-in management, configure the scene with an XR origin and AR session object, add AR tracking components, to configure mobilr platform settings, a template object placement script, and setup for testing on a real device.*

#### Q: When I run the project in the Unity Editor, it shows tracked planes in the scene view as above the simulated "physical" environment. Is this something that needs to be fixed, and if so how?
- *Explained possible culprits for the error, but none of the errors were present in my project. I concluded that this was normal behaviour for the editor, as it appeared to be a separate instance of the game objects I had made. I have more to learn about Unity AR.*

#### Q: When I place a cube in a Unity 3D AR project, and using the template virtual environment, the cube is drawn over the virtual environment. Is this normal? The cube appears through walls, furniture, and the floor, but I don't want this to be the case.
- *Explained how this is normal behaviour for the XR simulator, because it is simulating how AR content will always be drawn on top of a camera feed. It offered some suggestions on how to use occlusion techniques in Unity.*

#### Q: Will anything bad happen if I turn off burst compilation in Unity?
- *Explained how nothing bad will happen for smaller projects with Burst compilation turned off. It explained what Burst compilation is and the benefits it provides against standard compilation. I asked this because I was getting Burst compilation errors that made it difficult to work on my project, and turning off Burst compilation resolved that, but I was not certain whether it would lead to substantial issues later.*

#### Q: I have an XR Origin object in an AR project on Unity. In the XR Origin component, it lists the Camera Y Offset as 1.1176. Why is that? Should it be set to that, or can I put it to 0?
- *I was noticing my tracking was raised above the simulated environment in the Editor, and this was confusing and therefore hindering me from progressing. Copilot explained why the offset was there and that for AR projects, it is okay to set it to 0.*

#### Q: I have an AR project in Unity 6. I have a placement script that places a defined object where-ever my ARRaycastManager detects a hit. In the XR simulator, it places that object at the position but the rotation does not change according to the camera rotation. But when I build to device, the rotation changes in line with the camera. I want to specify the rotation according/relative to the camera.
- *"This is a very common AR Foundation issue. On device, your raycast hit pose contains a rotation derived from the detected surface, whereas in the XR Simulator the simulated plane often has a fixed orientation that doesn't behave exactly like a real tracked plane. If you want the placed object's rotation to be determined by the camera rather than the hit pose rotation, don't use hitPose.rotation directly. Instead, calculate a rotation from the AR camera:"*
  ```
  Transform cameraTransform = Camera.main.transform;

  Vector3 forward = cameraTransform.forward;
  forward.y = 0f; // Keep object upright

  Quaternion rotation = Quaternion.LookRotation(forward);

  spawnedObject.transform.SetPositionAndRotation(
      hitPose.position,
      rotation
  );

### *Coding Assistance & VS Code Copilot*
#### Q: I have a GameObject called "Wall" that is a 3D cube. I want to be able to tap on it through the screen and detect it that way.
- *Produced the following code example that I referred to for [ObjectDetector.cs]():*
    ```
    using UnityEngine;

    public class TapDetector : MonoBehaviour
    {
      void Update()
      {
          if (Input.touchCount == 0)
              return;

          Touch touch = Input.GetTouch(0);

          if (touch.phase == TouchPhase.Began)
          {
              Ray ray = Camera.main.ScreenPointToRay(touch.position);

              if (Physics.Raycast(ray, out RaycastHit hit))
              {
                  Debug.Log("Hit: " + hit.collider.gameObject.name);

                  if (hit.collider.gameObject.name == "Wall")
                  {
                      Debug.Log("Wall tapped!");
                  }
              }
          }
      }
    }
    ```

#### Q: I have a 3D object in unity that I want to keep in front of the camera. I also want it to rotate with the camera. How do?
- *Making the key a child of the main camera was suggested as the easiest option.*
- *The following code was produced as another solution with GameObject parenting:*
    ```
    using UnityEngine;

    public class HeldItem : MonoBehaviour
    {
        public Camera cam;
        public Vector3 offset = new Vector3(0.3f, -0.2f, 0.8f);

        void LateUpdate()
        {
            transform.position = cam.transform.TransformPoint(offset);
            transform.rotation = cam.transform.rotation;
        }
    }
    ```
- *Upon asking how to make the held item a child of the camera in code, it suggested the following code:*
    ```
    Camera cam = Camera.main;

    transform.SetParent(cam.transform);
    transform.localPosition = new Vector3(0.3f, -0.2f, 0.8f);
    transform.localRotation = Quaternion.identity;
    ```

#### Q: I have an AR prototype in Unity 6. It has an XR Origin with a plane manager, raycast manager, and anchor manager. In the game, you track the surrounding area and tap to place an object, using a raycast from the camera, to place it on the floor. I am not implementing anchors yet, but I need to. Can you please walk me through implementing that?
- *First, the way anchors work and why we use them was explained.*
- *Second, it essentially compared my assumed set up against a similar implementation (no code, just explainers) but with anchors.*
- *It then explained the purpose of each of the managers.*
- *Finally, it walked through how the placement process would go, step-by-step, when using anchors.*
##### Q: Can you show me how that would look in C# code?
  - *Produced an example script for placing objects using anchors. Not copied, but referenced when implementing anchors.*

#### Q: How do I make AR planes invisible during play?
- *Produced the following code snippet.*
    ```
    using UnityEngine.XR.ARFoundation;

    public class PlaneVisibility : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;

        public void HidePlanes()
        {
            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.GetComponent<MeshRenderer>().enabled = false;
                plane.GetComponent<LineRenderer>().enabled = false;
            }
        }
    }
    ```

#### Q: I want this function (`PuzzlePlacement()` in XRManager) to first instantiate the puzzle root prefab, make it semi-transparent, and have it follow a raycast from the centre of the screen to a tracked floor. Then, I want the player to be able to tap the screen and it adds that puzzle root prefab to an anchor, makes it fully opaque, and it no longer follows the centre-screen raycast. puzzleIsPlaced is set to true once this happens.
- *Updated XRManager.cs: the puzzle prefab now appears as a semi-transparent preview, follows the screen-centre raycast on tracked horizontal-up planes, and is anchored with its original opaque materials when tapped. puzzleIsPlaced is set after the anchor succeeds.*
  - *Validation: dotnet build Assembly-CSharp.csproj --no-restore succeeded with no warnings or errors.*
- *Implemented the changes seen with commit 1bfedf658475c8687dbf53f4d2273a3bc999f88b*.
##### Q: For this function, I also want to prevent placing the puzzle on the anchor if the puzzle intersects with a tracked wall (vertical plane via the plane manager).
- *Added a placement guard in XRManager.cs. On tap, it checks the preview’s renderer bounds against tracked vertical-plane boundaries; if they intersect, it does not create the anchor.*
  - *Validation: dotnet build Assembly-CSharp.csproj --no-restore succeeded with no warnings or errors.*
- *Implemented the changes seen with commit effc1b955c4da517875f306b3842fc2fb2480e34*.

#### Q: In [XRManager.cs](), please create a bool method that checks whether the player moves backwards while facing forwards.
- *Added IsMovingBackwardsWhileFacingForward() to XRManager.cs. It compares horizontal player movement with the player’s forward direction each frame; it returns false when movement is negligible or the player reference is missing.*
  - *Validation: dotnet build Assembly-CSharp.csproj --no-restore succeeded with no warnings or errors.*
- *Implemented the changes seen with commit 3043ba9629c7480625adf08518aba628c5f1d8fa.*
##### Q: The detecting for backwards movement seems very sensitive, where the slightest movement backwards triggers it to be true. How do I make it less sensitive?
- *Explained that the senstivity comes from a condition in UpdatePlayerMovementDirection (`Vector3.Dot(movement, forward) < 0f`), and that it treats any movement in the backwards direction as backward movement, and that it would be better to compare backwards speed against a minimum threshold.*
- *It suggested some code to make the following code to make this work, which I implemented as seen in commit 6041f3ab66f0b83e989f96ab9f820c1b3ebe5ef8.*
    ```
    float backwardSpeed = -Vector3.Dot(movement, forward.normalized) / Time.deltaTime;
    movingBackwardsWhileFacingForward = hasPreviousPlayerPosition
        && movement.sqrMagnitude > 0.0001f
        && forward.sqrMagnitude > 0.0001f
        && backwardSpeed > 0.15f;
    ```

#### Q: #attachment:XRManager.cs I want this method to highlight a game object in front of the camera the closer we are to it using the highlightMaterial, and to change back to its original material when we move away or out of range from it.
- *Updated XRManager.cs to cast from the camera center within an Inspector-adjustable 2 m range. A pickable object is highlighted while targeted; its original materials are restored when the target changes, leaves range, or gameplay ends.*
- *Implemented the changes seen with commit 77ccb155f3c936c877c2734fd1db1bb9c02efa05*.

#### Q: /explain In this project, when an object is the heldItem and we call the DropObject() method, it seems to drop at a very high speed. It also seems to fall through the floor. Why is this and what could I do to fix it?
- *The main issue is that holding an item changes its Transform, but doesn’t change how its Rigidbody behaves. HoldObject() parents the item to the camera and moves it every frame. The key prefab has a non-kinematic Rigidbody with gravity enabled, so physics is still simulating it while it’s being repositioned (Key.prefab). That can leave it with a large velocity when released. DropObject() turns the collider back on and reparents the item, but doesn’t reset its Rigidbody velocity or change its physics state. A fast-moving object using the default Discrete collision detection can tunnel through a thin collider..*
- *It suggested to make the Rigidbody kinematic and to turn off gravity before moving it onto the camera. On drop, detach it from the camera, clear the linear velocity if I don't want to throw, then restore gravity / non-kinematic physics.*
- *I implemented the changes in commit 85cc759588e0bbbbe1bfb8c623be69ee6125b9ad based on this suggestion.*

#### Q: /explain In this project, when I drop an object after DropObject(), the objects transform's are distorted like they bend diagonally. Why is this and how might I fix it?
- *The likely cause is non-uniform scale in the parent hierarchy, not the Rigidbody. In DropObject(), the object is reparented to SideA or SideB. Both side transforms have a non-uniform scale of (4.5, 2, 2.5) in PuzzleRoot.prefab. The held object is also rotated with the camera in HoldObject().*
    - *When a rotated child is under a non-uniformly scaled parent, the combined transform can contain shear—what looks like diagonal bending. Unity’s Transform stores position, rotation, and scale, not shear; preserving the world transform during reparenting can’t always represent that combination cleanly.*
    - *Best fix: Don’t parent dropped objects directly under the scaled side transforms. Make unscaled SideA/SideB drop-holder transforms (scale (1,1,1)) under the puzzle root, and parent objects to those instead. Keep the existing scaled transforms for the side geometry/colliders if needed.*
- *Implemented the changes in commit 3bcb0f097a5d6aa8fee6653bb07356bc1e53cd67 to reparent the Side area objects, so the dropped objects will reparent to a scale (1,1,1) object.*

#### Q: (Pinning XRManager.cs) Refactor this file to be more concise and readable, and maintain all variables and references. Organise the functionality clearly between placing the puzzle, checking wall intersections, and highlighting objects to pick up.
- *Refactored XRManager.cs with clear regions for puzzle placement, wall intersection checks, preview materials, object highlighting and pickup, player movement, preserved existing variables and public interfaces.*
- *Validation: Assembly-CSharp.csproj builds successfully with no warnings or errors.*
- *Implemented the changes of commit c9b78510381183b59476e57198f2c7c5ac3fbd89.*

#### Q: #attachment:XRManager.cs /explain This line of code causes the item to be thrown at a global "world level" forward rather than where the player is facing. How might I make it so it launches in the direction the player is facing?
- *Explained that `Vector3.forward` is always a world-space direction, and suggested to use `playerTransform.forward` instead.*
- *Tested and implemented the change of commit abaef09d9e8d5151c90f00a4553a64c2d8a3f09e.*

#### Q: /explain Generate a short summary of what this script's main purpose is. (ran for each script identified in README.md)
- *The following summaries were generated.*
    - *XRManager.cs coordinates the Unity AR experience. It places the puzzle onto a detected horizontal surface, prevents placement through walls, manages item highlighting/picking/throwing, tracks backward player movement, and switches AR behavior based on the current game state.*
    - *GameManager.cs controls the game’s state, two-player turn flow, timer, puzzle setup, and UI. It transitions between start, placement, pass, playing, and end states while updating screens and switching between the two players’ puzzle sides.*
    - *PuzzleManager.cs initializes and manages the physical puzzle pieces and their hint positions. It keeps clue objects static until gameplay begins and ends the game when the final keypad is unlocked.*
    - *InventoryManager.cs tracks the currently held object and whether the player is holding an item. It sets the held object as a trigger collider while it remains in inventory.*
    - *ObjectController.cs stores whether a game object can be touched or picked up and identifies which puzzle side it is touching. Its `OnTriggerStay()` updates the object’s side as A or B when overlapping the corresponding puzzle area.*
    - *ChestController.cs controls whether the chest is locked or unlocked based on its word keypad. When locked, it disables the lid and key; when unlocked, it enables the lid, reveals the key, and shows a green unlock light.*
    - *Codebox.cs initializes the codebox’s keypad hint as hidden and stores a reference to the inventory manager for later item checks.*
    - *KeyBehaviour.cs detects when the key enters the codebox, reveals the keypad hint, deactivates the key, and throws/drops it through the XR manager.*
    - *Keypad.cs implements keypad interaction and code validation. It generates a random number or word code, collects tapped button characters, updates the input lights, and unlocks the keypad when the entered code matches.*
    