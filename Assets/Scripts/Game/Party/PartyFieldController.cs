/*
 * 文件名：PartyFieldController.cs
 * 业务说明：控制 PartyFieldController 对应对象的表现和交互流程。
 */

using UnityEngine;

public class PartyFieldController : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Transform followersParent;

    [SerializeField] private GameObject fieldFollowerPrefab;
    [SerializeField] private Transform playerTrans;

    [SerializeField] private float followDistance = 1f;
    [SerializeField] private float followSpeed = 5f;

    [SerializeField] private float zOffset = 0.01f;
    [SerializeField] private float sampleMinDistance = 0.05f; //最小采样值
    private List<Vector3> trail = new();
    private List<FieldFollower> fieldFollowers = new();


    #region 生命周期

    /// <summary>
    /// 在帧末更新对象位置或显示状态。
    /// </summary>
    void LateUpdate()
    {
        UpdateLeaderTrail();
        for (int i = 0; i < fieldFollowers.Count; i++)
        {
            var followers = fieldFollowers[i];
            float targetDistance = followDistance * (i + 1);
            Vector3 targetPos = GetPointAtDistance(targetDistance);
            followers.MoveTo(ApplyFollowerOffset(targetPos, i), followSpeed);
        }
    }

    #endregion


    /// <summary>
    /// 获取队长轨迹上指定距离的位置。
    /// </summary>
    /// <param name="distanceFromLeader">距离队长的距离</param>
    /// <returns>位置或方向数据</returns>
    private Vector3 GetPointAtDistance(float distanceFromLeader)
    {
        if (trail.Count == 0) return playerTrans.position;

        float accumulated = 0f;
        for (int i = 0; i < trail.Count - 1; i++)
        {
            Vector3 a = trail[i];
            Vector3 b = trail[i + 1];

            float dist = Vector3.Distance(a, b);

            if (accumulated + dist >= distanceFromLeader)
            {
                float t = (distanceFromLeader - accumulated) / dist;
                return Vector3.Lerp(a, b, t);
            }

            accumulated += dist;
        }

        return trail[^1];
    }

    /// <summary>
    /// 更新场景跟随者数量和显示。
    /// </summary>
    /// <param name="partyMembers">队伍成员数据</param>
    public void UpdateFollowers(List<CharacterDefinitionSO> partyMembers)
    {
        int followerCount = partyMembers.Count - 1;
        while (fieldFollowers.Count < followerCount)
        {
            int index = fieldFollowers.Count;
            var pos = ApplyFollowerOffset(playerTrans.position, index);
            GameObject followerObj = Instantiate(fieldFollowerPrefab, pos, Quaternion.identity, followersParent);

            fieldFollowers.Add(followerObj.GetComponent<FieldFollower>());
        }

        for (int i = 0; i < followerCount; i++)
        {
            fieldFollowers[i].SetupFollower(partyMembers[i + 1]);
        }

        RebuildTrailAndSnapFollowers();
    }

    /// <summary>
    /// 应用跟随者显示偏移。
    /// </summary>
    /// <param name="position">目标位置</param>
    /// <param name="index">索引</param>
    /// <returns>位置或方向数据</returns>
    private Vector3 ApplyFollowerOffset(Vector3 position, int index)
    {
        position.z += zOffset * (index + 1);
        return position;
    }

    /// <summary>
    /// 更新队长移动轨迹。
    /// </summary>
    private void UpdateLeaderTrail()
    {
        Vector3 leaderPos = playerTrans.position;
        if (trail.Count == 0)
        {
            trail.Add(leaderPos);
            return;
        }

        float dist = Vector3.Distance(leaderPos, trail[0]);
        if (dist > sampleMinDistance)
        {
            trail.Insert(0, leaderPos);
            if (trail.Count > 100)
            {
                trail.RemoveAt(trail.Count - 1);
            }
        }
    }

    /// <summary>
    /// 重建轨迹并立即对齐跟随者。
    /// </summary>
    private void RebuildTrailAndSnapFollowers()
    {
        trail.Clear();
        for (int i = 0; i < fieldFollowers.Count; i++)
            fieldFollowers[i].SnapTo(ApplyFollowerOffset(playerTrans.position, i));

        UpdateLeaderTrail();
    }

    public void SetPlayerActive(bool active)
    {
        playerTrans.gameObject.SetActive(active);
    }

    public void ClearFollowers()
    {
        foreach (var follower in fieldFollowers)
        {
            if (follower != null)
                Destroy(follower.gameObject);
        }

        fieldFollowers.Clear();
        trail.Clear();
    }
}