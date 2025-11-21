using System;
using System.Diagnostics;

namespace BinarySearchTreeTest
{
    class BinarySearchTreeTest
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SOP: Binære træer og tidskompleksitet.\n\n");


            int[] ns = { 10000, 30000, 50000, 80000, 120000, 180000, 250000, 350000, 500000 };
            int numSearches = 5000;
            var rand = new Random(0);

            Console.WriteLine("Type;N;GnsntlSammenligninger;SamletTidMs");

            foreach (int n in ns)
            {
                int[] data = Enumerable.Range(1, n).ToArray();

                var unbalanced = BuildUnbalancedTree(data);
                MeasureSearches("Ubalanceret", n, unbalanced, numSearches, rand);

                var balanced = BuildBalancedTree(data);
                MeasureSearches("Balanceret", n, balanced, numSearches, rand);
            }
        }

        static BinarySearchTree BuildUnbalancedTree(int[] data)
        {
            var tree = new BinarySearchTree();
            foreach (var x in data)
            {
                tree.Insert(x);
            }
            return tree;
        }

        static BinarySearchTree BuildBalancedTree(int[] sortedData)
        {
            var tree = new BinarySearchTree();
            InsertMiddle(sortedData, 0, sortedData.Length - 1, tree);
            return tree;
        }

        static void InsertMiddle(int[] arr, int left, int right, BinarySearchTree tree)
        {
            if (left > right) return;

            int mid = (left + right) / 2;
            tree.Insert(arr[mid]);

            InsertMiddle(arr, left, mid - 1, tree);
            InsertMiddle(arr, mid + 1, right, tree);
        }

        static void MeasureSearches(string type, int n, BinarySearchTree tree, int numSearches, Random rand)
        {
            var sw = new Stopwatch();
            long totalComparisons = 0;

            sw.Start();
            for (int i = 0; i < numSearches; i++)
            {
                int value = rand.Next(1, n + 1);

                tree.ResetComparisonCount();
                bool found = tree.Search(value);
                totalComparisons += tree.ComparisonCount;
            }
            sw.Stop();

            double avgComparisons = totalComparisons / (double)numSearches;
            double totalTimeMs = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine($"{type};{n};{avgComparisons};{totalTimeMs:0.0000}");
        }
    }

    class Node
    {
        public int Value;
        public Node Left;
        public Node Right;

        public Node(int value)
        {
            Value = value;
        }
    }

    class BinarySearchTree
    {
        private Node _root;

        public int ComparisonCount { get; private set; }

        public void ResetComparisonCount()
        {
            ComparisonCount = 0;
        }

        public void Insert(int value)
        {
            if (_root == null)
            {
                _root = new Node(value);
                return;
            }

            Node current = _root;

            while (true)
            {
                ComparisonCount++;

                if (value < current.Value)
                {
                    if (current.Left == null)
                    {
                        current.Left = new Node(value);
                        return;
                    }
                    current = current.Left;
                }
                else if (value > current.Value)
                {
                    if (current.Right == null)
                    {
                        current.Right = new Node(value);
                        return;
                    }
                    current = current.Right;
                }
                else
                {
                    return;
                }
            }
        }

        public bool Search(int value)
        {
            Node current = _root;

            while (current != null)
            {
                ComparisonCount++;

                if (value == current.Value)
                    return true;

                if (value < current.Value)
                    current = current.Left;
                else
                    current = current.Right;
            }

            return false;
        }
    }
}
