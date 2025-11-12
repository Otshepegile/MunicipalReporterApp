using System;
using System.Collections.Generic;

namespace MunicipalReporterApp
{
    // Basic Tree Node
    public class TreeNode<T> where T : IComparable<T>
    {
        public T Data { get; set; }
        public List<TreeNode<T>> Children { get; set; }

        public TreeNode(T data)
        {
            Data = data;
            Children = new List<TreeNode<T>>();
        }

        public void AddChild(T data)
        {
            Children.Add(new TreeNode<T>(data));
        }
    }

    // Basic Tree Implementation
    public class BasicTree<T> where T : IComparable<T>
    {
        public TreeNode<T> Root { get; set; }

        public BasicTree(T rootData)
        {
            Root = new TreeNode<T>(rootData);
        }

        public void AddToRoot(T data)
        {
            Root.AddChild(data);
        }

        public List<T> GetAllData()
        {
            List<T> result = new List<T>();
            Traverse(Root, result);
            return result;
        }

        private void Traverse(TreeNode<T> node, List<T> result)
        {
            if (node == null) return;
            result.Add(node.Data);
            foreach (var child in node.Children)
            {
                Traverse(child, result);
            }
        }
    }

    // Binary Tree Node
    public class BinaryTreeNode<T>
    {
        public T Data { get; set; }
        public BinaryTreeNode<T> Left { get; set; }
        public BinaryTreeNode<T> Right { get; set; }

        public BinaryTreeNode(T data)
        {
            Data = data;
        }
    }

    // Binary Tree Implementation
    public class BinaryTree<T>
    {
        public BinaryTreeNode<T> Root { get; set; }

        public void Insert(T data)
        {
            Root = InsertRec(Root, data);
        }

        private BinaryTreeNode<T> InsertRec(BinaryTreeNode<T> node, T data)
        {
            if (node == null)
                return new BinaryTreeNode<T>(data);

            // Simple insertion strategy for demonstration
            if (node.Left == null)
                node.Left = new BinaryTreeNode<T>(data);
            else if (node.Right == null)
                node.Right = new BinaryTreeNode<T>(data);
            else
                node.Left = InsertRec(node.Left, data); // Default to left

            return node;
        }
    }

    // Binary Search Tree Node
    public class BSTNode
    {
        public ServiceRequest Data { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }

        public BSTNode(ServiceRequest data)
        {
            Data = data;
        }
    }

    // Binary Search Tree Implementation
    public class BinarySearchTree
    {
        private BSTNode root;

        public void Insert(ServiceRequest data)
        {
            root = InsertRec(root, data);
        }

        private BSTNode InsertRec(BSTNode node, ServiceRequest data)
        {
            if (node == null)
            {
                return new BSTNode(data);
            }

            if (string.Compare(data.RequestId, node.Data.RequestId) < 0)
            {
                node.Left = InsertRec(node.Left, data);
            }
            else if (string.Compare(data.RequestId, node.Data.RequestId) > 0)
            {
                node.Right = InsertRec(node.Right, data);
            }

            return node;
        }

        public ServiceRequest Search(string requestId)
        {
            return SearchRec(root, requestId);
        }

        private ServiceRequest SearchRec(BSTNode node, string requestId)
        {
            if (node == null) return null;

            int comparison = string.Compare(requestId, node.Data.RequestId);
            if (comparison == 0) return node.Data;
            if (comparison < 0) return SearchRec(node.Left, requestId);
            return SearchRec(node.Right, requestId);
        }

        public List<ServiceRequest> InOrderTraversal()
        {
            List<ServiceRequest> result = new List<ServiceRequest>();
            InOrderRec(root, result);
            return result;
        }

        private void InOrderRec(BSTNode node, List<ServiceRequest> result)
        {
            if (node != null)
            {
                InOrderRec(node.Left, result);
                result.Add(node.Data);
                InOrderRec(node.Right, result);
            }
        }
    }

    // AVL Tree Node
    public class AVLNode
    {
        public ServiceRequest Data { get; set; }
        public AVLNode Left { get; set; }
        public AVLNode Right { get; set; }
        public int Height { get; set; }

        public AVLNode(ServiceRequest data)
        {
            Data = data;
            Height = 1;
        }
    }

    // AVL Tree Implementation
    public class AVLTree
    {
        private AVLNode root;

        public void Insert(ServiceRequest data)
        {
            root = InsertRec(root, data);
        }

        private AVLNode InsertRec(AVLNode node, ServiceRequest data)
        {
            if (node == null) return new AVLNode(data);

            if (string.Compare(data.RequestId, node.Data.RequestId) < 0)
                node.Left = InsertRec(node.Left, data);
            else if (string.Compare(data.RequestId, node.Data.RequestId) > 0)
                node.Right = InsertRec(node.Right, data);
            else
                return node; // Duplicate not allowed

            node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));

            int balance = GetBalance(node);

            // Left Left Case
            if (balance > 1 && string.Compare(data.RequestId, node.Left.Data.RequestId) < 0)
                return RightRotate(node);

            // Right Right Case
            if (balance < -1 && string.Compare(data.RequestId, node.Right.Data.RequestId) > 0)
                return LeftRotate(node);

            // Left Right Case
            if (balance > 1 && string.Compare(data.RequestId, node.Left.Data.RequestId) > 0)
            {
                node.Left = LeftRotate(node.Left);
                return RightRotate(node);
            }

            // Right Left Case
            if (balance < -1 && string.Compare(data.RequestId, node.Right.Data.RequestId) < 0)
            {
                node.Right = RightRotate(node.Right);
                return LeftRotate(node);
            }

