using UnityEngine;
using System.Collections;

public class BathJumpScare : MonoBehaviour
{
    [SerializeField]  GameObject theFrame;
    [SerializeField]  AudioSource pinaoScare;

    void OnTriggerEnter(Collider other)
    {
        theFrame.GetComponent<Animator>().Play("BathJumpScare");
        pinaoScare.Play();
        this.GetComponent<BoxCollider>().enabled = false;
    }
}
