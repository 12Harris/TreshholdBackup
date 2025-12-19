using UnityEditor;
using System.Collections.Generic;
using System;

public class ListUtilities
{
    public static List<int> RemoveDuplicates(List<int> input)
    {
        HashSet<int> seen = new HashSet<int>();
        List<int> result = new List<int>();

        foreach (int num in input)
        {
            if (seen.Add(num))
            {
                result.Add(num);
            }
        }

        return result;
    }

    public static HashSet<T> FindCommonElements<T>(HashSet<T> set1, HashSet<T> set2)
    {
        HashSet<T> common = new HashSet<T>(set1);
        common.IntersectWith(set2);
        return common;
    }
}
