using UnityEngine;

public static class MathHelper
{
    public static bool ObjectBInFrontOfObjectA(Transform a, Transform b)
    {
        Vector3 heading = b.position - a.position;
        Vector3 fwd = a.forward;

        return Vector3.Dot(heading, fwd) > 0f;
    }
}
