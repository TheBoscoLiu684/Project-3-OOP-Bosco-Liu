using System.Collections;
using UnityEngine;

public class ShotgunScript : WeaponsScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public LineRenderer[] bulletTrails;


    void Start()
    {
        
    }


    protected override void Fire()
    {
        //Debug.Log("Shotgun fired!");
        //shoots 10 raycasts with 10 line renderers for each raycasts
        for (int i = 0;  i < 10; i++)
        {
            //bullet spread 
            Vector3 spread = new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), 0);
            Vector3 direction = cam.transform.forward + cam.transform.right * spread.x + cam.transform.up * spread.y;
            direction.Normalize();
            if (Physics.Raycast(cam.transform.position, direction, out RaycastHit hit, range))
            {
                float finalDamage = damage;
                CharacterScript character = hit.transform.GetComponentInParent<CharacterScript>();
                bulletTrails[i].enabled = true;
                bulletTrails[i].SetPosition(0, muzzle.position);
                bulletTrails[i].SetPosition(1, hit.point);
                StartCoroutine(HideBulletTrail(bulletTrails[i]));
                muzzleFlash.Play();
                gunSound.PlayOneShot(fireSound);
                if (hit.collider.CompareTag("Head"))
                {
                    finalDamage *= 2;
                    Debug.Log("Headshot");
                }
                //Debug.Log(hit.transform.name);
                if (character != null)
                {
                    character.TakeDamage(finalDamage);
                    Debug.Log("hit for: " + finalDamage);
                }
            }
        }
        
    }

    IEnumerator HideBulletTrail(LineRenderer trail)
    {
        yield return new WaitForSeconds(0.1f);
        trail.enabled = false;
    }
}
