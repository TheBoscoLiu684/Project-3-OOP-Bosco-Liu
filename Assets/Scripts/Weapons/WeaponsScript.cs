using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponsScript : ObjectScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float damage;
    public float fireRate;
    public float fireCD;
    public float range;
    public int magCap;
    public int ammo;
    public int resAmmo;
    public float reloadTime;
    public ParticleSystem muzzleFlash;
    public Transform muzzle;
    public LineRenderer bulletTrail;

    public Camera cam;

    //private InputAction shootInput;
    void Start()
    {
        //shootInput = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        fireCD -= Time.deltaTime;
        if(Mouse.current.leftButton.isPressed && ammo > 0 && fireCD <= 0) //if(shootInput.wasPressedThisFrame())
        {
            //Debug.Log("Weapon Firing");
            Fire();
            ammo--;
            fireCD = 1f / fireRate;
        }
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartCoroutine(Reload());
        }
    }

    protected virtual void Fire()
    {
        //shoots a raycast and line from gun muzzle to target
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, range))
        {
            CharacterScript character = hit.transform.GetComponent<CharacterScript>();
            bulletTrail.enabled = true;
            bulletTrail.SetPosition(0, muzzle.transform.position);
            bulletTrail.SetPosition(1, hit.point);
            StartCoroutine(HideBulletTrail());
            muzzleFlash.Play();
            //Debug.Log(hit.transform.name);
            if(character != null)
            {
                character.TakeDamage(damage);
                Debug.Log("hit for: " + damage);
            }
        }
        
    }

    protected virtual IEnumerator Reload()
    {
        if (ammo >= magCap || resAmmo <= 0)
            yield break;

        Debug.Log("reloading");
        yield return new WaitForSeconds(reloadTime);
        int neededAmmo = magCap - ammo;//calculates how many bullets missing
        int ammoToReload = Mathf.Min(neededAmmo, resAmmo);//ensures that ammo doesn't overflow

        ammo += ammoToReload;//fill mag
        resAmmo -= ammoToReload;//remove from reserves

    }

    protected virtual IEnumerator HideBulletTrail()
    {
        yield return new WaitForSeconds(0.1f);
        bulletTrail.enabled = false;

    } 
}
