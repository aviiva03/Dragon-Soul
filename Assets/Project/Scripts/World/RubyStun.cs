using UnityEngine;
using System.Collections;
public sealed class RubyStun : MonoBehaviour {
    EnemyBase enemy;
    bool stopped,canRestore;
    float speed;
    IEnumerator Start(){
        enemy=GetComponent<EnemyBase>();
        if(!enemy){Destroy(this);yield break;}
        enemy.enabled=false;
        if(enemy.Animator){speed=enemy.Animator.speed;enemy.Animator.speed=0;}
        var a=enemy.Agent;
        if(a&&a.isOnNavMesh){stopped=a.isStopped;a.isStopped=true;canRestore=true;}
        yield return new WaitForSeconds(3);
        Destroy(this);
    }
    void OnDestroy(){
        if(!enemy)return;
        if(enemy.Animator)enemy.Animator.speed=speed;
        enemy.enabled=true;
        if(canRestore&&enemy.Agent&&enemy.Agent.isOnNavMesh)enemy.Agent.isStopped=stopped;
    }
}
