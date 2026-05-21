using UnityEngine;

public class SpellHitData
{
    public string spellName;
    public int damageAmount;
    public Vector3 hitPoint;
    public Vector3 hitDirection;
    public GameObject sourceObject;

    public SpellHitData(
        string spellName,
        int damageAmount,
        Vector3 hitPoint,
        Vector3 hitDirection,
        GameObject sourceObject
    )
    {
        this.spellName = spellName;
        this.damageAmount = damageAmount;
        this.hitPoint = hitPoint;
        this.hitDirection = hitDirection;
        this.sourceObject = sourceObject;
    }
}