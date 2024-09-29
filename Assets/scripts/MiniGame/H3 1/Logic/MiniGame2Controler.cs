using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MiniGame2Controler : MonoBehaviour
{
    public int WinIndex;
    public bool isFinal;
    public SceneName gameName;
    public ItemName itemName1;
    public ItemName itemName2;
    public UnityEvent failEvent;
    public UnityEvent SuccessEvent;
    public List<Road> roadList;
    public float possibility;
    public LineRenderer linePrefab;
    public Circle currentCircle;
    public Circle[] ExitCircle;
    public animatorhook[] animatorhooks;

    private bool isGamePlay;
    private bool isWin;

    private void Start()
    {
        isGamePlay = true;
        isWin = false;
        for (int k = 0; k < roadList.Count - 1; k++)
        {
            for (int i = 0; i < 10; i++)
            {
                if(!roadList[k].circleList[i].isConnected)
                TryEstablishConnection(roadList[k].circleList[i], roadList[k + 1].circleList[i]);
            }
        }
    }
    private void OnEnable()
    {
        EventHandler.GameStateChangeEvent += OnGameStateChangeEvent;
    }

    private void OnDisable()
    {
        EventHandler.GameStateChangeEvent -= OnGameStateChangeEvent;
    }

    private void OnGameStateChangeEvent(GameState state)
    {
        isGamePlay = state == GameState.GamePlay;
    }

    public void GameStart(int index)
    {
        if (isGamePlay)
        {
            var startindex = index;
            var circleCount = roadList[0].circleList.Count;
            for (int i = 0; i < circleCount; i++)
            {
                currentCircle = roadList[index].circleList[i];
                //Debug.Log(currentCircle.transform.position);
                EventHandler.Callhookanimator(currentCircle.transform.position);
                if (currentCircle.isConnected)
                {
                    index = currentCircle.connectedCircle.roadNumber;
                    currentCircle = roadList[index].circleList[i];
                    EventHandler.Callhookanimator(currentCircle.transform.position);
                }
            }
            index = currentCircle.roadNumber;
            EventHandler.Callhookanimator(ExitCircle[index].transform.position);
            animatorhooks[startindex].animator(index);
            if(index == WinIndex)
            {
                isWin = true;
            }
            else
            {
                isWin = false;
            }
        }
    }

    private void EstablishConnection(Circle leftcircle,Circle rightcircle)
    {
        leftcircle.isConnected = true;
        rightcircle.isConnected = true;

        leftcircle.connectedCircle = rightcircle;
        rightcircle.connectedCircle = leftcircle;
        DrawConnectionLine(leftcircle,rightcircle);//
    }

    private void DrawConnectionLine(Circle leftcircle, Circle rightcircle)
    {
        var line = Instantiate(linePrefab);
        line.SetPosition(0, leftcircle.transform.position);
        line.SetPosition(1, rightcircle.transform.position);

    }

    private void TryEstablishConnection(Circle leftcircle, Circle rightcircle)
    {
        float randvalue = Random.value;

        if(randvalue < possibility)
        {
            EstablishConnection(leftcircle, rightcircle);
        }
    }

    public void checkTheResult()
    {
        if (isWin)
        {
            if(isFinal)
            {
                Finish();
            }
            SuccessEvent?.Invoke();
        }
        else
            failEvent?.Invoke();
    }
    public void Finish()
    {
        InventoryManager.Instance.AddItemName(itemName1);
        InventoryManager.Instance.AddItemName(itemName2);
        //string gamename = gameName.ToString();
        EventHandler.CallGamePassEvent(gameName);
    }
}
