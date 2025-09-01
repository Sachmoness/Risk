using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Directions // move into its own file with a namespace
{
    Left,
    Right,
    None
}

public class PlayerInputs : MonoBehaviour
{

    private void Start()
    {

    }

    public Directions WalkKeys()
    {
        if (Input.GetKey(KeyCode.A))
        {
            return Directions.Left;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            return Directions.Right;
        }
        else
        {
            return Directions.None;
        }
    }

    public Directions HopKeys()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            return Directions.Left;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            return Directions.Right;
        }
        else
        {
            return Directions.None;
        }
    }

    public bool JumpKey()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            return true;
        }

        return false;
    }
}

