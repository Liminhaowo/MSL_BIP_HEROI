using System.Collections.Generic;
using UnityEngine;

public sealed class SentinelAlertGroup : MonoBehaviour
{
    private readonly List<SentinelAI> members = new List<SentinelAI>();

    public void Register(SentinelAI member)
    {
        if (member != null && !members.Contains(member))
            members.Add(member);
    }

    public void Unregister(SentinelAI member)
    {
        members.Remove(member);
    }

    public void Alert(SentinelAI source, Vector3 lastPosition)
    {
        foreach (SentinelAI member in members)
            if (member != null && member != source && member.isActiveAndEnabled)
                member.ReceiveAlert(lastPosition);
    }
}
