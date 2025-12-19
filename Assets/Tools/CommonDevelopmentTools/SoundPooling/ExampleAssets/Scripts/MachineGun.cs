using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.SoundPooling.Examples
{
    public class MachineGun : MonoBehaviour
    {
        [Header("Gun settings")]
        [SerializeField] private KeyCode shootingInput = KeyCode.Mouse0;
        [SerializeField] private Transform barrel;
        [SerializeField] private GameObject bulletPrefab;

        [Range(0.05f, 0.15f)]
        [SerializeField] private float fireRate = 0.1f;

        private float fireRateTimer = 0f;

        [Header("Sounds")]
        public AudioClip[] bulletSounds;

        private void Update()
        {
            //Shoot input
            if (Input.GetKey(shootingInput))
            {
                Shoot();
            }

            //Fire rate timer
            if (fireRateTimer > 0f)
            {
                fireRateTimer -= Time.deltaTime;
            }
        }

        public void Shoot()
        {
            if (fireRateTimer <= 0f)
            {
                //Set barrel random local rotation, in order to obtain variation in the trajectory of the bullet
                float _randomRot = Random.Range(-1f, 1f);
                barrel.transform.localRotation = Quaternion.Euler(_randomRot, _randomRot, _randomRot);

                //Create bullet in the barrel position
                Instantiate(bulletPrefab, barrel.transform.position, barrel.transform.rotation);

                //Set fire rate timer
                fireRateTimer = fireRate;

                //Play random sound from the bullet sounds array
                SoundPoolSystem.instance.PlayRandomSoundFromArray(bulletSounds, barrel.position);
            }
        }
    }
}