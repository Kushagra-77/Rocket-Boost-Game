using UnityEngine;

public class StopGameMusic : MonoBehaviour
{
    private void Start()
    {
        GameObject music = GameObject.Find("Game Song");

        if (music != null)
        {
            Destroy(music);
        }
    }
}