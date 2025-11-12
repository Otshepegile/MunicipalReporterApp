// HeapAndGraphStructures.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalReporterApp
{
    // Priority Queue using Heap
    public class PriorityQueue
    {
        private List<ServiceRequest> heap;
        private bool isMinHeap;

        public PriorityQueue(bool minHeap = false)
        {
            heap = new List<ServiceRequest>();
            isMinHeap = minHeap;
        }

        public void Enqueue(ServiceRequest request)
        {
            heap.Add(request);
            int i = heap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (Compare(heap[i], heap[parent]) >= 0) break;
                Swap(i, parent);
                i = parent;
            }
        }

        public ServiceRequest Dequeue()
        {
            if (heap.Count == 0) return null;

            ServiceRequest result = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            int i = 0;
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int smallest = i;

                if (left < heap.Count && Compare(heap[left], heap[smallest]) < 0)
                    smallest = left;
                if (right < heap.Count && Compare(heap[right], heap[smallest]) < 0)
                    smallest = right;

                if (smallest == i) break;
                Swap(i, smallest);
                i = smallest;
            }

            return result;
        }

        public int Count => heap.Count;

        private int Compare(ServiceRequest a, ServiceRequest b)
        {
            int priorityCompare = a.Priority.CompareTo(b.Priority);
            if (priorityCompare != 0) return isMinHeap ? priorityCompare : -priorityCompare;
            return a.SubmitDate.CompareTo(b.SubmitDate);
        }

        private void Swap(int i, int j)
        {
            ServiceRequest temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }
    }

    // Graph for Service Area Management
    public class ServiceAreaGraph
    {
        private Dictionary<string, List<(string area, int distance)>> adjacencyList;

        public ServiceAreaGraph()
        {
            adjacencyList = new Dictionary<string, List<(string, int)>>();
        }

        public void AddArea(string area)
        {
            if (!adjacencyList.ContainsKey(area))
                adjacencyList[area] = new List<(string, int)>();
        }

        public void AddConnection(string area1, string area2, int distance)
        {
            AddArea(area1);
            AddArea(area2);

            adjacencyList[area1].Add((area2, distance));
            adjacencyList[area2].Add((area1, distance));
        }

        // Breadth First Search for area connectivity
        public List<string> BFS(string startArea)
        {
            List<string> result = new List<string>();
            HashSet<string> visited = new HashSet<string>();
            Queue<string> queue = new Queue<string>();

            visited.Add(startArea);
            queue.Enqueue(startArea);

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                result.Add(current);

                foreach (var neighbor in adjacencyList[current])
                {
                    if (!visited.Contains(neighbor.area))
                    {
                        visited.Add(neighbor.area);
                        queue.Enqueue(neighbor.area);
                    }
                }
            }

            return result;
        }

        // Prim's Algorithm for Minimum Spanning Tree
        public List<(string from, string to, int distance)> GetMinimumSpanningTree()
        {
            List<(string from, string to, int distance)> mst = new List<(string, string, int)>();
            HashSet<string> visited = new HashSet<string>();
            PriorityQueue<(int distance, string from, string to)> pq =
                new PriorityQueue<(int, string, string)>(true);

            if (adjacencyList.Count == 0) return mst;

            string start = adjacencyList.Keys.First();
            visited.Add(start);

            foreach (var neighbor in adjacencyList[start])
            {
                pq.Enqueue((neighbor.distance, start, neighbor.area));
            }

            while (pq.Count > 0 && visited.Count < adjacencyList.Count)
            {
                var (distance, from, to) = pq.Dequeue();

                if (visited.Contains(to)) continue;

                visited.Add(to);
                mst.Add((from, to, distance));

                foreach (var neighbor in adjacencyList[to])
                {
                    if (!visited.Contains(neighbor.area))
                    {
                        pq.Enqueue((neighbor.distance, to, neighbor.area));
                    }
                }
            }

            return mst;
        }
    }

    // Helper Priority Queue for MST
    public class PriorityQueue<T> where T : IComparable<T>
    {
        private List<T> heap;

        public PriorityQueue(bool minHeap = true)
        {
            heap = new List<T>();
        }

        public void Enqueue(T item)
        {
            heap.Add(item);
            int i = heap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (heap[i].CompareTo(heap[parent]) >= 0) break;
                Swap(i, parent);
                i = parent;
            }
        }

        public T Dequeue()
        {
            if (heap.Count == 0) return default(T);

            T result = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            Heapify(0);
            return result;
        }

        public int Count => heap.Count;

        private void Heapify(int i)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int smallest = i;

            if (left < heap.Count && heap[left].CompareTo(heap[smallest]) < 0)
                smallest = left;
            if (right < heap.Count && heap[right].CompareTo(heap[smallest]) < 0)
                smallest = right;

            if (smallest != i)
            {
                Swap(i, smallest);
                Heapify(smallest);
            }
        }

        private void Swap(int i, int j)
        {
            T temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }
    }
}