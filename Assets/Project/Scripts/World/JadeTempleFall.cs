using System.Collections;
using Cinemachine;
using TMPro;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public sealed class JadeTempleFall : MonoBehaviour
{
    public Transform[] fallingParts;
    public Transform landing;
    public Transform cave;
    public JadeGiantEntrance giant;
    public ParticleSystem dust;
    public GameObject shards;

    const float Launch = 5.2f, Touchdown = 6.55f, Reveal = 7.65f, End = 13.8f;
    static readonly Vector3 Edge = new Vector3(-185, 15, 283);
    Vector3[] origins;
    Quaternion[] rotations;
    bool running;

    IEnumerator Start()
    {
        yield return null; // let SaveLoader and the island spawn finish
        var progress = PlayerProgress.Instance;
        if (!progress || !progress.HasSword || running) yield break;
        HideTemple();
        if (shards) shards.SetActive(false);
        giant.gameObject.SetActive(!JadeGiantEntrance.Defeated);
        giant.Pose(1);
        if (giant.gameObject.activeSelf) giant.Engage();
        var gm = GameManager.Instance;
        if (!gm) yield break;
        gm.SetRespawnPoint(landing);
        // Old saves may still point to the altar above the fallen island.
        if (gm.Player && gm.Player.position.y > 10 && gm.Player.position.z > 282
            && Abs(gm.Player.position.x + 185) < 32)
            TeleportUtils.Teleport(gm.Player, landing.position, landing.rotation);
    }

    public void PrepareLandingSave()
    {
        // GiveSword saves immediately. Never serialize a location on the falling platform.
        if (PlayerProgress.Instance)
            PlayerProgress.Instance.SetPlayerPosition(landing.position, landing.rotation);
    }

    void HideTemple()
    {
        foreach (var part in fallingParts) if (part) part.gameObject.SetActive(false);
    }

    void Prepare()
    {
        origins = new Vector3[fallingParts.Length];
        rotations = new Quaternion[origins.Length];
        for (int i = 0; i < origins.Length; i++)
        {
            var part = fallingParts[i];
            origins[i] = part.position;
            rotations[i] = part.rotation;
            foreach (var col in part.GetComponentsInChildren<Collider>()) col.enabled = false;
            foreach (var drift in part.GetComponentsInChildren<DriftingRock>()) drift.enabled = false;
        }
    }

    static Vector3 Shake(float t) =>
        new Vector3(Sin(41*t), Cos(53*t), Sin(37*t)) * .055f;

    void Sample(float t, PlayerController hero, Camera cam)
    {
        float run = InverseLerp(1.3f, Launch, t);
        float fall = Max(0, (t-2.6f)/(Launch-2.6f));
        float drop = 11.6f*fall*fall;
        var tilt = Quaternion.Euler(-2*fall*fall,0,4*fall*fall);
        var shift = down*drop + Shake(t)*Min(t,1);
        if (drop < 60)
        {
            for (int i = 0; i < origins.Length; i++)
                fallingParts[i].SetPositionAndRotation(Edge + shift + tilt*(origins[i]-Edge), tilt*rotations[i]);
        }
        else if (fallingParts[0].gameObject.activeSelf) HideTemple();

        var actor = hero.transform;
        var target = landing.position;
        var start = Edge + down*11.6f;
        float jump = InverseLerp(Launch,Touchdown,t);
        float z = Lerp(312,Edge.z,run);
        var feet = new Vector3(-185,15 + 1.94f*InverseLerp(294,298,z) + .2f*InverseLerp(301,303,z),z);
        actor.position = t < Launch ? Edge+shift+tilt*(feet-Edge)
            : Vector3.Lerp(start,target,jump) + up*(12*jump*(1-jump));
        actor.rotation = Quaternion.Slerp(Quaternion.LookRotation(back),landing.rotation,InverseLerp(Touchdown,Reveal,t));
        if (hero.Animator)
        {
            hero.Animator.SetSpeed(t>1.3f && t<Launch ? 1:0);
            hero.Animator.SetGrounded(t<Launch || t>=Touchdown);
            hero.Animator.SetVerticalVelocity(jump>0 && jump<1 ? (target.y-start.y+12-24*jump)/(Touchdown-Launch):0);
        }

        float entry = InverseLerp(Reveal,End-1,t);
        giant.gameObject.SetActive(t>=Reveal);
        if (t>=Reveal) giant.Pose(entry);
        Vector3 eye, focus = actor.position + up;
        if (t<3.35f)
        {
            eye = focus + new Vector3(.65f, .38f, -3.8f) + Shake(t);
            cam.fieldOfView = 54;
        }
        else if (t<4.75f)
        {
            eye = new Vector3(-188,18,275);
            focus += up*3;
            cam.fieldOfView = 63;
        }
        else if (t<Reveal)
        {
            eye = new Vector3(-195+3*jump,5-3*jump,275-3*jump);
            focus += up*(1-jump);
            cam.fieldOfView = 53;
            eye += Shake(t)*Max(0,1-Abs(t-6.95f)*3)*2;
        }
        else
        {
            var body = giant.transform;
            var pulse = Pow(Max(0,Cos(entry*PI*6)),10);
            eye = body.position + cave.forward*Lerp(13,10,entry) + cave.right*Lerp(-2,1,entry)
                + up*1.35f + Shake(t)*pulse;
            focus = body.position + up*Lerp(3.2f,3.8f,entry);
            cam.fieldOfView = 49;
        }
        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focus-eye));
    }

    public IEnumerator Play(PlayerController hero, TMP_Text title)
    {
        if (running) yield break;
        running = true;
        var cam = Camera.main ?? FindObjectOfType<CinemachineBrain>()?.GetComponent<Camera>();
        var brain = cam ? cam.GetComponent<CinemachineBrain>() : null;
        bool resume = brain && brain.enabled;
        float fov = cam ? cam.fieldOfView : 60;
        var cc = hero.GetComponent<CharacterController>();
        hero.ForceStopForCinematic();
        hero.enabled = false;
        if (cc) cc.enabled = false;
        if (brain) brain.enabled = false;
        var fill = cam ? new GameObject("Temple fill").AddComponent<Light>() : null;
        if (fill)
        {
            fill.transform.SetParent(cam.transform,false);
            fill.type=LightType.Point;
            fill.range=10;
            fill.color=new Color(1,.82f,.62f);
        }
        try
        {
            Prepare();
            title.text = "Бию  ·  Дэшэн, беги! Храм рушится!";
            title.gameObject.SetActive(true);
            float last = -1;
            for (float t=0; cam && t<End; t+=Time.deltaTime)
            {
                if (last<2 && t>=2) title.gameObject.SetActive(false);
                if (last<Launch && t>=Launch && hero.Animator) hero.Animator.PlayJump();
                if (last<6.45f && t>=6.45f) dust.Play();
                fill.intensity = 7*(1-InverseLerp(2.9f,3.35f,t));
                Sample(t,hero,cam);
                last=t;
                yield return null;
            }
        }
        finally
        {
            if (fill) Destroy(fill.gameObject);
            running=false;
            if (title) title.gameObject.SetActive(false);
            if (hero && landing)
            {
                HideTemple();
                giant.gameObject.SetActive(true);
                giant.Pose(1);
                giant.Engage();
                hero.transform.SetPositionAndRotation(landing.position,landing.rotation);
                hero.ForceStopForCinematic();
                if (cc) cc.enabled=true;
                if (GameManager.Instance) GameManager.Instance.SetRespawnPoint(landing);
                var orbit=FindObjectOfType<CinemachineFreeLook>();
                if (orbit)
                {
                    orbit.m_XAxis.Value=Vector3.SignedAngle(forward,landing.forward,up);
                    orbit.m_YAxis.Value=.5f;
                    orbit.PreviousStateIsValid=false;
                }
                PrepareLandingSave();
            }
            if (cam) cam.fieldOfView=fov;
            if (brain) brain.enabled=resume;
        }
    }
}
