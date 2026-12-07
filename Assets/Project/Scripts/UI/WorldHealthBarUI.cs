using UnityEngine;

public class WorldHealthBarUI : HealthBarBase {

    private void LateUpdate() {
        if (Camera.main != null)
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
    }

    protected override void HandleDeath() {
        gameObject.SetActive(false);
    }
}