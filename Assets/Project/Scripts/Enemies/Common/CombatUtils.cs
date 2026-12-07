using UnityEngine;

public static class CombatUtils {
    public static bool IsPlayerInAttackZone(Transform enemyTransform, Transform playerTransform, AttackData data) {
        Vector3 toPlayer = playerTransform.position - enemyTransform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude > data.range) return false;

        if (data.hitAngle >= 360f) return true;

        float angle = Vector3.Angle(enemyTransform.forward, toPlayer);
        return angle <= data.hitAngle * 0.5f;
    }
}