using UnityEngine;
using static UnityEngine.Mathf;

// Local +Z points out of the painted cave.
public sealed class JadeGiantEntrance : MonoBehaviour
{
    public Transform chest, head;
    public Transform[] thighs, calves, arms, forearms;

    public void Pose(float progress)
    {
        float rise = SmoothStep(0,1,InverseLerp(.02f,.36f,progress));
        float walk = Clamp01((progress-.1f)/.9f);
        float phase = walk*6*PI;
        float weight = Clamp01(Min(walk,1-walk)*12);
        float sway = Sin(phase)*weight;
        float lift = Abs(sway);
        transform.localPosition = new Vector3(.16f*sway,.13f*lift,.6f+9*walk);
        chest.localRotation = Quaternion.Euler(25*(1-rise)+3*lift,7*sway,-3*sway);
        head.localRotation = Quaternion.Euler(22*(1-rise)-6*rise,0,0);
        for (int i=0;i<2;i++)
        {
            float stride = (i==0 ? 1:-1)*weight;
            float swing = Cos(phase)*stride;
            float bend = Max(0, -Sin(phase)*stride);
            thighs[i].localRotation = Quaternion.Euler(-21*swing-18*bend,0,0);
            calves[i].localRotation = Quaternion.Euler(34*bend,0,0);
            arms[i].localRotation = Quaternion.Euler(23*swing-15*(1-rise),0,(i==0?-1:1)*(9+5*lift));
            forearms[i].localRotation = Quaternion.Euler(-18-10*lift,0,0);
        }
    }
}
