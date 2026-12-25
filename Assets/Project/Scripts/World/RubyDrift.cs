using UnityEngine;
public sealed class RubyDrift : MonoBehaviour {
    public float offset;
    Vector3 origin;
    void Awake(){origin=transform.localPosition;}
    void Update(){transform.localPosition=origin+Vector3.up*(.59f*Mathf.Sin(Time.time*.41f+offset));}
}
