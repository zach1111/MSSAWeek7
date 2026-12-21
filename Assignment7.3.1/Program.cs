/*
7.3.1
1. You are given the root of a binary search tree (BST) and an integer val.
Find the node in the BST that the node's value equals val and return the subtree rooted with that node.
If such a node does not exist, return null.
*/
/*
test data tree
            10 root
    5               15
1       6       11      18
*/

BinarySearchTree tree = new(
    new BSTNode(10)
    {
        Left = new BSTNode(5)
        {
            Left = new BSTNode(1),
            Right = new BSTNode(6)
        },
        Right = new BSTNode(15)
        {
            Left = new BSTNode(11),
            Right = new BSTNode(18)
        }
    });

int[] targets = [5, 11, 19];

foreach (int target in targets)
{
    BSTNode? result = BSTSearch(tree, target);
    Console.WriteLine(result is null
        ? $"{target} was not found"
        : $"{target} found; returned node value {result.Value}\tLeft = {result.Left}\tRight = {result.Right}");
}


BSTNode? BSTSearch(BinarySearchTree tree, int target)
{
    
    BSTNode? current = tree.Root;
    while (current is not null)
    {
        if (current.Value == target) return current;
        current = target < current.Value
            ? current.Left
            : current.Right;
    }
    return null;
}


class BinarySearchTree
{
    public BSTNode Root;

    public BinarySearchTree(BSTNode root){
        Root = root;
    }

}

class BSTNode
{
    public int Value;
    public BSTNode? Left;
    public BSTNode? Right;

    public BSTNode(int value)
    {
        Value = value;
    }
    
}