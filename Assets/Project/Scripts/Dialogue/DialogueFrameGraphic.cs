using UnityEngine;
using UnityEngine.UI;

// Shared dialogue art for both Canvas UI and legacy IMGUI conversations.
// Preserve the crystal and corner proportions as the panel becomes wider.
public sealed class DialogueFrameGraphic : MaskableGraphic {
    static Texture2D texture;
    static readonly float[] U = {0f,.10f,.36f,.64f,.90f,1f};
    static readonly float[] V = {0f,.16f,.82f,1f};
    public static Texture2D Art {
        get { if (!texture) texture = Resources.Load<Texture2D>("DialogueSkin/GoldenWhiteCrystal"); return texture; }
    }
    public override Texture mainTexture => Art ? Art : Texture2D.whiteTexture;
    static float[] Columns(float width,float height) {
        float s = Mathf.Min(width / 1774f,height / 887f);
        float edge=1774f*.10f*s, center=1774f*.28f*s*.5f;
        return new[] {0f,edge,width*.5f-center,width*.5f+center,width-edge,width};
    }
    static float[] Rows(float width,float height) {
        float s=Mathf.Min(width/1774f,height/887f);
        return new[] {0f,887f*.16f*s,height-887f*.18f*s,height};
    }
    protected override void OnPopulateMesh(VertexHelper vh) {
        vh.Clear();
        Rect r=GetPixelAdjustedRect();
        var xs=Columns(r.width,r.height); var ys=Rows(r.width,r.height);
        for(int y=0;y<3;y++) for(int x=0;x<5;x++) {
            int i=vh.currentVertCount;
            vh.AddVert(new Vector3(r.xMin+xs[x],r.yMin+ys[y]),color,new Vector2(U[x],V[y]));
            vh.AddVert(new Vector3(r.xMin+xs[x],r.yMin+ys[y+1]),color,new Vector2(U[x],V[y+1]));
            vh.AddVert(new Vector3(r.xMin+xs[x+1],r.yMin+ys[y+1]),color,new Vector2(U[x+1],V[y+1]));
            vh.AddVert(new Vector3(r.xMin+xs[x+1],r.yMin+ys[y]),color,new Vector2(U[x+1],V[y]));
            vh.AddTriangle(i,i+1,i+2); vh.AddTriangle(i,i+2,i+3);
        }
    }
    public static void Draw(Rect r) {
        var old=GUI.color; GUI.color=Color.white;
        if(!Art) { GUI.color=new Color(.20f,.09f,.04f,.96f); GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=old; return; }
        var xs=Columns(r.width,r.height); var ys=Rows(r.width,r.height);
        for(int y=0;y<3;y++) for(int x=0;x<5;x++)
            GUI.DrawTextureWithTexCoords(new Rect(r.x+xs[x],r.yMax-ys[y+1],xs[x+1]-xs[x],ys[y+1]-ys[y]),
                Art,new Rect(U[x],V[y],U[x+1]-U[x],V[y+1]-V[y]),true);
        GUI.color=old;
    }
    public static void Attach(CanvasGroup panel) {
        if(!Art) return;
        var old=panel.GetComponent<Image>();
        if(old) old.enabled=false;
        var go=new GameObject("Golden dialogue frame",typeof(RectTransform),typeof(CanvasRenderer),typeof(DialogueFrameGraphic));
        var rt=(RectTransform)go.transform;
        rt.SetParent(panel.transform,false); rt.SetAsFirstSibling();
        rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        go.GetComponent<DialogueFrameGraphic>().raycastTarget=false;
    }
}
