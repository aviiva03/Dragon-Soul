using UnityEngine;
using System.Collections;

// The entrance and combat use the same animated FBX and the same health pool.
public sealed class JadeGiantEntrance : MonoBehaviour
{
    public const string Id = "JadeGiant";
    const string Walk = "Locomotion_Walk_Patrol";
    Animator rig;
    Health hp, target;
    CapsuleCollider body;
    bool fighting, attacking, slam;
    Vector3 home;
    public static bool Defeated => PlayerProgress.Instance && PlayerProgress.Instance.IsBossDefeated(Id);

    void Build()
    {
        if (rig) return;
        // Keep the old scene references intact for existing copies of the island.
        foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled=false;
        var model=Instantiate(Resources.Load<GameObject>("Mossbound"),transform,false);
        model.transform.localScale=Vector3.one*7.7f;
        model.transform.localPosition=Vector3.zero;
        rig=model.GetComponent<Animator>();
        rig.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        gameObject.layer=LayerMask.NameToLayer("Enemy");
        gameObject.tag="Enemy";
        body=gameObject.AddComponent<CapsuleCollider>();
        body.center=Vector3.up*3.25f;
        body.height=6.5f;
        body.radius=1.6f;
        body.enabled=false;
        hp=gameObject.AddComponent<Health>();
        hp.OnDied+=Fall;
    }

    public void Pose(float progress)
    {
        if (!gameObject.activeSelf) return;
        Build();
        float t=Mathf.Clamp01((progress-.08f)/.92f);
        transform.localPosition=Vector3.forward*(.6f+9*t);
        rig.speed=0;
        rig.Play(Walk,0,t*2);
        rig.Update(0);
    }

    public void Engage()
    {
        if (Defeated || fighting) return;
        Build();
        home=transform.position;
        body.enabled=true;
        rig.speed=1;
        fighting=true;
        target=FindObjectOfType<PlayerController>().GetComponent<Health>();
        if (BossHealthBarManager.Instance) BossHealthBarManager.Instance.RegisterBoss(hp,"Спящий великан");
    }

    void Update()
    {
        if (!fighting || attacking || !target || !target.IsAlive || !target.GetComponent<PlayerController>().enabled) return;
        Vector3 delta=target.transform.position-transform.position;
        delta.y=0;
        if (delta.sqrMagnitude<.01f) return;
        transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),95*Time.deltaTime);
        if (delta.magnitude<4.2f && Vector3.Angle(transform.forward,delta)<30)
        {
            StartCoroutine(Strike());
            return;
        }
        var goal=home+Vector3.ClampMagnitude(target.transform.position-home,22);
        goal.y=home.y;
        bool moving=delta.magnitude>3 && (goal-transform.position).sqrMagnitude>.1f;
        rig.speed=moving ? .9f : 0;
        if (moving) transform.position=Vector3.MoveTowards(transform.position,goal,2.4f*Time.deltaTime);
    }

    IEnumerator Strike()
    {
        attacking=true;
        slam=!slam;
        rig.speed=1;
        rig.CrossFadeInFixedTime(slam?"Attack_Ground_Slam":"Attack_Right_Sweep",.1f,0,0);
        float contact=slam?1.21f:.79f;
        yield return new WaitForSeconds(contact);
        if (target && target.IsAlive)
        {
            Vector3 delta=target.transform.position-transform.position;
            if (delta.magnitude<(slam?5:4.7f) && (slam || Vector3.Dot(delta.normalized,transform.forward)>0))
                target.TakeDamage(slam?24:16,target.transform.position);
        }
        yield return new WaitForSeconds((slam?2.8f:2.4f)-contact);
        rig.CrossFadeInFixedTime(Walk,.18f,0,0);
        attacking=false;
    }

    void Fall()
    {
        StopAllCoroutines();
        fighting=false;
        body.enabled=false;
        rig.speed=1;
        rig.CrossFadeInFixedTime("Death_Heavy_Collapse",.08f,0,0);
        if (PlayerProgress.Instance) PlayerProgress.Instance.RegisterBossDefeated(Id);
        StartCoroutine(AfterFall());
    }

    IEnumerator AfterFall()
    {
        yield return new WaitForSeconds(3.1f);
        var routes=FindObjectOfType<CloudRoutes>();
        if (routes) routes.OpenJadeBridge();
        gameObject.SetActive(false);
    }
}
