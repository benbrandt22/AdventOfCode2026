using Core.Shared.Modules;
using Core.Shared.Extensions;
using System.Diagnostics;

namespace Core.Day06;

public class ObscuredAirfield : BaseDayModule
{
    public ObscuredAirfield(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 6, "Obscured Airfield");

    private string _sampleData = """
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """;

    [Fact] public void Part1_Sample() => ExecutePart1(_sampleData).ShouldBe(6);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(_sampleData).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var nodes = LoadLightNodes(data);
        // based on the problem description, this is a square. Thus it should have 4 corners and equal side lengths.
        var corners = nodes.Values.Where(n => n.IsCorner).ToList();
        ArgumentOutOfRangeException.ThrowIfNotEqual(corners.Count, 4);
        var sidelength = (int)Math.Sqrt(nodes.Count);
        WriteLine($"Side Length: {sidelength}");
        var centerNodeTargetDistance = (sidelength - 1); // manhattan distance to our center node (based on this being a square grid)

        // center node is equidistant from each corner. Find all nodes at that distance from each corner, and find the one node in common.
        var centerNode = corners
            .Select(corner => FindAllNodesAtDistance(nodes, corner.Id, centerNodeTargetDistance)) // now we have 4 sets of candidates
            .Aggregate((prevList, nextList) => prevList.Intersect(nextList).ToList()) // intersect each list of nodes
            .Single(); // should have just one in common

        var solution = centerNode.Id;
        WriteLine($"Center Node ID: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private Dictionary<int,LightNode> LoadLightNodes(string data)
    {
        var lines = data.ToLines(removeEmptyLines: true);

        var nodes = new Dictionary<int, LightNode>();

        LightNode GetNode(int id)
        {
            if (!nodes.ContainsKey(id)) { nodes.Add(id, new LightNode(id)); }
            return nodes[id];
        }

        void ConnectNodes(int A, int B)
        {
            var nodeA = GetNode(A);
            var nodeB = GetNode(B);
            nodeA.AddNeighbor(nodeB);
            nodeB.AddNeighbor(nodeA);
        }

        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var lightId = int.Parse(parts[0]);
            var connectedLightIds = parts[1].Split(',').Select(int.Parse).ToList();
            foreach (var connectedId in connectedLightIds)
            {
                ConnectNodes(lightId, connectedId);
            }
        }

        WriteLine($"Loaded {nodes.Count} nodes");

        return nodes;
    }

    [DebuggerDisplay("ID {Id}, Degree {Degree}")]
    private record LightNode(int Id)
    {
        public List<LightNode> Neighbors = new();

        private int Degree => Neighbors.Count;
        public bool IsCorner => Degree == 2;
        public bool IsEdge => Degree == 3;
        public bool IsInner => Degree == 4;

        public void AddNeighbor(LightNode node) => Neighbors.Add(node);
    }

    /// <summary>
    /// Finds all nodes at a specified distance from a starting node.
    /// </summary>The graph containing the nodes to search.The identifier of the node from which distances are measured.The distance from the starting node.The nodes whose distance from the starting node equals the target distance.
    private List<LightNode> FindAllNodesAtDistance(Dictionary<int, LightNode> graph, int startingNodeId, int targetDistance)
    {
        var nodesAndDistances = GetNodeDistances(graph, startingNodeId).ToList();

        var nodesAtDistance = nodesAndDistances
            .Where(x => x.Distance == targetDistance)
            .Select(x => x.Node)
            .ToList();
        return nodesAtDistance;
    }

    /// <summary>
    /// Performs a BFS of the graph from the given starting node, and returns distances of every node
    /// </summary>
    private IEnumerable<(LightNode Node, int Distance)> GetNodeDistances(Dictionary<int, LightNode> graph, int startingNodeId)
    {
        var queue = new Queue<(LightNode Node, int Distance)>();
        queue.Enqueue((graph[startingNodeId], 0)); // put starting node into the queue with it's known distance of 0
        var visitedIds = new HashSet<int>([startingNodeId]);

        bool WasVisited(LightNode x) => visitedIds.Contains(x.Id);

        while(queue.Count > 0)
        {
            var currentNodeAndDistance = queue.Dequeue(); // pop off the first node to look at
            yield return currentNodeAndDistance;

            // put neighbors into the queue to process next
            foreach (var neighbor in currentNodeAndDistance.Node.Neighbors)
            {
                if (!WasVisited(neighbor))
                {
                    queue.Enqueue((neighbor, currentNodeAndDistance.Distance + 1));
                    visitedIds.Add(neighbor.Id);
                }
            }
        }
    }
}