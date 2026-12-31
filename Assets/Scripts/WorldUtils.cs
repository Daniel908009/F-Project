using UnityEngine;
public static class WorldUtils
{
    public static Vector2 GetWrappedDirection(
        Vector2 current,
        Vector2 target,
        float worldWidth,
        float worldHeight)
    {
        Vector2 direction = target - current;

        direction.x = Mathf.Repeat(
            direction.x + worldWidth * 0.5f,
            worldWidth
        ) - worldWidth * 0.5f;

        direction.y = Mathf.Repeat(
            direction.y + worldHeight * 0.5f,
            worldHeight
        ) - worldHeight * 0.5f;

        return direction;
    }

    public static float WrapValue(float value, float min, float max)
    {
        return Mathf.Repeat(value - min, max - min) + min;
    }
}