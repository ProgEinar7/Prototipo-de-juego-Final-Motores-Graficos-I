using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Daño de la bala")]
    public int bulletDamage = 20; 

    private void OnCollisionEnter(Collision objectWeHit)
    {
        GameObject hitObject = objectWeHit.gameObject;

        
        if (hitObject.CompareTag("Target") || hitObject.CompareTag("Wall"))
        {
            Debug.Log("Hit " + hitObject.name + "!");

            CreateBulletImpactEffect(objectWeHit);
            
            Destroy(gameObject);
            return; 
        }

       
        if (hitObject.CompareTag("Enemy"))
        {
            Debug.Log("Le pegaste a un ENEMY: " + hitObject.name);

            
            EnemyAI enemy = hitObject.GetComponent<EnemyAI>();

            if (enemy != null)
            {
                enemy.TakeDamage(bulletDamage);
            }
            else
            {
                Debug.LogWarning("El objeto con tag 'Enemy' no tiene EnemyAI.");
            }

            

            Destroy(gameObject);
            return;
        }

      
        Destroy(gameObject);
    }

    void CreateBulletImpactEffect(Collision objectWeHit)
    {
        if (GlobalReferences.Instance == null || GlobalReferences.Instance.CreateBulletImpactEffectPrefab == null)
            return;

        ContactPoint contact = objectWeHit.contacts[0];

        GameObject hole = Instantiate(
            GlobalReferences.Instance.CreateBulletImpactEffectPrefab, 
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );

        hole.transform.SetParent(objectWeHit.gameObject.transform);
    }
}


