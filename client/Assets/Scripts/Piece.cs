using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Scriptable Objects/Piece")]
public class Piece : ScriptableObject
{
    [SerializeField]
    private PieceType pieceType;

    [SerializeField] 
    private int movement;

    [SerializeField] 
    private Piece[] harmonies = new Piece[2];

    [SerializeField] 
    private Piece clash;
    
    [SerializeField] 
    private string[] tags;
    
    [SerializeField]
    private PowerHandler power;
    
}


public enum PieceType
{
    White,
    Red,
    Accent,
    Special
}


