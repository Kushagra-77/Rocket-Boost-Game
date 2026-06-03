using UnityEngine;
using UnityEngine.InputSystem;
public class Movement : MonoBehaviour
{
    [Header("Input Action")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;
    
    private Rigidbody rb;
    private AudioSource audiosource;
    [SerializeField ]private AudioClip sfxThrust;

    [Header("Particle System")]
    [SerializeField] private ParticleSystem vfxMain;
    [SerializeField] private ParticleSystem vfxLeft;
    [SerializeField] private ParticleSystem vfxRight;

    [Header("Power Values")]
    [SerializeField] private float thrustpower;
    [SerializeField] private float rotationpower;

    private void OnEnable()
    {
        thrust.Enable(); // Object Active → Script running → But Input not listening so we write .Enable(),  Activates the input button
        rotation.Enable();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audiosource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        float rotationvalue = rotation.ReadValue<float>();
        if (rotationvalue != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(rotationvalue * Vector3.forward * rotationpower * Time.deltaTime);
            rb.freezeRotation = false;
        }
        else
        {
            vfxRight.Stop();
            vfxLeft.Stop();
        }

       if(rotationvalue > 0)
        {
            if (!vfxRight.isPlaying)
            {
                vfxRight.Play();
            }

            vfxLeft.Stop();
        }

        if (rotationvalue < 0)
        {
            if (!vfxLeft.isPlaying)
            {
                vfxLeft.Play();
            }

            vfxRight.Stop();
        }


    }

    private void FixedUpdate()
    {
        ProcessThrust();
    }

    private void ProcessThrust()            
    {
        if (thrust.IsPressed())
        {
            if (!audiosource.isPlaying)
            {
                audiosource.PlayOneShot(sfxThrust);
            }
            if (!vfxMain.isPlaying)
            {
                vfxMain.Play();
            }

                Debug.Log("Space is Pressed");
                rb.AddRelativeForce(Vector3.up * thrustpower * Time.deltaTime);
               

        }
        else
        {
            audiosource.Stop();
            vfxMain.Stop();
        }
    }
}
 