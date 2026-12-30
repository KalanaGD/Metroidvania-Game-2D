using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickups : MonoBehaviour
{
    public GameObject _healthPickUp;

    public int _healthAmount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.attachedRigidbody.gameObject.tag == "Player")
        {
            PlayerHealthManager.instance.HealPlayer(_healthAmount);
            ///health pickup FX
            ///instantiate this when != null
            Destroy(gameObject);
        }
    }
}
