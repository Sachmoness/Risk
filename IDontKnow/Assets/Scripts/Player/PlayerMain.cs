using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMain : MonoBehaviour
{

    private float _playerSpeed = 5.0f;
    PlayerInputs playerInput;
    private Rigidbody2D _playerRB;
    private PlayerLimbs _playerLimbs;

    private int _numLegs;


    // Start is called before the first frame update
    void Start()
    {
        playerInput = gameObject.GetComponent<PlayerInputs>();
        _playerRB = gameObject.GetComponent<Rigidbody2D>();
        _playerLimbs = GetComponent<PlayerLimbs>();
        _numLegs = 2;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {

        if (playerInput.MovementKeys(_numLegs) == Directions.Left)
        {
            _playerRB.velocity = Vector2.left * _playerSpeed;
        }
        else if (playerInput.MovementKeys(_numLegs) == Directions.Right)
        {
            _playerRB.velocity = Vector2.right * _playerSpeed;
        }
        else if (playerInput.MovementKeys(_numLegs) == Directions.None)
        {
            _playerRB.velocity = _playerRB.velocity * new Vector2(0.0f, 1.0f);
        }
    }
}
