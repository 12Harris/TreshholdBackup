using UnityEngine;
using Treshhold.DataStrucures;
using System.Collections.Generic;
public class BinaryTreeTest : MonoBehaviour
{
    private BinaryTree<int> _bTree = new BinaryTree<int>();

    void Start()
    {
        _bTree.AppendRange(new List<int> { 1, 2, 3, 4, 5, 6, 7 });

        //Traverse the tree in level order to get maxlevels
        _bTree.Display();

    }
}