            return node;
        }

        private int GetHeight(AVLNode node)
        {
            return node?.Height ?? 0;
        }

        private int GetBalance(AVLNode node)
        {
            return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
        }

        private AVLNode RightRotate(AVLNode y)
        {
            AVLNode x = y.Left;
            AVLNode T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

            return x;
        }

        private AVLNode LeftRotate(AVLNode x)
        {
            AVLNode y = x.Right;
            AVLNode T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

            return y;
        }

        public ServiceRequest Search(string requestId)
        {
            return SearchRec(root, requestId);
        }

        private ServiceRequest SearchRec(AVLNode node, string requestId)
        {
            if (node == null) return null;

            int comparison = string.Compare(requestId, node.Data.RequestId);
            if (comparison == 0) return node.Data;
            if (comparison < 0) return SearchRec(node.Left, requestId);
            return SearchRec(node.Right, requestId);
        }
    }

    // Red-Black Tree Implementation
    public enum NodeColor { Red, Black }

    public class RBNode
    {
        public ServiceRequest Data { get; set; }
        public RBNode Left { get; set; }
        public RBNode Right { get; set; }
        public RBNode Parent { get; set; }
        public NodeColor Color { get; set; }

        public RBNode(ServiceRequest data)
        {
            Data = data;
            Color = NodeColor.Red;
            Left = null;
            Right = null;
            Parent = null;
        }
    }

    public class RedBlackTree
    {
        private RBNode root;
        private RBNode TNULL;

        public RedBlackTree()
        {
            TNULL = new RBNode(null);
            TNULL.Color = NodeColor.Black;
            TNULL.Left = null;
            TNULL.Right = null;
            root = TNULL;
        }

        public void Insert(ServiceRequest key)
        {
            RBNode node = new RBNode(key);
            node.Parent = null;
            node.Data = key;
            node.Left = TNULL;
            node.Right = TNULL;
            node.Color = NodeColor.Red;

            RBNode y = null;
            RBNode x = this.root;

            while (x != TNULL)
            {
                y = x;
                if (string.Compare(node.Data.RequestId, x.Data.RequestId) < 0)
                    x = x.Left;
                else
                    x = x.Right;
            }

            node.Parent = y;
            if (y == null)
                root = node;
            else if (string.Compare(node.Data.RequestId, y.Data.RequestId) < 0)
                y.Left = node;
            else
                y.Right = node;

            if (node.Parent == null)
            {
                node.Color = NodeColor.Black;
                return;
            }

            if (node.Parent.Parent == null)
                return;

            FixInsert(node);
        }

        private void FixInsert(RBNode k)
        {
            RBNode u;
            while (k.Parent.Color == NodeColor.Red)
            {
                if (k.Parent == k.Parent.Parent.Right)
                {
                    u = k.Parent.Parent.Left;
                    if (u.Color == NodeColor.Red)
                    {
                        u.Color = NodeColor.Black;
                        k.Parent.Color = NodeColor.Black;
                        k.Parent.Parent.Color = NodeColor.Red;
                        k = k.Parent.Parent;
                    }
                    else
                    {
                        if (k == k.Parent.Left)
                        {
                            k = k.Parent;
                            RightRotate(k);
                        }
                        k.Parent.Color = NodeColor.Black;
                        k.Parent.Parent.Color = NodeColor.Red;
                        LeftRotate(k.Parent.Parent);
                    }
                }
                else
                {
                    u = k.Parent.Parent.Right;
                    if (u.Color == NodeColor.Red)
                    {
                        u.Color = NodeColor.Black;
                        k.Parent.Color = NodeColor.Black;
                        k.Parent.Parent.Color = NodeColor.Red;
                        k = k.Parent.Parent;
                    }
                    else
                    {
                        if (k == k.Parent.Right)
                        {
                            k = k.Parent;
                            LeftRotate(k);
                        }
                        k.Parent.Color = NodeColor.Black;
                        k.Parent.Parent.Color = NodeColor.Red;
                        RightRotate(k.Parent.Parent);
                    }
                }
                if (k == root) break;
            }
            root.Color = NodeColor.Black;
        }

        private void LeftRotate(RBNode x)
        {
            RBNode y = x.Right;
            x.Right = y.Left;
            if (y.Left != TNULL)
                y.Left.Parent = x;
            y.Parent = x.Parent;
            if (x.Parent == null)
                this.root = y;
            else if (x == x.Parent.Left)
                x.Parent.Left = y;
            else
                x.Parent.Right = y;
            y.Left = x;
            x.Parent = y;
        }

        private void RightRotate(RBNode x)
        {
            RBNode y = x.Left;
            x.Left = y.Right;
            if (y.Right != TNULL)
                y.Right.Parent = x;
            y.Parent = x.Parent;
            if (x.Parent == null)
                this.root = y;
            else if (x == x.Parent.Right)
                x.Parent.Right = y;
            else
                x.Parent.Left = y;
            y.Right = x;
            x.Parent = y;
        }

        public ServiceRequest Search(string requestId)
        {
            return SearchTreeHelper(this.root, requestId);
        }

        private ServiceRequest SearchTreeHelper(RBNode node, string requestId)
        {
            if (node == TNULL) return null;

            int comparison = string.Compare(requestId, node.Data.RequestId);
            if (comparison == 0) return node.Data;
            if (comparison < 0) return SearchTreeHelper(node.Left, requestId);
            return SearchTreeHelper(node.Right, requestId);
        }

        public List<ServiceRequest> InOrderTraversal()
        {
            List<ServiceRequest> result = new List<ServiceRequest>();
            InOrderHelper(this.root, result);
            return result;
        }

        private void InOrderHelper(RBNode node, List<ServiceRequest> result)
        {
            if (node != TNULL)
            {
                InOrderHelper(node.Left, result);
                result.Add(node.Data);
                InOrderHelper(node.Right, result);
            }
        }
    }
}