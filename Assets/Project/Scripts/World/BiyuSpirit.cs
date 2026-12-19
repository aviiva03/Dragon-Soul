using UnityEngine;

// Двигается только модель. Центр диалога и коллайдер остаются на месте.
public class BiyuSpirit : MonoBehaviour {
    private Transform player;
    private Vector3 origin;

    private void Start() {
        origin = transform.localPosition;
        var hero = FindObjectOfType<PlayerController>();
        if (hero) player = hero.transform;
        FacePlayer(1f);
    }

    private void LateUpdate() {
        transform.localPosition = origin + Vector3.up * (.067f * Mathf.Sin(Time.time * 2.25f));
        FacePlayer(1f - Mathf.Exp(-5f * Time.deltaTime));
    }

    private void FacePlayer(float blend) {
        if (!player) return;
        var direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < .04f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), blend);
    }
}
