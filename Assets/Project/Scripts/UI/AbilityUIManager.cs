using UnityEngine;

public class AbilityUIManager : MonoBehaviour {
    public static AbilityUIManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Transform _container;
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private AbilityManager _abilityManager;

    private void Awake() {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void RefreshUI() {
        for (int i = _container.childCount - 1; i >= 0; i--) {
            Destroy(_container.GetChild(i).gameObject);
        }

        if (_abilityManager != null) {
            foreach (var ability in _abilityManager.UnlockedAbilities) {
                GameObject slotObj = Instantiate(_slotPrefab, _container);
                AbilitySlotUI slotUI = slotObj.GetComponent<AbilitySlotUI>();
                if (slotUI != null) slotUI.Setup(ability, _abilityManager);
            }
        }
    }
}