using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLimbs : MonoBehaviour
{

    bool RightArm, LeftArm, RightLeg, LeftLeg;

    public enum Limbs
    {
        Left_Arm,
        Right_Arm,
        Left_Leg,
        Right_Leg
    }

    // Start is called before the first frame update
    void Start()
    {
        RightArm = true;
        LeftArm = true;
        RightLeg = true;
        LeftLeg = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public (bool LArm, bool RArm, bool LLeg, bool RLeg) GetLimbStatus()
    { //return the status of limbs
        return (LeftArm, RightArm, LeftLeg, RightLeg);
    }

    public void RemoveLimb(Limbs limbToRemove)
    {
        if (limbToRemove == Limbs.Left_Arm)
        {
            LeftArm = false;
        }
        else if (limbToRemove == Limbs.Right_Arm)
        {
            RightArm = false;
        }
        else if (limbToRemove == Limbs.Left_Leg)
        {
            LeftLeg = false;
        }
        else if (limbToRemove == Limbs.Right_Leg)
        {
            RightLeg = false;
        }
    }

}
