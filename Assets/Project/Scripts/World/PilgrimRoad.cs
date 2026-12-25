using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

// Static decoration generated once alongside the mural in JadeSecrets.
public sealed class PilgrimRoad : MonoBehaviour
{
    static readonly int[] CaveStone = { 0x746880, 0x837589, 0x786f79 };
    static readonly int[] TrailStone = { 0xb39c77, 0xc0ad87, 0x938671, 0xada18b };
    Material jade;
    readonly List<Mesh> owned = new List<Mesh>();
    void OnDestroy() { foreach (var mesh in owned) Destroy(mesh); }
    readonly List<Vector3> v = new List<Vector3>();
    readonly List<Color32> c = new List<Color32>();
    readonly List<Vector4> surface = new List<Vector4>();
    static readonly Vector4 StoneSurface = new Vector4(1, 0, 0, 4);
    static readonly HashSet<int> CaveStructureStone = new HashSet<int> {
        0x38364c, 0x423e53, 0x49405b, 0x353144, 0x37324d, 0x615173, 0x57475a
    };
    readonly System.Random rng = new System.Random(812);


    float R(float a, float b) => Lerp(a, b, (float)rng.NextDouble());
    void Tri(Vector3 a, Vector3 b, Vector3 d, int tint, int glow, Vector4 detail)
    {
        v.Add(a); v.Add(b); v.Add(d);
        for (int i = 0; i < 3; i++) {
            c.Add(new Color32((byte)(tint >> 16), (byte)(tint >> 8), (byte)tint, (byte)glow));
            surface.Add(detail);
        }
    }
    void Rock(Vector3 p, float w, float h, float depth, int tint, float taper = .84f, float yaw = 0, int glow = 0, float offset = 0)
    {
        bool stone = glow == 0 && (System.Array.IndexOf(CaveStone, tint) >= 0
            || System.Array.IndexOf(TrailStone, tint) >= 0 || CaveStructureStone.Contains(tint));
        Vector4 detail = stone ? StoneSurface : Vector4.zero;
        var a = new Vector3[8]; var b = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            float t = PI * (i + .5f) * .25f;
            Vector3 d = Quaternion.Euler(0, yaw, 0) * new Vector3(Cos(t) * w * .54f, 0, Sin(t) * depth * .54f) * R(.91f, 1.08f);
            a[i] = p + d; b[i] = p + d * taper + up * h + forward * offset;
        }
        for (int j = 0; j < 8; j++)
        {
            int k = (j + 1) % 8;
            Tri(a[j], b[j], b[k], tint, glow, detail); Tri(a[j], b[k], a[k], tint, glow, detail);
            if (j > 0 && j < 7) { Tri(b[0], b[k], b[j], tint + 0x080705, glow, detail); if (h > 2) Tri(a[0], a[j], a[k], tint, 0, detail); }
        }
    }
    void Flush(string name)
    {
        if (v.Count == 0) return;
        var mesh = new Mesh { name = name };
        if (v.Count > 65534) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v); mesh.SetColors(c); mesh.SetUVs(2, surface);
        var indices = new int[v.Count]; for (int i = 0; i < indices.Length; i++) indices[i] = i;
        mesh.SetTriangles(indices, 0); mesh.RecalculateNormals();
        owned.Add(mesh);
        mesh.UploadMeshData(true);
        var g = new GameObject(name); g.transform.parent = transform;
        g.AddComponent<MeshFilter>().sharedMesh = mesh;
        g.AddComponent<MeshRenderer>().sharedMaterial = jade;
        v.Clear(); c.Clear(); surface.Clear();
    }
    void Lamp(Vector3 p)
    {
        Rock(p, .62f, .26f, .62f, 0x535451); Rock(p + up * .25f, .31f, .78f, .31f, 0x706967);
        Rock(p + up * .96f, .63f, .16f, .63f, 0x493842); Rock(p + up * 1.1f, .42f, .42f, .42f, 0xff9739, 1, 0, 112);
        Rock(p + up * 1.52f, .82f, .29f, .82f, 0x234440, .27f); Rock(p + up * 1.8f, .17f, .17f, .17f, 0xb38747, .4f);
    }
    void Road(List<Vector3> line, int region)
    {
        Vector3 last = line[0]; float walk = 0; float lamp = 5;
        for (int i = 1; i < line.Count - 1; i++)
        {
            var p = (line[i - 1] + line[i] * 2 + line[i + 1]) / 4;
            var dir = (line[i + 1] - line[i - 1]).normalized; var side = Cross(up, dir);
            float angle = Atan2(dir.x, dir.z) * Rad2Deg;
            float len = Distance(last, p);
            if (len < .68f || dir.sqrMagnitude < .1f) continue;
            walk += len; last = p;
            bool cave = p.x < -281 && p.x > -326 && region == 0;
            int[] tones = cave ? CaveStone : TrailStone;
            for (int j = -1; j <= 1; j++)
            {
                if (j != 0 && R(0, 1) < (region == 0 ? .23f : .44f)) continue;
                var at = p + side * (j * .78f + R(-.08f, .08f)) + dir * R(-.13f, .13f);
                if (Physics.CheckSphere(at + up * .58f, .51f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (!Grounded(at)) continue;
                Rock(at - up * (cave ? .017f : .03f), j == 0 ? R(.76f, .99f) : R(.42f, .73f), R(.085f, .106f), R(.63f, .91f), tones[rng.Next(tones.Length)], .92f, angle + R(-14, 14));
            }
            if (walk > lamp)
            {
                var at = p + side * (rng.Next(2) == 0 ? -1.72f : 1.72f);
                if (Grounded(at) && !Physics.CheckSphere(at + up, .85f, ~0, QueryTriggerInteraction.Ignore)) { Lamp(at); lamp = walk + (cave ? 12 : 26); }
            }
            if (v.Count > 34000) Flush("Pilgrim stones");
        }
        Flush("Road " + region);
    }
    bool Grounded(Vector3 p)
    {
        return Physics.Raycast(p + up * .35f, down, .55f, ~0, QueryTriggerInteraction.Ignore);
    }
    void Grotto()
    {
        // A low bed of slate covers the grass under the vault.
        for(int k=0;k<21;k++){
            var mid = new Vector3(-286.5f-k*1.82f,0,135);
            Rock(mid - up*.05f, 3.9f, .091f + .004f*(k%3), 13, k%2==0?0x464456:0x484657,.98f);
            for(int side=-1;side<=1;side+=2)
                for(int j=0;j<6;j++){
                    var t=mid+forward*side*R(2.1f,4.2f)+right*R(-1,1);
                    float size=R(.13f,.64f);
                    Rock(t,size,size*R(.25f,.76f),size*.86f,0x645978,.67f);
                }
        }
        for (int i = 0; i < 10; i++)
        {
            float x = -287 - 4 * i; var center = new Vector3(x, 0, 135);
            bool extra = i >= 6;
            if (extra && i < 8) Rock(center + up * 6, 8.5f, 5, 25, 0x38364c, .77f);
            if (i == 8) Rock(center + up * 6 + forward * 6, 6, 4, 6, 0x38364c, .65f);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                var edge = center + forward * sign * (extra ? 8 : 6.7f);
                if (extra)
                {
                    Rock(edge, 6.6f, 8.5f, 6.2f, 0x423e53, .95f, 0, 0, -sign * 1.1f);
                    var block = new GameObject("Rock face"); block.transform.parent = transform; block.transform.position = edge + up * 3;
                    block.AddComponent<BoxCollider>().size = new Vector3(4, 6, 5.6f);
                }
                if (sign == 1 && Abs(x + 299) < 3) continue;
                if (!extra) Rock(edge + up * 2.5f + forward * sign, 6.7f, 5, 5.3f, 0x423e53, .9f);
                for (int j = 0; j < 3; j++)
                {
                    var basePoint = edge + right * R(-1.6f, 1.6f) - forward * sign * (extra ? 3.5f : 2.4f);
                    Rock(basePoint, 2, R(1, 4), 2, rng.Next(2) == 0 ? 0x49405b : 0x353144, .52f);
                    Rock(basePoint + up * 5.7f, 2.4f, R(1.7f, 3.8f), 3, 0x37324d, .68f);
                    Rock(basePoint + up * 5.85f, .68f, -R(.7f, 2.42f), .69f, 0x615173, .02f);
                    var q = basePoint - forward * sign * 1.12f;
                    Rock(q, .45f, R(.7f, 1.9f), .42f, j == 0 ? 0x6358a6 : 0x7850b3, .02f, 0, 97, -sign * .29f);
                }
            }
        }
        for (int s = -1; s <= 1; s += 2)
        {
            var p = new Vector3(-299 + s * 2.35f, 0, 138.6f);
            Rock(p, 1, 4.4f, 1.3f, 0x57475a);
            Lamp(p + back * .92f);
        }
        Rock(new Vector3(-299, 3.33f, 138.8f), 5.6f, 1.35f, 2, 0x57475a);
        // Light the painting from the passage without casting shadows.
        var lamp = new GameObject("Mural light");
        lamp.transform.parent = transform;
        lamp.transform.position = new Vector3(-299, 2.4f, 136.6f);
        var light = lamp.AddComponent<Light>();
        light.color = new Color(1, .69f, .38f); light.range = 5; light.intensity = 2.2f;
        Flush("Echo cavern");
    }

    public void Build(Material material)
    {
        jade = material;
        var lines = new List<Vector3>[] { new List<Vector3>(), new List<Vector3>(), new List<Vector3>(), new List<Vector3>() };
        foreach (var row in Resources.Load<TextAsset>("JadeTrail").text.Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(row)) continue;
            var a = row.Split(' ');
            lines[int.Parse(a[0])].Add(new Vector3(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3])));
        }
        for (int i = 0; i < lines.Length; i++) Road(lines[i], i);
        Grotto();

        // Leave the temple stairs clear. Mark the approach with paired lanterns.
        foreach (int side in new[] {-1,1})
        {
            Vector3 p = new Vector3(-186.2f + side * 2.85f, 49, 314);
            if (Physics.Raycast(p, down, out var floor, 4.4f, ~0, QueryTriggerInteraction.Ignore)
                && floor.normal.y > .97f && !Physics.CheckSphere(floor.point + up, .8f, ~0, QueryTriggerInteraction.Ignore))
                Lamp(floor.point);
        }
        Flush("Temple lights");
    }
}
