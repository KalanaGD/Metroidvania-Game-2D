using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.attachedRigidbody.gameObject.tag == "Player")
        {
            RespawnController.instance.SetSpawn(transform.position);
            Debug.Log("check point reached");
        }
    }
}