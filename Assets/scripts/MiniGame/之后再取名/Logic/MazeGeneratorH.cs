using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MazeGeneratorH : MonoBehaviour
{
    public GameObject insulationPrefab1; 
    public GameObject insulationPrefab2;
    public GameObject insulationPrefab3;
    public GameObject insulationPrefab4;
    public GameObject insulationPrefab5;
    public GameObject circuitPrefab;
    public int width; // 迷宫宽度
    public int height; // 迷宫高度
    public float spacing; // 方块之间的间隔
    int[,] maze =
       {
        {0,0,0,0,0},
        {0,0,0,0,0},
        {0,0,0,0,0},
        {0,0,0,0,0},
        {0,0,0,0,0},
        };
    public circuitPrefab[,] circuitPrefabs = new circuitPrefab[5,5];//


    void Start()
    {
       
        GenerateMaze();

    }

    public void OnEnable()
    {
        EventHandler.UpdateMaze += OnUpdateMaze; 
    }

    public void OnDisable()
    {
        EventHandler.UpdateMaze -= OnUpdateMaze;
    }

    private void OnUpdateMaze(int i, int j)
    {
        Debug.Log("0");//
        if (circuitPrefabs[i, j].isinstall)
        BrightControler(i, j);
        else
        UnBrightControler(i, j);


    }

    void GenerateMaze()
    {
        

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject prefab = maze[x, y] switch
                {
                     0 => circuitPrefab,
                     1 => insulationPrefab1,
                     2 => insulationPrefab2,
                     3 => insulationPrefab3,
                     4 => insulationPrefab4,
                     5 => insulationPrefab5,
                };
                Vector3 position = new Vector3(x * spacing - 4, y * spacing - 7 / 2, 0);
                GameObject clone = Instantiate(prefab, position, Quaternion.identity);
                var component = clone.GetComponent<circuitPrefab>();
                if (component != null)
                {
                    circuitPrefabs[x, y] = component;
                }
                circuitPrefabs[x,y].i = x;
                circuitPrefabs[x,y].j = y;
                clone.transform.parent = transform;
            }
        }
    }

    private void BrightControler(int i,int j)
    {
            for (int x = i; x < width; x++)
            {
                if (maze[x, j] < 1)
                {
                    maze[x, j]--;
                }
                else
                {
                    break;
                }

                if (maze[x, j] < 0)
                {
                    
                    circuitPrefabs[x, j].bright();
                }
            }
            for (int x = i; x > 0; x--)
            {
                if (maze[x, j] < 1)
                {
                    maze[x, j]--;
                }
                else
                {
                    break;
                }
                if (maze[x, j] < 0)
                {
                    circuitPrefabs[x, j].bright();
                }
            }
            for (int y = j; y < height; y++)
            {
                if (maze[i, y] < 1)
                {
                    maze[i, y]--;
                }
                else
                {
                    break;
                }

                if (maze[i, y] < 0)
                {
                    circuitPrefabs[i, y].bright();
                }
            }

            for (int y = j; y > 0; y--)
            {
                if (maze[i, y] < 1)
                {
                    maze[i, y]--;
                }
                else
                {
                    break;
                }

                if (maze[i, y] < 0)
                {
                    circuitPrefabs[i, y].bright();
                }
            }
    }

    private void UnBrightControler(int i, int j)
    {
        for (int x = i; x < width; x++)
        {
            if (maze[x, j] < 0)
            {
                maze[x, j]++;
            }
            else
            {
                break;
            }

            if (maze[x, j] == 0)
            {
                circuitPrefabs[x, j].Unbright();
            }
        }
        for (int x = i; x > 0; x--)
        {
            if (maze[x, j] < 0)
            {
                maze[x, j]++;
            }
            else
            {
                break;
            }
            if (maze[x, j] == 0)
            {
                circuitPrefabs[x, j].Unbright();
            }
        }
        for (int y = j; y < height; y++)
        {
            if (maze[i, y] < 0)
            {
                maze[i, y]++;
            }
            else
            {
                break;
            }

            if (maze[i, y] == 0)
            {
                circuitPrefabs[i, y].Unbright();
            }
        }

        for (int y = j; y > 0; y--)
        {
            if (maze[i, y] < 0)
            {
                maze[i, y]--;
            }
            else
            {
                break;
            }

            if (maze[i, y] == 0)
            {
                circuitPrefabs[i, y].Unbright();
            }
        }
    }


}
