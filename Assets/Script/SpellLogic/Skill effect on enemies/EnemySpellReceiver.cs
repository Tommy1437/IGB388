using UnityEngine;

public class EnemySpellReceiver : MonoBehaviour
{
    public void OnSpellHit(SpellHitData data)
    {
        Debug.Log(
            "Enemy received spell: " +
            data.spellName +
            " | Damage Placeholder: " +
            data.damageAmount
        );

        // DAMAGE TEAMMATE TODO:
        // Add real damage here.
        //
        // Example:
        // enemyHealth.TakeDamage(data.damageAmount);
    }
}