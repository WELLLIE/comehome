using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControler : MonoBehaviour
{
    public GameH2A_SO gameData;

    public GameObject lineParent;

    public LineRenderer linePrefab;

    public Ball ballPrefab;

    public Transform[] holderTransforms;

/*   private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }
*/
    private void Start()
    {
        DrawLine();
        CreateBall();
    }
    public void DrawLine()
    {
        foreach(var connection in gameData.connections)
        {
            var line = Instantiate(linePrefab, lineParent.transform);
            line.SetPosition(0, holderTransforms[connection.from].position);
            line.SetPosition(1, holderTransforms[connection.to].position);

        }
    }

    public void CreateBall()
    {
        for(int i = 0; i < gameData.startBallOrder.Count; i++)
        {
            if (gameData.startBallOrder[i] == BallName.None)
            {
                holderTransforms[i].GetComponent<Holder>().isEmpty = true;
                continue;
            }
            Ball ball = Instantiate(ballPrefab, holderTransforms[i]);
            holderTransforms[i].GetComponent<Holder>().isEmpty = false;
            holderTransforms[i].GetComponent<Holder>().currentBall = ball;//
            ball.SetupBall(gameData.GetBallDetails(gameData.startBallOrder[i]));

        }
    }

/*    private void GetEmptyHolder(int index)//
    {
        foreach(var connection in gameData.connections)
        {
            if(connection.from == index)
            {
                var holder = holderTransforms[connection.to].GetComponent<Holder>();
                if(holder.isEmpty == true)
                {
                    break;
                }
            }
        }
    }
*/
}
