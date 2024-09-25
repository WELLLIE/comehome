using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Holder : interactive
{
    public bool isEmpty;

    public int index;

    public Ball currentBall;//

    public BallName rightBallName;


    public void CheckBallName(Ball ball)//
    {
        if (ball.ballDetails.ballName == rightBallName)
            ball.isMatch = true;       
        else       
            ball.isMatch = false;       
    }

    public override void EmptyClicked()//
    {
        
    }
}
