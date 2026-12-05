using UnityEngine;

public class Target : MonoBehaviour
{
 public float health = 50f; // bully health before "soaked" hehe

 public static int soaked = 0; //how many soaked in total

    public void TakeDamage(float amount)
    {
        health -= amount; //remove health when hit
        if (health <= 0f) //if no hhealth left, then destroy the fella! 
        {
            Soaked();
        }
    }

    void Soaked()
    {
        soaked++; //add one to the total score in the top of the scren
        Destroy(gameObject); //destory the fella!
    }

}
