using UnityEngine;

public class PlayerCameraRotation : MonoBehaviour
{
    private void Update()
    {
        Vector3 viewDir = mPlayer.position - new Vector3(mCameraTransform.position.x, mPlayer.position.y, mCameraTransform.position.z);

        mOrientation.forward = viewDir.normalized;
        mPlayerVisual.forward = mOrientation.forward;
    }

    [SerializeField]
    private Transform mCameraTransform;
    [SerializeField]
    private Transform mOrientation;
    [SerializeField]
    private Transform mPlayer;
    [SerializeField]
    private Transform mPlayerVisual;
}
