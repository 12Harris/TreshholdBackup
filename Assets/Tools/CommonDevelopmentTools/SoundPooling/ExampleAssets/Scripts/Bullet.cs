using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.SoundPooling.Examples
{
    public class Bullet : MonoBehaviour
    {
        private Rigidbody rb;

        [SerializeField] private AudioClip bulletHitSound;

        private void Start()
        {
            //Add force to rb
            rb = GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * 100f, ForceMode.Impulse);
        }

        private void OnCollisionEnter(Collision collision)
        {
            //When bullet hit someting play bullet hit sound
            SoundPoolSystem.instance.PlaySound(bulletHitSound, transform.position);

            //Destroy bullet
            Destroy(gameObject);
        }
    }
}