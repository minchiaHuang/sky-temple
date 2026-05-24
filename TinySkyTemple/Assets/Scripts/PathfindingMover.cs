using System.Collections.Generic;
using UnityEngine;

// Walks the player smoothly along a waypoint path found via BFS over the
// currently-active edges. Captures world positions at request time, so it
// respects whatever rotation state the level is in when the tap happens.
public class PathfindingMover : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public Waypoint startWaypoint;

    private Waypoint current;
    private readonly Queue<Vector3> pathQueue = new Queue<Vector3>();
    private bool isMoving;
    private Vector3 targetPos;

    void Start()
    {
        current = startWaypoint;
        if (current != null)
            transform.position = current.transform.position;
    }

    void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            transform.position = targetPos;
            if (pathQueue.Count > 0)
                targetPos = pathQueue.Dequeue();
            else
                isMoving = false;
        }
    }

    // Tap a destination waypoint. If reachable on the current graph, walk there.
    public void MoveTo(Waypoint destination)
    {
        if (current == null || destination == null || isMoving) return;

        List<Waypoint> path = FindPath(current, destination);
        if (path == null) return; // unreachable: do nothing

        pathQueue.Clear();
        for (int i = 1; i < path.Count; i++) // index 0 is current position
            pathQueue.Enqueue(path[i].transform.position);

        if (pathQueue.Count > 0)
        {
            targetPos = pathQueue.Dequeue();
            isMoving = true;
            current = destination;
        }
    }

    private List<Waypoint> FindPath(Waypoint from, Waypoint to)
    {
        var queue = new Queue<Waypoint>();
        var cameFrom = new Dictionary<Waypoint, Waypoint>();
        queue.Enqueue(from);
        cameFrom[from] = null;

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (node == to)
                return Reconstruct(cameFrom, to);

            foreach (var next in node.CurrentNeighbors())
            {
                if (!cameFrom.ContainsKey(next))
                {
                    cameFrom[next] = node;
                    queue.Enqueue(next);
                }
            }
        }
        return null;
    }

    private List<Waypoint> Reconstruct(Dictionary<Waypoint, Waypoint> cameFrom, Waypoint to)
    {
        var path = new List<Waypoint>();
        var cur = to;
        while (cur != null)
        {
            path.Add(cur);
            cur = cameFrom[cur];
        }
        path.Reverse();
        return path;
    }
}
