using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameH2A_SO", menuName = "Mini Game Data/GameH2A_SO")]
public class GameH2A_SO : ScriptableObject
{
    public SceneName gameName;

    [Header("与球名字对应的图片")]

    public List<BallDetails> ballDataList;

    [Header("游戏逻辑序号")]

    public List<Connections> connections;


    public List<BallName> startBallOrder;

    public BallDetails GetBallDetails(BallName ballName)
    {
        return ballDataList.Find(b => b.ballName == ballName);
    }

}

[System.Serializable]

public class BallDetails
{
    public BallName ballName;

    public Sprite wrongSprite;

    public Sprite rightSprite;
}

[System.Serializable]
public class Connections
{
    public int from;

    public int to;
}