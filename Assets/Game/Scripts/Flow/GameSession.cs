using System;
using System.Linq;
using Game.Characters;
using Game.Items;
using Game.Objectives;
using Game.Saving;
using Game.UI.Terminals;
using Game.World;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Flow
{
    // This class connects the live room to SaveData.
    // Starting and loading share one way to set up a run.
    public class GameSession
    {
        private readonly Player player;
        private readonly Vector3 spawn;
        private readonly Switch security;
        private readonly Exit exit;
        private readonly RepairUI repair;
        private readonly Door[] doors;

        public GameSession(Player player)
        {
            this.player = player;
            spawn = player.transform.position;
            
            // The objective can hide these objects.
            // We still need them when loading a different run.
            
            security = Object.FindAnyObjectByType<Switch>(FindObjectsInactive.Include);
            exit = Object.FindAnyObjectByType<Exit>();
            repair = Object.FindAnyObjectByType<RepairUI>(FindObjectsInactive.Include);
            doors = Object.FindObjectsByType<Door>(FindObjectsInactive.Include);
        }

        public void NewGame()
        {
            // A new run is a snapshot with an empty inventory and new objectives.
            Restore(new SaveData
            {
                playerPosition = spawn,
                objectives = ObjectiveManager.Instance.ChooseObjectives(),
                inventory = Array.Empty<ItemType>(),
                passcode = PasscodeManager.Instance.Generate()
            });
        }

        public SaveData Capture()
        {
            return new SaveData
            {
                playerPosition = player.transform.position,
                objectives = ObjectiveManager.Instance.Objectives,
                
                // Copy the list into an array so later pickups cannot change this snapshot.
                inventory = GameManager.Instance.Inventory.Items.ToArray(),
                passcode = PasscodeManager.Instance.Value,
                securityDoorUnlocked = security.Unlocked,
                exitDoorUnlocked = exit.Unlocked,
                motherboardRepaired = repair.Repaired
            };
        }

        public void Restore(SaveData data)
        {
            var inventory = GameManager.Instance.Inventory;
            inventory.Clear();
            foreach (var item in data.inventory)
                inventory.TryAdd(item);

            // Objective listeners use the restored inventory to hide collected items.
            PasscodeManager.Instance.SetPasscode(data.passcode);
            ObjectiveManager.Instance.SetObjectives(data.objectives);

            foreach (var door in doors)
                door.Close();

            if (data.securityDoorUnlocked)
                security.Unlock();

            if (data.motherboardRepaired)
                repair.Repair();

            exit.SetUnlocked(data.exitDoorUnlocked);
            player.Teleport(data.playerPosition);
        }
    }
}
