using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle : MonoBehaviour
{
    public bool isConnected;

    public int roadNumber;

    public Circle connectedCircle;

    public Circle GetConnectedCircle()
    {
        return connectedCircle;
    }

    public int GetroadNumber()
    {
        return roadNumber;
    }
}
