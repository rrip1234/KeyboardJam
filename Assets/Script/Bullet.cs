using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float mySpeed;

    void Start()
    {
        StartCoroutine(Go());
    }

    IEnumerator Go()
    {
        while(true)
        {
            transform.localPosition += transform.rotation * Vector2.right * mySpeed * 0.02f;
            yield return new WaitForSeconds(0.02f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int layer = 1 << other.gameObject.layer;
        
        if((layer & LayerMask.GetMask("Ground", "Player")) > 0)
            Destroy(gameObject);
    }
}
