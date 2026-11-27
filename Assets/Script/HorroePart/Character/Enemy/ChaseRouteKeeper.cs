using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 追跡中の敵が、新しい経路に乗り換えるかを決める部品
/// 輪になった道では、プレイヤーが少し動くだけで逆回りの方が短くなり、敵が引き返して見える。
/// そのため、引き返す経路には決めた長さ以上の近道がある時だけ乗り換え、足りなければ今の経路を進み続けさせる
///
/// 持つ物：敵のルート（EnemyController と同じ GameObject）。呼ぶ物：EnemyController が目的地を決め直すたび
/// しない事：目的地を決める（IChaseDestinationProvider の仕事）・経路を敵に渡す（EnemyController の仕事）
/// 外すと、敵は毎回一番短い経路に乗り換える
/// </summary>
public class ChaseRouteKeeper : MonoBehaviour
{
    [Tooltip("引き返す経路に乗り換えるのに要る近道の長さ（m）。1 マス 8m の 5 マス分")]
    [SerializeField] private float _turnBackShortcut = 40f;

    [Tooltip("今の進む向きからこの角度（度）より大きく曲がる経路を、引き返しとみなす")]
    [SerializeField] private float _turnBackAngle = 120f;

    /// <summary>
    /// 候補の経路に乗り換えるなら true を返す。引き返さない経路なら必ず乗り換える
    /// </summary>
    public bool ShouldSwitch(NavMeshAgent agent, NavMeshPath candidate)
    {
        if (!agent.hasPath || agent.pathPending) return true;	// 比べる経路が無い

        var current = agent.path.corners;	// [0] は敵の今の位置
        var next    = candidate.corners;
        if (!IsTurnBack(current, next)) return true;

        float keepLength = PathLength(current) + Vector3.Distance(current[^1], next[^1]);	// 今の経路の終わりから新しい目的地までは、まっすぐ行くと見る
        return keepLength - PathLength(next) >= _turnBackShortcut;
    }

    private bool IsTurnBack(Vector3[] current, Vector3[] next)
    {
        if (current.Length < 2 || next.Length < 2) return false;	// どちらかが目的地に着いていて、進む向きが無い
        return Vector3.Angle(current[1] - current[0], next[1] - next[0]) > _turnBackAngle;
    }

    private static float PathLength(Vector3[] corners)
    {
        float length = 0f;
        for (int i = 1; i < corners.Length; i++)
            length += Vector3.Distance(corners[i - 1], corners[i]);
        return length;
    }
}
