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

                if (board.Gates.Contains(tile))
                {
                    Gizmos.color = Color.darkCyan;
                }
                else if (board.RedGardens.Contains(tile))
                {
                    Gizmos.color = Color.red;

                }
                else if (board.WhiteGardens.Contains(tile))
                {
                    Gizmos.color = Color.white;
                }
                else
                {
                    Gizmos.color = Color.saddleBrown;
                }
                
                Gizmos.DrawWireSphere(pos, 0.25f);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
