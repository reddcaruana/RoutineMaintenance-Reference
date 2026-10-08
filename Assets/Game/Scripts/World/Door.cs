using UnityEngine;

namespace Game.World
{
    // The door knows how to open and close. A trigger or a puzzle decides when to ask it to do so.
    public class Door : MonoBehaviour
    {
        // Keep the collider on the model so both are disabled together
        [SerializeField] private GameObject doorModel;

        public void Open() => doorModel.SetActive(false);

        public void Close() => doorModel.SetActive(true);
    }
}
