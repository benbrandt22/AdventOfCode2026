using Core.Shared;
using Core.Shared.Extensions;
using Core.Shared.Modules;
using System.Diagnostics;
using System.Runtime.InteropServices;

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

    public string ExecutePart2(string data)
    {
        var nodes = LoadLightNodes(data);
        var grid = BuildGrid(nodes);
        //WriteLine(grid.Visualize(n => $"[{n.Id,4}]"));

        GridCoordinate GetCoordById(int id) => grid.AllCoordinates().First(c => grid[c].Id == id);

        var cTarget = GetCoordById(2026);
        var c1 = GetCoordById(1);
        var c2 = GetCoordById(2);
        var c3 = GetCoordById(3);

        // Target coordinates (x,y) specified in the problem
        var target1 = new GridCoordinate(47, 30);
        var target2 = new GridCoordinate(29, 59);
        var target3 = new GridCoordinate(56, 35);

        bool[] bools = [false, true];
        foreach (bool swapAxes in bools)
            foreach (bool flipX in bools)
                foreach (bool flipY in bools)
                {
                    // get updated target coordinate
                    var u1 = Orient(c1, swapAxes, flipX, flipY);
                    var u2 = Orient(c2, swapAxes, flipX, flipY);
                    var u3 = Orient(c3, swapAxes, flipX, flipY);

                    // check relative distances between the three oriented checkpoints to see if they match the target
                    bool match2 = (u2.X - u1.X) == target2.X - target1.X && (u2.Y - u1.Y) == target2.Y - target1.Y;
                    bool match3 = (u3.X - u1.X) == target3.X - target1.X && (u3.Y - u1.Y) == target3.Y - target1.Y;

                    if (match2 && match3)
                    {
                        // offset the target coordinate to match the coordinate system of the 3 targets
                        var orientedTarget = Orient(cTarget, swapAxes, flipX, flipY);
                        int finalX = target1.X + (orientedTarget.X - u1.X);
                        int finalY = target1.Y + (orientedTarget.Y - u1.Y);
                        var solution = $"{finalX},{finalY}";

                        WriteLine($"Solution: {solution}");
                        return solution;
                    }
                }

        throw new Exception("No valid transformation found");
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

    private Grid<LightNode> BuildGrid(Dictionary<int, LightNode> graph)
    {
        var sidelength = (int)Math.Sqrt(graph.Count);
        var grid = new Grid<LightNode>(sidelength, sidelength);

        // choose a corner at random and use it and it's neighbors to populate the top-left
        var corner = graph.Values.Where(n => n.IsCorner).First();
        grid[0, 0] = corner;
        grid[1, 0] = corner.Neighbors[0];
        grid[0, 1] = corner.Neighbors[1];

        // populate the top row
        for (int x = 2; x < grid.Width; x++)
        {
            var nodeForCurrentCoord = graph.Values.Single(n =>
                (n.IsEdge || n.IsCorner) // edge or corner
                && n.Neighbors.Any(nbr => nbr.Id == grid[x - 1, 0].Id) // is a neighbor to the previous one
                && n.Id != grid[x - 2, 0].Id); // isn't the node on the other side
            grid[x, 0] = nodeForCurrentCoord;
        }
        // populate the left column
        for (int y = 2; y < grid.Height; y++)
        {
            var nodeForCurrentCoord = graph.Values.Single(n =>
                (n.IsEdge || n.IsCorner) // edge or corner
                && n.Neighbors.Any(nbr => nbr.Id == grid[0, y - 1].Id) // is a neighbor to the previous one
                && n.Id != grid[0, y - 2].Id); // isn't the node on the other side
            grid[0, y] = nodeForCurrentCoord;
        }
        // populate the remaining area
        for (int x = 1; x < grid.Width; x++)
        {
            for (int y = 1; y < grid.Height; y++)
            {
                var nodeAboveNeighbors = grid[x, y - 1].Neighbors.Select(n => n.Id);
                var nodeLeftNeighbors = grid[x - 1, y].Neighbors.Select(n => n.Id);
                var commonNeighborId = nodeAboveNeighbors.Intersect(nodeLeftNeighbors).Where(id => id != grid[x - 1, y - 1].Id).Single();
                grid[x, y] = graph[commonNeighborId];
            }
        }
        return grid;
    }

    private static GridCoordinate Orient(GridCoordinate coord, bool swapAxes, bool flipX, bool flipY)
    {
        var x2 = flipX ? -coord.X : coord.X;
        var y2 = flipY ? -coord.Y : coord.Y;
        return swapAxes ? new(y2, x2) : new(x2, y2);
    }
}