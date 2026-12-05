using UnityEngine;

public class WaterGun : MonoBehaviour
{
    public float waterdmg = 10f; // damage per shot
    public float range = 100f; // how far the water can reach
    public Camera fpsCam; // eventough we also can shoot while we use third person, partcile and raycast will be in the direction of the camera, so we can aim better, reference H1Z1

    public LayerMask hitLayers; // what layers can be hit by the water gun, the game need some boundraies 

    public ParticleSystem[] waterEffect; //just for the nice particle effect #shoutoutbrackeys

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1")) //shoot () is whats important to look at, this is just the input, so we can shoot when we press the left mouse button
        {
            Shoot();
        }
    }

    void Shoot()
    {
        foreach (ParticleSystem particle in waterEffect)
        {
            if(particle.gameObject.activeInHierarchy) // only play the spray effect when shooting in first person
            {
                Debug.Log("Playing particle effect: " + particle.name);
                particle.Play();
            }
        }
         

        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range, hitLayers)) // shoot an invisible line straight forward from the camera
        {
            Debug.Log(hit.transform.name);
            Target target = hit.transform.GetComponent<Target>(); //check if the thing we spray can take damage, if yes TAKEDAMAGE from target.cs
            if (target != null)
            {
                target.TakeDamage(waterdmg);
                Debug.Log("Target hit:" + waterdmg);
            }
        }
    }
}
