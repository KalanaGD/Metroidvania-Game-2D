using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealthManager : MonoBehaviour
{
    public static PlayerHealthManager instance;


    [SerializeField] private int _maxHealth = 3;
    [SerializeField] private int _currenthealth;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
       
    }

    private void Start()
    {
        _currenthealth = _maxHealth;
        UIController.instance.UpdateHealth(_currenthealth,_maxHealth) ;
    }

    public void DamagePlayer(int _damageAmount)
    {
        _currenthealth -= _damageAmount;

        if (_currenthealth <= 0)
        {
            _currenthealth = 0;
            //gameObject.SetActive(false);

            RespawnController.instance.Respawn();

        }

        UIController.instance.UpdateHealth(_currenthealth, _maxHealth);

    }

    public void  FillHealth()
    {
        _currenthealth = _maxHealth;
        UIController.instance.UpdateHealth(_currenthealth, _maxHealth);
    }

    public void HealPlayer(int _healAmount)
    {
        _currenthealth += _healAmount;

        if(_currenthealth > _maxHealth)
        {
            _currenthealth = _maxHealth;
        }

        UIController.instance.UpdateHealth(_currenthealth, _maxHealth);
    }


}
