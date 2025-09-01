using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMain : MonoBehaviour
{

    private const float _playerSpeed = 5.0f;
    private const float _hopSpeed = 150.0f;
    private const float _jumpSpeed = 5.0f;
    PlayerInputs playerInput;
    private Rigidbody2D _playerRB;
    private PlayerLimbs _playerLimbs;

    private bool _canJump;

    [SerializeField] private int _numLegs;


    // Start is called before the first frame update
    void Start()
    {
        playerInput = gameObject.GetComponent<PlayerInputs>();
        _playerRB = gameObject.GetComponent<Rigidbody2D>();
        _playerLimbs = GetComponent<PlayerLimbs>();
        _numLegs = 2;
        _canJump = true;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }


    void Move()
    {
        if (_numLegs == 2)
        {
            Walk();
            Jump();
        }
        else if (_numLegs == 1)
        {
            Hop();
        }
    }

    void Walk()
    {

        if (playerInput.WalkKeys() == Directions.Left)
        {
            _playerRB.velocity = Vector2.left * _playerSpeed;
            _canJump = false;
        }
        else if (playerInput.WalkKeys() == Directions.Right)
        {
            _playerRB.velocity = Vector2.right * _playerSpeed;
            _canJump = false;
        }
        else if (playerInput.WalkKeys() == Directions.None)
        {
            _playerRB.velocity = _playerRB.velocity * new Vector2(0.0f, 1.0f);
            _canJump = true;
        }
    }

    void Hop()
    {
        if (playerInput.HopKeys() == Directions.Left)
        {
            _playerRB.AddForce(Vector2.left * _hopSpeed);
            print("Hop left");
        }
        else if (playerInput.HopKeys() == Directions.Right)
        {
            _playerRB.AddForce(Vector2.right * _hopSpeed);
        }
        /* else if (playerInput.HopKeys() == Directions.None)
         {
             _playerRB.velocity = _playerRB.velocity * new Vector2(0.0f, 1.0f);
         }*/
    }

    void Jump()
    {

        if (playerInput.JumpKey() && _canJump)
        {
            _playerRB.AddForce(Vector2.up * _jumpSpeed, ForceMode2D.Impulse);
            _canJump = false;
        }
    }
}
