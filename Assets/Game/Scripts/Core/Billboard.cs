using UnityEngine;

namespace Game.Core
{
    // A billboard turns a flat sprite towards the camera.
    // Limiting the tilt keeps it readable from above.
    public class Billboard : MonoBehaviour
    {
        [SerializeField, Range(0f, 90f)]
        private float maximumPitch = 15f;

        private Transform mainCameraTransform;

        private void OnEnable()
        {
            var mainCamera = Camera.main;
            mainCameraTransform = mainCamera ? mainCamera.transform : null;
        }

        // Apply the rotation after the objects in the scene have finished their Update
        private void LateUpdate()
        {
            if (!mainCameraTransform)
                return;

            var cameraAngle = mainCameraTransform.eulerAngles;

            var pitch = Mathf.DeltaAngle(0f, cameraAngle.x);
            pitch = Mathf.Clamp(pitch, -maximumPitch, maximumPitch);

            transform.rotation = Quaternion.Euler(pitch, cameraAngle.y, cameraAngle.z);
        }
    }
}
