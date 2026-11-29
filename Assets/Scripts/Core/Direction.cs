using UnityEngine;

public enum Direction { Up, Right, Down, Left }

public static class DirectionUtil
{
    public static Vector2Int ToVector(Direction d)
    {
        switch (d)
        {
            case Direction.Up: return Vector2Int.up;
            case Direction.Right: return Vector2Int.right;
            case Direction.Down: return Vector2Int.down;
            case Direction.Left: return Vector2Int.left;
            default: return Vector2Int.zero;
        }
    }

    public static Direction RotateCW(Direction d)
    {
        return (Direction)(((int)d + 1) % 4);
    }

    public static float ToAngle(Direction d)
    {
        switch (d)
        {
            case Direction.Up: return 0f;
            case Direction.Right: return -90f;
            case Direction.Down: return 180f;
            case Direction.Left: return 90f;
            default: return 0f;
        }
    }
}
