using System.Collections.Generic;
using UnityEngine;

// A walkable node in the level graph.
// Static neighbors are always connected. Dynamic neighbors are toggled at
// runtime by a RotatingSection when it reaches its connected angle.
public class Waypoint : MonoBehaviour
{
    [Tooltip("Always-connected neighbors. Add the other endpoint on BOTH waypoints to keep edges bidirectional.")]
    public List<Waypoint> neighbors = new List<Waypoint>();

    private readonly HashSet<Waypoint> activeDynamic = new HashSet<Waypoint>();

    public void SetDynamicNeighbor(Waypoint other, bool connected)
    {
        if (other == null) return;
        if (connected) activeDynamic.Add(other);
        else activeDynamic.Remove(other);
    }

    public IEnumerable<Waypoint> CurrentNeighbors()
    {
        foreach (var n in neighbors)
            if (n != null) yield return n;
        foreach (var n in activeDynamic)
            if (n != null) yield return n;
    }
}
