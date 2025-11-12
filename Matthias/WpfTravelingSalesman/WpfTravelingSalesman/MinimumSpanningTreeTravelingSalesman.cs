using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace WpfTravelingSalesman
{
    public class MinimumSpanningTreeTravelingSalesman
    {
        private List<Place> bestPath;

        public MinimumSpanningTreeTravelingSalesman(List<Place> places, Place startingCity)
        {
            //switch starting city to first place
            places.Remove(startingCity);
            places.Insert(0, startingCity);


            // from list<place> places generate 2D cost array

            int n = places.Count;
            int[][] cost = new int[n][];
            for (int i = 0; i < n; i++)
            {
                cost[i] = new int[n];
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        cost[i][j] = 0;
                    }
                    else
                    {
                        cost[i][j] = GeneticTravelingSalesman.getDistance(places[i], places[j]);
                    }
                }
            }

            //do stuff
            List<int[]> tour = tsp(cost);
            int tspCost = tourCost(tour.ToArray());

            // convert tour back to list of place
            List<Place> tourPlaces = new List<Place>();
            for (int i = 0; i < tour.Count; i++)
            {
                int u = tour[i][0];
                int v = tour[i][1];
                int weight = tour[i][2];
                tourPlaces.Add(places[u]);
            }

            bestPath = tourPlaces;
        }

        public List<Place> getBestPath()
        {
            if (bestPath != null) return bestPath;
            throw new Exception("getBestPath() must be called after start()");
        }

        // function to calculate the cost of the tour
        static int tourCost(int[][] tour)
        {
            int cost = 0;
            foreach (int[] edge in tour)
            {
                cost += edge[2];
            }
            return cost;
        }

        // function to find the eulerian circuit
        static void eulerianCircuit(int[][][] adj, int u, List<int> tour, bool[] visited, int parent)
        {
            visited[u] = true;
            tour.Add(u);

            foreach (int[] neighbor in adj[u])
            {
                int v = neighbor[0];
                if (v == parent) continue;

                if (visited[v] == false)
                {
                    eulerianCircuit(adj, v, tour, visited, u);
                }
            }
        }

        // function to find the minimum spanning tree
        static List<int[]> findMST(int[][][] adj, ref int mstCost)
        {
            int n = adj.Length;

            // to marks the visited nodes
            bool[] visited = new bool[n];

            // stores edges of minimum spanning tree
            List<int[]> mstEdges = new List<int[]>();

            SortedSet<int[]> pq = new SortedSet<int[]>(new Comparer());
            pq.Add(new int[] { 0, 0, -1 });

            while (pq.Count > 0)
            {
                int[] current = pq.Min;
                pq.Remove(current);

                int u = current[1];
                int weight = current[0];
                int parent = current[2];

                if (visited[u]) continue;

                mstCost += weight;
                visited[u] = true;

                if (parent != -1)
                {
                    mstEdges.Add(new int[] { u, parent, weight });
                }

                foreach (int[] neighbor in adj[u])
                {
                    int v = neighbor[0];
                    if (v == parent) continue;
                    int w = neighbor[1];

                    if (!visited[v])
                    {
                        pq.Add(new int[] { w, v, u });
                    }
                }
            }
            return mstEdges;
        }

        class Comparer : IComparer<int[]>
        {
            public int Compare(int[] a, int[] b)
            {
                int cmp = a[0].CompareTo(b[0]);
                if (cmp == 0)
                {
                    cmp = a[1].CompareTo(b[1]);
                    if (cmp == 0)
                    {
                        cmp = a[2].CompareTo(b[2]);
                    }
                }
                return cmp;
            }
        }

        // function to implement approximate TSP
        static List<int[]> approximateTSP(int[][][] adj)
        {
            int n = adj.Length;

            // to store the cost of minimum spanning tree
            int mstCost = 0;

            // stores edges of minimum spanning tree
            List<int[]> mstEdges = findMST(adj, ref mstCost);

            // create adjacency list for mst
            List<int[]>[] mstAdj = new List<int[]>[n];
            for (int i = 0; i < n; i++)
            {
                mstAdj[i] = new List<int[]>();
            }
            foreach (int[] e in mstEdges)
            {
                mstAdj[e[0]].Add(new int[] { e[1], e[2] });
                mstAdj[e[1]].Add(new int[] { e[0], e[2] });
            }

            // convert mstAdj to int[][][] mstAdjArr
            int[][][] mstAdjArr = new int[n][][];
            for (int i = 0; i < n; i++)
            {
                mstAdjArr[i] = mstAdj[i].ToArray();
            }

            // to store the eulerian tour
            List<int> tour = new List<int>();
            eulerianCircuit(mstAdjArr, 0, tour, new bool[n], -1);

            // add the starting node to the tour
            tour.Add(0);

            // to store the final tour path
            List<int[]> tourPath = new List<int[]>();

            for (int i = 0; i < tour.Count - 1; i++)
            {
                int u = tour[i];
                int v = tour[i + 1];
                int weight = 0;

                // find the weight of the edge u -> v
                foreach (int[] neighbor in adj[u])
                {
                    if (neighbor[0] == v)
                    {
                        weight = neighbor[1];
                        break;
                    }
                }

                // add the edge to the tour path
                tourPath.Add(new int[] { u, v, weight });
            }

            return tourPath;
        }

        // function to calculate if the 
        // triangle inequality is violated
        static bool triangleInequality(int[][][] adj)
        {
            int n = adj.Length;

            // Sort each adjacency list based 
            // on the weight of the edges
            for (int i = 0; i < n; i++)
            {
                Array.Sort(adj[i], (a, b) => a[1].CompareTo(b[1]));
            }

            // check triangle inequality for each 
            // triplet of nodes (u, v, w)
            for (int u = 0; u < n; u++)
            {
                foreach (int[] x in adj[u])
                {
                    int v = x[0];
                    int costUV = x[1];

                    foreach (int[] y in adj[v])
                    {
                        int w = y[0];
                        int costVW = y[1];

                        // check if there is an edge u -> w
                        // check the triangle inequality
                        foreach (int[] z in adj[u])
                        {
                            if (z[0] == w)
                            {
                                int costUW = z[1];

                                // if the triangle inequality is violated
                                if ((costUV + costVW < costUW) && (u < w))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }
            }

            // no violations found
            return false;
        }

        // function to create the adjacency list
        static int[][][] createList(int[][] cost)
        {
            int n = cost.Length;

            // to store the adjacency list
            List<int[]>[] adj = new List<int[]>[n];
            for (int u = 0; u < n; u++)
            {
                adj[u] = new List<int[]>();
                for (int v = 0; v < n; v++)
                {

                    // if there is no edge between u and v
                    if (cost[u][v] == 0) continue;

                    // add the edge to the adjacency list
                    adj[u].Add(new int[] { v, cost[u][v] });
                }
            }

            int[][][] adjArr = new int[n][][];
            for (int u = 0; u < n; u++)
            {
                adjArr[u] = adj[u].ToArray();
            }
            return adjArr;
        }

        // function to solve the travelling salesman problem
        static List<int[]> tsp(int[][] cost)
        {

            // create the adjacency list
            int[][][] adj = createList(cost);

            /*
            if(triangleInequality(adj)) {
                Console.WriteLine("Triangle Inequality Violation");
                return -1;
            }
            */

            // construct the travelling salesman tour
            List<int[]> tspTour = approximateTSP(adj);

            // calculate the cost of the tour
            //int tspCost = tourCost(tspTour.ToArray());

            return tspTour;
        }
    }
}
