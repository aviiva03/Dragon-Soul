using UnityEngine;

/// <summary>Animates the original six silk bindings of the central Ruby temple cocoon.</summary>
public sealed class RubyMemoryCocoon : MonoBehaviour {
    [SerializeField] private Transform amberCore;
    [SerializeField] private Transform[] silkBands;
    [SerializeField] private Light altarLight;
    [SerializeField] private float duration = 1.65f;

    private Transform remedy;
    private float elapsed;
    public bool IsOpening { get; private set; }
    public bool IsOpen { get; private set; }
    public Vector3 RewardPosition => transform.position;

    public void Prepare(Transform potion) {
        remedy = potion;
        IsOpening = false;
        IsOpen = false;
        elapsed = 0f;
        ApplyOpening(0f);
    }

    public bool BeginOpen() {
        if (IsOpen || IsOpening || !remedy) return false;
        IsOpening = true;
        elapsed = 0f;
        return true;
    }

    private void Update() {
        if (!IsOpening) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(.1f, duration));
        ApplyOpening(t);
        if (t >= 1f) { IsOpening = false; IsOpen = true; }
    }

    // Public to permit editor previews of the motion without triggering gameplay.
    public void ApplyOpening(float progress) {
        float t = Mathf.Clamp01(progress);
        float spin = Mathf.SmoothStep(0f, 690f, t);
        float spread = Mathf.SmoothStep(1f, 2.45f, Mathf.InverseLerp(.08f,.75f,t));
        float vanish = 1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.73f,1f,t));
        if (silkBands != null) for (int i=0;i<silkBands.Length;i++) {
            var band = silkBands[i];
            if (!band) continue;
            float delay=i*.025f;
            float p=Mathf.Clamp01((t-delay)/(1f-delay));
            float lift=Mathf.SmoothStep(0f,1.3f,p);
            band.gameObject.SetActive(t<1f);
            band.localRotation=Quaternion.Euler(0, spin + Mathf.Sin(p*Mathf.PI)*i*7f,0);
            band.localPosition=Vector3.up*lift;
            float thin=Mathf.Lerp(1f,.42f,Mathf.SmoothStep(0f,1f,p));
            band.localScale=new Vector3(spread*vanish,thin*vanish,spread*vanish);
        }
        if (amberCore) {
            float s=1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.18f,.59f,t));
            amberCore.gameObject.SetActive(s>.01f);
            amberCore.localScale=Vector3.one*s;
            amberCore.localRotation=Quaternion.Euler(0,spin*.7f,0);
        }
        if (remedy) {
            float show=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.39f,.88f,t));
            remedy.gameObject.SetActive(show>.01f);
            remedy.localScale=Vector3.one*Mathf.Max(.01f,show);
            remedy.position=RewardPosition;
        }
        if (altarLight) {
            altarLight.intensity=2.2f+1.6f*Mathf.Sin(t*Mathf.PI);
            altarLight.color=Color.Lerp(new Color(1f,.72f,.35f),new Color(.75f,1f,.91f),Mathf.SmoothStep(0f,1f,t));
        }
    }

    public void SetCollected() {
        IsOpening = false; IsOpen=true;
        if (amberCore) amberCore.gameObject.SetActive(false);
        if (silkBands != null) foreach(var band in silkBands) if(band) band.gameObject.SetActive(false);
        if (remedy) remedy.gameObject.SetActive(false);
        if (altarLight) {altarLight.color=new Color(1f,.72f,.35f); altarLight.intensity=1.1f;}
    }
}
