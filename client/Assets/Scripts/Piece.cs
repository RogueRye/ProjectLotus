using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Piece")]
public class Piece : ScriptableObject
{
    [SerializeField]
    private MoveSet[] possibleMoves;
    
    [SerializeField] 
    private string[] tags;
    
    [SerializeField]
    private PowerHandler power;
    
    public MoveSet[] PossibleMoves => possibleMoves;
    public PowerHandler Power => power;
    
    //TODO: make a hashset
    public string[] Tags => tags;
}
