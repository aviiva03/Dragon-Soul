using UnityEngine;

// Коллайдер и поверхность двигаются вместе. Под ногами камень замирает.
public class DriftingRock : MonoBehaviour {
    private Vector3 origin;
    private CharacterController player;
    private Collider surface;
    private void Start() {
        origin = transform.position;
        surface = GetComponent<Collider>();
        var hero = FindObjectOfType<PlayerController>();
        if (hero) player = hero.GetComponent<CharacterController>();
    }

    private void Update() {
        if (player) {
            var bounds = player.bounds;
            bounds.Expand(Vector3.up * (2 * player.skinWidth + 0.2f));
            if (surface.bounds.Intersects(bounds)) return;
        }
        var target = origin + Vector3.up * (0.12f * Mathf.Sin(Time.time * 1.3f));
        transform.position = Vector3.MoveTowards(transform.position, target, 0.18f * Time.deltaTime);
    }
}
