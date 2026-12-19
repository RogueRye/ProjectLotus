using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Piece Visuals")]
public class PieceVisual : ScriptableObject
{
    [SerializeField] 
    private Sprite imageA;

    [SerializeField] private Sprite imageB;
    
    
    public Sprite ImageA => imageA;
    public Sprite ImageB => imageB;
}