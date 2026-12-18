using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Board board = new Board();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void OnDrawGizmos()
    {
        if (board != null)
        {
            foreach (var tile in board.Tiles)
            {
                var pos = new Vector3(tile.X, 0, tile.Y);
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(pos * 3, 1);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
