using UnityEngine;

public abstract class PowerHandler : ScriptableObject
{
    public abstract bool PowerCondition(object context);
    public abstract void ExecutePower(object context);
}


[CreateAssetMenu(menuName = "Scriptable Objects/Power")]
public class SamplePower : PowerHandler
{
    public override bool PowerCondition(object context)
    {
        if (context is bool b)
        {
            return b;
        }
        
        return false;
    }

    public override void ExecutePower(object context)
    {
        Debug.Log("Power executed");
    }
}