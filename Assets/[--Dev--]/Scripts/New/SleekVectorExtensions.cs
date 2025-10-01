using UnityEngine;

public static class SleekVectorExtensions
{
    public static Vector3 SleekWithX(this Vector3 vec, float x)
    {
        vec.x = x;
        return vec;
    }
    
    public static Vector3 SleekWithY(this Vector3 vec, float y)
    {
        vec.y = y;
        return vec;
    }

    public static Vector3 SleekWithZ(this Vector3 vec, float z)
    {
        vec.z = z;
        return vec;
    }

    public static Vector2 SleekWithX(this Vector2 vec, float x)
    {
        vec.x = x;
        return vec;
    }

    public static Vector2 SleekWithY(this Vector2 vec, float y)
    {
        vec.y = y;
        return vec;
    }


    public static Vector3 SleekWithXY(this Vector3 vec, float x,float y)
    {
        vec.x = x;
        vec.y = y;
        return vec;
    }

    public static Vector3 SleekWithXZ(this Vector3 vec, float x,float z)
    {
        vec.x = x;
        vec.z = z;
        return vec;
    }

    public static Vector3 SleekWithYZ(this Vector3 vec, float y,float z)
    {
        vec.y = y;
        vec.z = z;
        return vec;
    }


    public static Vector2 Sleek_GetNearest_PointToVector(this Vector2 vec,Vector2 point)
    {
        return vec.Sleek_GetNearest_PointToVector(point, out var distance, out var endNearest);
    }

    public static Vector2 Sleek_GetNearest_PointToVector(this Vector2 vec, Vector2 point, out float distance)
    {
       return vec.Sleek_GetNearest_PointToVector(point, out distance, out var endNearest);
    }

    public static Vector2 Sleek_GetNearest_PointToVector(this Vector2 vec,Vector2 point,out float distance,out bool endNearest)
    {
        if (Vector2.Angle(vec,point)>=90)
        {
            distance = point.magnitude;
            endNearest = true;
            return Vector2.zero;
        }

        if (Vector2.Angle((point - vec), -vec) >= 90)
        {
            distance = (point - vec).magnitude;
            endNearest = true;
            return vec;
        }

        endNearest = false;
        distance = Mathf.Sin(Vector2.Angle(vec, point) * Mathf.Deg2Rad)*point.magnitude;
        return point.magnitude * Mathf.Cos(Vector2.Angle(vec, point) * Mathf.Deg2Rad)  * vec.normalized;
    }

    public static Vector2 Sleek_ToXZ(this Vector3 vec)
    {
        return new Vector2(vec.x,vec.z);
    }

    // ReSharper disable once InconsistentNaming
    public static Vector3 Sleek_ToXZtoXYZ(this Vector2 vec,float? y=null)
    {
        return new Vector3(vec.x, y ?? 0, vec.y);
    }

    public static float Sleek_RandomWithIn(this Vector2 vec)
    {
        return Random.Range(vec.x<vec.y? vec.x : vec.y, vec.x<vec.y? vec.y:vec.x);
    }

    public static int Sleek_RandomWithIn(this Vector2Int vec)
    {
        return Random.Range(vec.x<vec.y? vec.x : vec.y, vec.x<vec.y? vec.y:vec.x);
    }

    public static float Sleek_Lerb(this Vector2Int vec,float value)
    {
        return Mathf.Lerp(vec.x,vec.y,value);
    }

    public static float Sleek_Clamp(this Vector2 vec, float val)
    {
        return Mathf.Clamp(val, vec.x, vec.y);
    }

}

public static class SleekPrimitiveExtensions
{
    public static int Sleek_FloorTo(this int value, int digit)
    {
        var pow = (int)Mathf.Pow(10,digit);
        return (value / pow) * pow;
    }
}

public static class SleekColorExtensions
{
    public static Color Sleek_WithAlpha(this Color color, float a)
    {
        color.a = a;
        return color;
    }
}