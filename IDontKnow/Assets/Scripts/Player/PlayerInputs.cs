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

    public Directions MovementKeys(int numLegs)
    {

        if (numLegs == 2)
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
        else if (numLegs == 1)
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
        else
        {
            return Directions.None;
        }

    }
}

