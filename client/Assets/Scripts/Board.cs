using System.Collections.Generic;

[System.Serializable]
public class Board
{
    private List<Tile> _tiles = new();
    public List<Tile> Tiles => _tiles;    
    
    private Tile[] _gates = new Tile[4];

    private HashSet<Tile> _neutralGardens;
    private HashSet<Tile> _redGardens;
    private HashSet<Tile> _whiteGardens;

    public Board(int size = 18)
    {
        int radius = size / 2;
        
        for(int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                if (IsPointOnBoard(x, y, radius))
                {
                    _tiles.Add(new Tile(x, y));
                }
            }
        }
        
    }
    
    

    private bool IsPointOnBoard(int x, int y, int r)
    {
        return (x * x) + (y * y) < (r * r);
    }

}

public record struct Tile(int X, int Y);