using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Pathfinding : MonoBehaviour
{
	public Transform seeker, target; // references to the seeker and target GameObjects
	Grid grid; // reference to the grid

	void Awake()
	{
		grid = GetComponent<Grid>();
	}

	void Update()
	{
		FindPath(seeker.position, target.position);
	}

	void FindPath(Vector3 startPos, Vector3 targetPos)
	{
		var timer = System.Diagnostics.Stopwatch.StartNew(); // start a new stopwatch timer (this is just for diagnostics and nothing to do with the A* algorithm)

		Node startNode = grid.NodeFromWorldPoint(startPos); // starting point
		Node targetNode = grid.NodeFromWorldPoint(targetPos); // destination

		// Your code below.
		////////////////////////////////////////





		////////////////////////////////////////
		// Your code above.

		timer.Stop();
		long nanosecondsPerTick = (1000L * 1000L * 1000L) / System.Diagnostics.Stopwatch.Frequency;
		long numberOfTicks = timer.ElapsedTicks;
		long nanoseconds = numberOfTicks * nanosecondsPerTick;
		Debug.Log(string.Format("The A* Search from {0} to {1} took {2} nanoseconds to complete.", startPos.ToString(), targetPos.ToString(), nanoseconds.ToString()));
	}

	void RetracePath(Node startNode, Node endNode) // retraces the path by using the parent property stored in each node, saves this path in a list and passes it to the grid class to be handled
	{
		List<Node> path = new List<Node>();
		Node currentNode = endNode;

		while (currentNode != startNode)
		{
			path.Add(currentNode);
			currentNode = currentNode.parent;
		}

		path.Reverse();
		grid.path = path;
	}

	public List<Node> GetNeighbours(Node node) // returns a list of all the nearest neighbours of a given node
	{
		List<Node> neighbours = new List<Node>();

		for (int x = -1; x <= 1; x++)
		{
			for (int y = -1; y <= 1; y++)
			{
				if (x == 0 && y == 0)
					continue;

				int checkX = node.gridX + x;
				int checkY = node.gridY + y;

				if (checkX >= 0 && checkX < grid.gridSizeX && checkY >= 0 && checkY < grid.gridSizeY)
				{
					neighbours.Add(grid.nodeGrid[checkX, checkY]);
				}
			}
		}

		return neighbours;
	}

	int GetDistance(Node nodeA, Node nodeB) // returns the distance between two given nodes
	{
		int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
		int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

		if (dstX > dstY)
			return 14 * dstY + 10 * (dstX - dstY);
		return 14 * dstX + 10 * (dstY - dstX);
	}
}
