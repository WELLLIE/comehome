using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public GameObject wallPrefab; // 黑色方块
    public GameObject floorPrefab; // 白色方块
    public int width; // 迷宫宽度
    public int height; // 迷宫高度
    public float spacing; // 方块之间的间隔

    void Start()
    {
        GenerateMaze();
        
    }

    void GenerateMaze()
    {
        int[,] maze = 
        {
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1},
        { 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1},
        { 1, 1, 1, 0, 0, 0, 1, 0, 0, 1, 1},
        { 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1},
        { 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 1},
        { 1, 0, 1, 0, 1, 0, 0, 1, 0, 1, 1},
        { 1, 0, 1, 0, 0, 1, 0, 0, 0, 0, 1},
        { 1, 0, 1, 0, 0, 0, 1, 1, 0, 1, 1},
        { 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1},
        { 1, 0, 1, 0, 1, 1, 0, 1, 1, 0, 1},
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
        };
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject prefab = maze[x, y] == 0 ? floorPrefab : wallPrefab;
                Vector3 position = new Vector3(x * spacing - 2.83f, y * spacing - 1.84f, 0);
                GameObject clone = Instantiate(prefab, position, Quaternion.identity);
                clone.transform.parent = transform;
            }
        }
    }
}
