using System;
using UnityEngine;

public class PlankScript : MonoBehaviour
{
    [SerializeField] private ParticleSystem fireParticle;
    [SerializeField] private Light torchLight;

    public bool lit = false;

    void Awake()
    {
        torchLight.enabled = false;
        fireParticle.Stop();
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.name == "TorchDetection")
        {
            lit = true;
            torchLight.enabled = true;
            fireParticle.Play();
        }
    }

}
