namespace NodesEdges2
{
    internal class Program
    {
        class Node
        {
            public string Alphabet { get; set; }
            public List<Edge> Edges { get; set; }

            public Node(string alphabet)
            {
                Alphabet = alphabet;
                Edges = new List<Edge>();
            }
        }

        class Edge
        {
            public Node Target { get; set; }
            public int Weight { get; set; }

            public Edge(Node target, int weight)
            {
                Target = target;
                Weight = weight;
            }
            static void Main(string[] args)
            {
                var A = new Node("A");
                var B = new Node("B");
                var C = new Node("C");
                var L = new Node("L");
                var K = new Node("K");
                var M = new Node("M");

                A.Edges.Add(new Edge(B, 5));
                A.Edges.Add(new Edge(C, 2));
                A.Edges.Add(new Edge(M, 1));

                B.Edges.Add(new Edge(C, 2));
                B.Edges.Add(new Edge(A, 5));

                C.Edges.Add(new Edge(B, 2));
                C.Edges.Add(new Edge(K, 4));
                C.Edges.Add(new Edge(M, 2));

                L.Edges.Add(new Edge(M, 3));
                L.Edges.Add(new Edge(K, 1));

                M.Edges.Add(new Edge(A, 1));
                M.Edges.Add(new Edge(C, 2));
                M.Edges.Add(new Edge(L, 3));

                K.Edges.Add(new Edge(C, 4));
                K.Edges.Add(new Edge(L, 1));

                Dictionary<Node, List<Edge>> graph = new Dictionary<Node, List<Edge>>()
                {
                    {A, new List<Edge>(A.Edges) },
                    {B, new List<Edge>(B.Edges) },
                    {C, new List<Edge>(C.Edges) },
                    {L, new List<Edge>(L.Edges) },
                    {M, new List<Edge>(M.Edges) },
                    {K, new List<Edge>(K.Edges) },
                };

                foreach (var node in graph)
                {
                    Console.Write($"{node.Key.Alphabet}: ");
                    foreach (var edge in node.Value)
                    {
                        Console.Write($"{edge.Target.Alphabet} [{edge.Weight}]  ");
                    }
                    Console.WriteLine("\n");
                }

            }
        }
    }
}
