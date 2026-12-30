using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorController : MonoBehaviour
{
    public float _distanceToOpen;
    private PlayerController _player;
    public string levelToLoad;

    void Start()
    {
        _player = PlayerHealthManager.instance.GetComponent<PlayerController>();
        
    }

    void Update()
    {
        if(Vector3.Distance(transform.position , _player.transform.position) < _distanceToOpen)
        {
            Debug.Log("near door");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            StartCoroutine(UseDoor());
        }
    }

    IEnumerator UseDoor()
    {
        yield return new WaitForSeconds(1.5f);

        SceneManager.LoadScene(levelToLoad);
    }

}
