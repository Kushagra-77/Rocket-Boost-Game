using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] Vector3 rotate;
    [SerializeField] float speed;


    private void Update()
    {
        transform.Rotate(rotate * speed * Time.deltaTime);
    }
}
