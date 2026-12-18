using UnityEngine;

[System.Serializable]
public struct MoveSet
{
    public Move[] Moves { get; private set; }
    
    [Tooltip("If the moveset requires the moves to matched exactly." +
             "\n I.E. a Knight in chess must move 2 Horizontal + 1 Vertical or vice versa")]
    public bool Strict { get; private set; }
}

[System.Serializable]
public struct Move
{
    public int Magnitude { get; private set; }
    public Direction Direction { get; private set; }
}

[System.Serializable]
public enum Direction
{
    Horizontal,
    Vertical,
    Diagonal
}