using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    class BFS
    {
        Dictionary<Tuple<int, int>, List<Tuple<int, int>>> pathsNeighboursList = new Dictionary<Tuple<int, int>, List<Tuple<int, int>>>();
        bool[,] linesMatrix = new bool[200, 200];

        public BFS()
        {
            GenerateNeighboursList();
        }

  
        public List<Tuple<int, int>> GetShortestPath(Tuple<int, int> start, Tuple<int, int> end)
        {
            var previous = new Dictionary<Tuple<int, int>, Tuple<int, int>>();

            var queue = new Queue<Tuple<int, int>>();
            queue.Enqueue(start);

            var endFound = false;

            while (!endFound)
            {
                var vertex = queue.Dequeue();
                foreach (var neighbor in pathsNeighboursList[vertex])
                {
                    if (neighbor.Equals(end))
                    {
                        previous[neighbor] = vertex;
                        endFound = true;
                        break;
                    }

                    if (previous.ContainsKey(neighbor))
                        continue;

                    previous[neighbor] = vertex;
                    queue.Enqueue(neighbor);
                }

            }

            var path = new List<Tuple<int, int>> { };

            var current = end;
            while (!current.Equals(start))
            {
                path.Add(current);
                current = previous[current];
            };

            path.Add(start);
            path.Reverse();

            
            return path;

        }

        public List<Tuple<int, int>> GetNoIntersectionPath(Tuple<int, int> start, Tuple<int, int> end)
        {
            var previous = new Dictionary<Tuple<int, int>, Tuple<int, int>>();

            var queue = new Queue<Tuple<int, int>>();
            queue.Enqueue(start);

            var endFound = false;
            while (!endFound && queue.Count > 0)
            {
                var vertex = queue.Dequeue();
                foreach (var neighbor in pathsNeighboursList[vertex])
                {
                    if (neighbor.Equals(end))
                    {
                        previous[neighbor] = vertex;
                        endFound = true;
                        break;
                    }

                    if (previous.ContainsKey(neighbor))
                        continue;

                    if (!linesMatrix[neighbor.Item1, neighbor.Item2])
                    {
                        previous[neighbor] = vertex;
                        queue.Enqueue(neighbor);
                    }
                }

            }

            var path = new List<Tuple<int, int>> { };

            if (endFound)
            {
                var current = end;
                while (!current.Equals(start))
                {
                    path.Add(current);
                    current = previous[current];
                    linesMatrix[current.Item1, current.Item2] = true;
                };

                path.Add(start);
                path.Reverse();
            }
            if (path.Count == 0)
            {
                path = GetShortestPath(start, end);
            }
            return path;

        }
       
        private void GenerateNeighboursList()
        {

            for (int i = 0; i < 200; i++)
            {
                for (int j = 0; j < 200; j++)
                {
                    Tuple<int, int> tuple = new Tuple<int, int>(i, j);
                    List<Tuple<int, int>> list = new List<Tuple<int, int>>();

                    if (i - 1 >= 0)
                        list.Add(new Tuple<int, int>(i - 1, j));
                    if (i + 1 < 200)
                        list.Add(new Tuple<int, int>(i + 1, j));

                    if (j - 1 >= 0)
                        list.Add(new Tuple<int, int>(i, j - 1));
                    if (j + 1 < 200)
                        list.Add(new Tuple<int, int>(i, j + 1));

                    pathsNeighboursList.Add(tuple, list);
                }
            }
        }
    }
}
