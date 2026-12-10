using System;
using Unity.VisualScripting;
using UnityEngine;

public class ImortalSnail : MonoBehaviour
{
    public Transform player;
    public float speed = 2;

    public GameObject blood;
    public float bloodTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position =
            Vector2.MoveTowards(transform.position, player.position, speed*5 * 0.01f * Time.deltaTime);
        Vector2 diff = player.position - transform.position;
        transform.rotation = Quaternion.AngleAxis((float)Math.Atan2(diff.y, diff.x) * Mathf.Rad2Deg + 90, Vector3.forward);

        bloodTime += Time.deltaTime;
        if (bloodTime >= 3)
        {
            Instantiate(blood, transform.position, transform.rotation);
            bloodTime = 0;
        }
    }

    public void Die()
    {
        Instantiate(blood, transform.position, transform.rotation).transform.localScale = new Vector3(3, 3, 3);
        Destroy(gameObject);
    }
    
}
