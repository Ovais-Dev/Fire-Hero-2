using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : MonoBehaviour
{
    [SerializeField] SpriteFadeInOutEffect spriteEffect;

 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().TakeAllDamage();
            spriteEffect.StartFade();
            gameObject.SetActive(false);
        }
    }
}
