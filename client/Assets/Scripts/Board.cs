using System;
using System.Collections.Generic;

public class Board
{
    public List<Tile> Tiles { get; } = new();
    public HashSet<Tile> Gates { get; } = new();
    public HashSet<Tile> NeutralGardens { get; } = new();
    public HashSet<Tile> RedGardens { get; } = new();
    public HashSet<Tile> WhiteGardens { get; } = new();

    public Board(int size = 18)
    {
        int radius = size / 2;
        
        for(int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                if (!IsPointOnBoard(x, y, radius))
                {
                    continue;
                }
                
                var tile = new Tile(x, y);
                Tiles.Add(tile);
                
                if (IsGate(x, y, radius))
                {
                    Gates.Add(tile);
                }
                else if (IsRedGarden(tile, radius - 2))
                {
                    RedGardens.Add(tile);
                }
                else if (IsWhiteGarden(tile, radius - 2))
                {
                    WhiteGardens.Add(tile);
                }
                else
                {
                    NeutralGardens.Add(tile);
                }
                
            }
        }
        
    }

    //Depends on board orientation
    private bool IsRedGarden(Tile tile, int edge)
    {
        return PointInTriangle(tile, edge, edge) || PointInTriangle(tile, -edge, -edge);
    }

    private bool IsWhiteGarden(Tile tile, int edge)
    {
        return PointInTriangle(tile, edge, -edge) || PointInTriangle(tile, -edge, edge);
    }
    
    
    
    private int Sign (Tile p1, Tile p2, Tile p3) => (p1.X - p3.X) * (p2.Y - p3.Y) - (p2.X - p3.X) * (p1.Y - p3.Y);
    private bool PointInTriangle (Tile pt, int x, int y)
    {
        int d1, d2, d3;
        var v1 = new Tile(0, 0);
        var v2 = new Tile(0, y);
        var v3 = new Tile(x, 0);
        
        d1 = Sign(pt, v1, v2);
        d2 = Sign(pt, v2, v3);
        d3 = Sign(pt, v3, v1);

        bool has_neg = (d1 < 0) || (d2 < 0) || (d3 < 0);
        bool has_pos = (d1 > 0) || (d2 > 0) || (d3 > 0);

        return !(has_neg && has_pos);
    }
    
    private bool IsGate(int x, int y, int r) => (y == 0 && Math.Abs(x) == (r - 1)) || (x == 0 && Math.Abs(y) == (r - 1));

    private bool IsPointOnBoard(int x, int y, int r) => (x * x) + (y * y) < (r * r);
}

public record struct Tile(int X, int Y);


public class Player
{
    
}