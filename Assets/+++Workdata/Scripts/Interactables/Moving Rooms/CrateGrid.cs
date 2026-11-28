using System;
using UnityEngine;

public class CrateGrid : MonoBehaviour
{
  //  public static Action<int, int> GetGrid;
    public static Action<int[,]> SetGrid;
    
    public int[,] grid;

    private void Awake()
    {
        grid = new int[3, 3]
        {
            {1, 1, 1},
            {1, 0, 1},
            {1, 1, 1},
        };
    }
    
    public int GetGrid(int x, int y)
    {
        if (x > 2 || x < 0 || y > 2 || y < 0)
        {
            return 100;
        }
        else
        {
            return grid[y, x];
        }
    }

    public void ChangeGrid(int x, int y, int value)
    {
        if (x > 2 || x < 0 || y > 2 || y < 0) return;
        
        grid[y, x] = value;
    }

  /*  public void SetPositionX(int x)
    {
        posX = x;

        if (posX > 2)
        {
            posX = 2;
        }
        
        if (posX < 0)
        {
            posX = 0;
        }
    }
    
    
    
    public void SetPositionY(int y)
    {
        posY = y;
        
        if (posY > 2)
        {
            posY = 2;
        }
        
        if (posY < 0)
        {
            posY = 0;
        }
    }
    
    */
}
