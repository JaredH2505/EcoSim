using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfinding 
{
    private const int MOVE_STRAIGHT_COST = 10;

    private Grid<PathNode> grid;

    private List<PathNode> openList;
    private List<PathNode> closedList;

   public Pathfinding(int width, int height)
    {
        grid = new Grid<PathNode>(width, height, 16, Vector3.zero, (Grid<PathNode> g, int x, int y) => new PathNode(g, x, y));
    }

    public Grid<PathNode> GetGrid() { return grid; }

    public List<Vector3> FindPath(Vector3 startWorldPosition, Vector3 endWorldPosition)
    {
        grid.GetTilePosition(startWorldPosition, out int startX, out int startY);
        grid.GetTilePosition(endWorldPosition, out int endX, out int endY);
        List<PathNode> path = FindPath(startX, startY, endX, endY);
        if (path == null)
        {
            return null;
        }
        else
        {
            List<Vector3> vectorPath = new List<Vector3>();
            foreach (PathNode pathNode in path)
            {
                vectorPath.Add(new Vector3(pathNode.x, pathNode.y) * grid.getCellSize() + Vector3.one * grid.getCellSize() * 0.5f);
            }
            return vectorPath;
        }

    }

    public List<PathNode> FindPath(int startX, int startY, int endX, int endY)
    {
        PathNode startNode = grid.GetValue(startX, startY);
        PathNode endNode = grid.GetValue(endX, endY);

        openList = new List<PathNode> {startNode };
        closedList = new List<PathNode>();

        for(int x =0;x<grid.GetWidth();x++)
        {
            for(int y=0;y<grid.GetHeight();y++)
            {
                PathNode pathNode = grid.GetValue(x, y);
                pathNode.gCost = int.MaxValue;
                pathNode.CalculateFCost();
                pathNode.cameFromNode = null;
            }
        }


        startNode.gCost = 0;
        startNode.hCost = CalculateDistant(startNode, endNode);
        startNode.CalculateFCost();

        while(openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostNode(openList);
            if(currentNode == endNode)
            {
                return CalculatePath(endNode);
            }
            openList.Remove(currentNode);
            closedList.Add(currentNode);

            foreach(PathNode neighbourNode in GetNeighbourList(currentNode))
            {
                if (closedList.Contains(neighbourNode))
                    continue;
                if(!neighbourNode.isWalkable) { 
                    closedList.Add(neighbourNode);
                    continue;
                }
                int tentativeGCost = currentNode.gCost+ CalculateDistant(currentNode,neighbourNode);
                if(tentativeGCost < neighbourNode.gCost)
                {
                    neighbourNode.cameFromNode = currentNode;
                    neighbourNode.gCost = tentativeGCost;
                    neighbourNode.hCost = CalculateDistant(neighbourNode, endNode);
                    neighbourNode.CalculateFCost();
                    if (!openList.Contains(neighbourNode))
                    {
                        openList.Add(neighbourNode);
                    }
                }
            }

        }

        //Out of Node in openList
        //Searched over the whole list and didn't find path to target so return null
        return null;


    }


    private List<PathNode> GetNeighbourList(PathNode currentNode)
    {
        List<PathNode > neighbourList = new List<PathNode>();
        //Left Node
        if(currentNode.x -1 >= 0)
        {
            neighbourList.Add(grid.GetValue(currentNode.x-1, currentNode.y));
        }
        if (currentNode.x + 1 < grid.GetWidth())
        {
            neighbourList.Add(grid.GetValue(currentNode.x + 1, currentNode.y));
        }
        if(currentNode.y -1 >= 0) { neighbourList.Add(grid.GetValue(currentNode.x, currentNode.y - 1)); }
        if(currentNode.y  + 1 < grid.GetHeight()) { neighbourList.Add(grid.GetValue(currentNode.x, currentNode.y + 1)); }
        return neighbourList;
    }

    private List<PathNode> CalculatePath(PathNode endNode)
    {
        List<PathNode> path = new List<PathNode>();
        path.Add(endNode);
        PathNode currentNode = endNode;
        while(currentNode.cameFromNode != null)
        {
            path.Add(currentNode.cameFromNode);
            currentNode = currentNode.cameFromNode;
        }
        path.Reverse();
        return path;
    }

    private PathNode GetLowestFCostNode(List<PathNode> pathNodeList)
    {
        PathNode lowestFCostNode = pathNodeList[0];
        for(int i=1;i<pathNodeList.Count;i++)
        {
            if (pathNodeList[i].fCost < lowestFCostNode.fCost)
            {
                lowestFCostNode = pathNodeList[i];
            }
        }
        return lowestFCostNode;
    }

    private int CalculateDistant(PathNode a, PathNode b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs (a.y - b.y);
        return (xDistance + yDistance) * MOVE_STRAIGHT_COST;
    }


}
