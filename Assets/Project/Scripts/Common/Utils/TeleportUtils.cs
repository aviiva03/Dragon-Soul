using UnityEngine;

public static class TeleportUtils {
    public static void Teleport(Transform target, Vector3 position, Quaternion rotation) {
        if (target == null) return;

        var cc = target.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        target.position = position;
        target.rotation = rotation;

        if (cc != null) cc.enabled = true;
    }
}