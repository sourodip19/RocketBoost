using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    Rigidbody rb;
    AudioSource audioSource;
    [SerializeField] float thrustStrength = 1000;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] AudioClip mainEngine; 

   private void Start()
   {
    rb = GetComponent<Rigidbody>();
    audioSource = GetComponent<AudioSource>();
   }

   private void OnEnable()
   {
    thrust.Enable();
    rotation.Enable();
   }

   private void FixedUpdate()
    {
        ProcessThrusting();
        ProcessRotation();
    }

    private void ProcessThrusting()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
            audioSource.PlayOneShot(mainEngine);
        }
        else if(!thrust.IsPressed())
        {
            audioSource.Stop();
        }
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if(rotationInput<0)
        {
            ApplyRotationForce(rotationStrength*1);
        }
        else if(rotationInput>0)
        {
            ApplyRotationForce(rotationStrength*(-1));
        }
    }

    private void ApplyRotationForce(float rotationStrength)
    {   
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationStrength * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }
}
