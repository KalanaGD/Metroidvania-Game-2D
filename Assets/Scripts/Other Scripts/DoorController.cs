using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorController : MonoBehaviour
{
    public float _distanceToOpen;
    private PlayerController _player;
    public string levelToLoad;

    private bool _playerExitting;
    public Transform _exitPoint;
    public float _moveSpeed;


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

        if (_playerExitting)
        {
            _player.transform.position = Vector3.MoveTowards(_player.transform.position, _exitPoint.position, _moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.attachedRigidbody.CompareTag("Player"))
        {

            if (!_playerExitting)
            {

                _player._canMove = false;
                StartCoroutine(UseDoor());

            }
        }
    }

    IEnumerator UseDoor()
    {
        _playerExitting = true;
        _player._anim.enabled = false;
        

        yield return new WaitForSeconds(1.5f);

        RespawnController.instance.SetSpawn(_exitPoint.position);
        _player._canMove = true;
        _player._anim.enabled = true;


        SceneManager.LoadScene(levelToLoad);


    }

}
