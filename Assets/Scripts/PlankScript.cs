using System;
using UnityEngine;

public class PlankScript : MonoBehaviour
{
    [SerializeField] private ParticleSystem fireParticle;
    [SerializeField] private Light torchLight;

    private bool lit = false;

    void Awake()
    {
        torchLight.enabled = false;
        fireParticle.Stop();
    }

    public bool getLitStatus()
    {
        return lit;
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.name == "TorchDetection")
        {
            TorchScript torchscr = other.gameObject.GetComponentInParent<TorchScript>();
            if (!torchscr.getLitStatus() || lit) return;
            BGMusic.instance.PlaySFX(BGMusic.instance.fire);
            lit = true;
            torchLight.enabled = true;
            fireParticle.Play();
        }
    }

}
