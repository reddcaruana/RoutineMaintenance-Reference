# Routine Maintenance

A Unity reference project for Game Programming at MCAST. Search the station for the items on your checklist, find the passcode and leave through the north door of the maintenance bay.

**First visit?** Play one round, then follow [what happens when you pick up an item](#follow-one-pickup). You can understand that interaction without reading every manager.

## Run the game

1. Clone the repository. In Unity Hub, open the folder containing `Assets`, `Packages` and `ProjectSettings`.
2. Use **Unity 6.7 LTS (6000.7.0f1)** and let Unity restore the packages listed in [manifest.json](Packages/manifest.json).
3. Open [S_Gameplay.unity](Assets/Game/Scenes/S_Gameplay.unity), press Play and select **Start Game**. This scene contains the menus and all three rooms.

| Input | Action |
| --- | --- |
| WASD or arrow keys | Walk and turn towards an object |
| E | Interact with the nearest usable object in front of you |
| Mouse | Choose a menu option or enter digits on the keypad |
| Escape | Close the current panel, pause during play or resume while paused |

Each new run picks a checklist and a code. If the access card appears on the list, use it at the security switch. If the maintenance computer is broken, find the motherboard and use **Repair**. The exit needs both a correct code and a complete checklist. Cross the doorway to finish.

## Follow one pickup

1. [Player](Assets/Game/Scripts/Characters/Player.cs) receives the Interact action. If controls are disabled, the method returns immediately.
2. [PlayerInteraction](Assets/Game/Scripts/Core/Interaction/PlayerInteraction.cs) checks a capsule-shaped space ahead of the player. It compares distances because the first result may not be the closest.
3. [Item](Assets/Game/Scripts/Items/Item.cs) implements [IInteractable](Assets/Game/Scripts/Core/Interaction/IInteractable.cs). Its `Interact()` method asks the inventory to add an item.
4. [Inventory](Assets/Game/Scripts/Items/Inventory.cs) rejects duplicates. A successful addition raises `Changed` and the pickup hides itself.
5. [InventoryUI](Assets/Game/Scripts/UI/InventoryUI.cs) listens for that event and redraws the checklist. The pickup never needs a reference to the UI.

## Find a technique

Folders under [Scripts](Assets/Game/Scripts) match their C# namespaces. For example, `Flow/States/PauseState.cs` belongs to `Game.Flow.States`. Start with a question and follow one row at a time.

| Question | Where to look | Concept |
| --- | --- | --- |
| Why is diagonal movement no faster? | [PlayerMovement](Assets/Game/Scripts/Characters/PlayerMovement.cs) | Vectors, clamping, frame time |
| Why separate a door from its sensor? | [Door](Assets/Game/Scripts/World/Door.cs) and [DoorTrigger](Assets/Game/Scripts/World/DoorTrigger.cs) | Components, references, trigger callbacks |
| How can the same key open a terminal or activate a switch? | [PanelViewer](Assets/Game/Scripts/World/PanelViewer.cs) and [Switch](Assets/Game/Scripts/World/Switch.cs) | Interfaces and polymorphism |
| Why can each item appear only once? | [ItemType](Assets/Game/Scripts/Items/ItemType.cs) and [Inventory](Assets/Game/Scripts/Items/Inventory.cs) | Enums, lists, encapsulation |
| How does an item get its two icons? | [ItemManager](Assets/Game/Scripts/Items/ItemManager.cs) | Structs, dictionary lookup, `out` |
| Which objects appear this round? | [ObjectiveManager](Assets/Game/Scripts/Objectives/ObjectiveManager.cs) and [ShowIfObjective](Assets/Game/Scripts/Objectives/ShowIfObjective.cs) | Arrays, LINQ, events and conditions |
| How do several screens share setup code? | [BaseUI](Assets/Game/Scripts/Core/BaseUI.cs) and [CloseableUI](Assets/Game/Scripts/UI/CloseableUI.cs) | Abstract classes, inheritance and overrides |
| Why does a code like `0123` keep its zero? | [PasscodeManager](Assets/Game/Scripts/World/PasscodeManager.cs) and [KeypadUI](Assets/Game/Scripts/UI/Terminals/KeypadUI.cs) | Strings, loops, coroutines and callbacks |
| Who decides when controls are available? | [GameManager](Assets/Game/Scripts/Flow/GameManager.cs) and [PlayingState](Assets/Game/Scripts/Flow/States/PlayingState.cs) | Singletons, constructors and state transitions |
| How can a run survive closing the game? | [GameSession](Assets/Game/Scripts/Flow/GameSession.cs) and [SaveSystem](Assets/Game/Scripts/Saving/SaveSystem.cs) | Serialisation, file I/O and validation |

## Reusing the code

The [Core](Assets/Game/Scripts/Core) folder contains scripts that have no dependency on the station, its items or its menus. The other folders show how the game uses them. Copy the relevant folder and its Unity metadata when trying a system in a fresh project.

### 1. Interaction

Copy [Core/Interaction](Assets/Game/Scripts/Core/Interaction). Add `PlayerInteraction` to an actor and call its public `Interact()` method from your input code. This project uses Unity's Input System with **Send Messages**. The detector itself only needs Unity's 3D physics.

To make a new target, save this example as `LightSwitch.cs`, attach it to a GameObject with a collider and assign a light in the Inspector.

```csharp
using Game.Core.Interaction;
using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private Light lamp;

    public void Interact()
    {
        lamp.enabled = !lamp.enabled;
    }
}
```

Include the collider's layer in **Interaction Layers**. Face the switch within **Detection Range** and interact twice. The light should toggle without changing the player script. The cast checks up to eight hits, so a crowded area can leave some targets out.

### 2. State machine

Copy [Core/States](Assets/Game/Scripts/Core/States). Both files are plain C#. Implement `IState` for each behaviour, create a `StateMachine` and call `ChangeState` once to select the initial state. Forward elapsed time from the owner's `Update` method.

```mermaid
classDiagram
    class IState {
        <<interface>>
        +Enter()
        +Update(float deltaTime)
        +Exit()
    }
    class StateMachine {
        +IState CurrentState
        +ChangeState(IState state)
        +Update(float deltaTime)
    }
    GameManager *-- StateMachine
    StateMachine --> IState : current state
    IState <|.. PlayingState
    IState <|.. MenuState
    MenuState <|-- PauseState
```

[GameManager](Assets/Game/Scripts/Flow/GameManager.cs) creates two [MenuState](Assets/Game/Scripts/Flow/States/MenuState.cs) instances for Title and Cleared. They display different panels but share the same behaviour. [PauseState](Assets/Game/Scripts/Flow/States/PauseState.cs) extends that behaviour by changing the time scale.

**Trace Pause.** When the machine changes from Playing to Pause, `PlayingState.Exit()` disables controls. Then `PauseState.Enter()` sets the time scale to zero and shows the menu. Resuming reverses those steps. The machine remembers one current state. The owner chooses where to go next.

### 3. Inventory and saving

For an inventory without a scene, copy [Inventory.cs](Assets/Game/Scripts/Items/Inventory.cs) and [ItemType.cs](Assets/Game/Scripts/Items/ItemType.cs). Try this inside a method with `using Game.Items;` and `using UnityEngine;`.

```csharp
IInventory bag = new Inventory();
bag.Changed += () => Debug.Log("Inventory changed");
bag.TryAdd(ItemType.Key);
bag.TryAdd(ItemType.Key);
```

Expect one message. The private `List<ItemType>` holds unique items. The read-only view lets callers inspect the contents. To support stacks, you would need to track a quantity for each type.

The save format is specific to Routine Maintenance. **Save Progress** writes one readable `save.json` in `Application.persistentDataPath`. **Continue** restores the last manual save. Starting a new game leaves that file alone until you save again.

| Saved values | Why keep them? |
| --- | --- |
| Player position, objective array and inventory | Put the player back in the same place with the same checklist and hide collected pickups |
| Passcode string | Restore the original code, including leading zeroes |
| Security and exit unlocks, motherboard repair | Preserve puzzle progress independently of whether a door is currently open |

**Check your work.** Collect one item, save, then collect another. Return to the title without saving again. Continue should restore only the first pickup. The second should be back in the room.

## Project notes

- **Scene setup.** Keep the `TitleScreen`, `PauseScreen` and `GameClear` children under GameManager. Their scripts look up named controls in the [UI Toolkit layouts](Assets/Game/UIToolkit). Renaming a button also means updating the corresponding query.
- **Configuration.** Set speed on PlayerMovement, checklist size on ObjectiveManager and code length on PasscodeManager. Each item needs a matching enum value, an ItemManager sprite pair and a pickup in the scene. Changing existing enum numbers can invalidate older saves.
- **Scope.** GameSession assumes one security switch, one exit and one repair terminal. A larger level could give each puzzle a stable ID and save a list of completed IDs.
- **Version control.** Commit a Unity asset with its `.meta` file. Keep `Assets`, `Packages` and `ProjectSettings` under version control. Test a fresh clone before sharing it.
- **Builds.** The checked-in build scene list currently points to SampleScene. Select S_Gameplay as the first enabled scene before building.

## Credits

The project uses Kenney's [Space Station Kit](Assets/Kenney/kenney_space-station-kit) and [Generic Items](Assets/Kenney/kenney_generic-items). The terminal font comes from the Unity Version Control package.

