using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] Vector3 Movementvector;
    [SerializeField] float speed;
    Vector3 startposition;
    Vector3 endposition;
    float movementfactor;


    private void Start()
    {
        startposition = transform.position;
        endposition = startposition + Movementvector;
    }

    private void Update()
    {
        movementfactor = Mathf.PingPong(Time.time * speed, 1);
        transform.position = Vector3.Lerp(startposition, endposition, movementfactor);
    }
}
