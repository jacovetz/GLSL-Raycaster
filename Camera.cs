using System.Reflection.Metadata;
using SFML.System;

class Camera
{
    public Vector3f Position;
    public float Pitch = 0;
    public float Yaw = 0;

    public Camera()
    {
        Position = new Vector3f(0, 0, 0);
    }

    public Vector3f LookRay()
    {
        Vector2f uv = new Vector2f(0, 0);
        Vector3f rayDir = new Vector3f(uv.X, uv.Y, 1);
        rayDir = rayDir.Normalized();
        
        float rotatedY = rayDir.Y * MathF.Cos(Pitch) - rayDir.Z * MathF.Sin(Pitch);
        float rotatedZ = rayDir.Y * MathF.Sin(Pitch) + rayDir.Z * MathF.Cos(Pitch);

        rayDir.Y = rotatedY;
        rayDir.Z = rotatedZ;

        float rotatedX = rayDir.X * MathF.Cos(Yaw) + rayDir.Z * MathF.Sin(Yaw);
        rotatedZ = -rayDir.X *  MathF.Sin(Yaw) + rayDir.Z *  MathF.Cos(Yaw);

        rayDir.X = rotatedX;
        rayDir.Z = rotatedZ;
        

        return rayDir;
    }

    public HitData? GetHitInLook(Map map)
    {
        float reachDistance = 10f;
        Vector3f direction = LookRay();

        Vector3f mapPosition = new Vector3f(
            MathF.Floor(Position.X),
            MathF.Floor(Position.Y),
            MathF.Floor(Position.Z)
        );

        Vector3f deltaDistance = new Vector3f(
            direction.X != 0 ? MathF.Abs(1 / direction.X) : float.PositiveInfinity,
            direction.Y != 0 ? MathF.Abs(1 / direction.Y) : float.PositiveInfinity,
            direction.Z != 0 ? MathF.Abs(1 / direction.Z) : float.PositiveInfinity
        );

        Vector3f step = new Vector3f(0, 0, 0);
        Vector3f sideDistance = new Vector3f(0, 0, 0);

        if (direction.X < 0)
        {
            step.X = -1;
            sideDistance.X = (Position.X- mapPosition.X) * deltaDistance.X;
        }
        else
        {
            step.X = 1;
            sideDistance.X = (mapPosition.X - Position.X + 1) * deltaDistance.X;
        }

        if (direction.Y < 0)
        {
            step.Y = -1;
            sideDistance.Y = (Position.Y- mapPosition.Y) * deltaDistance.Y;
        }
        else
        {
            step.Y = 1;
            sideDistance.Y = (mapPosition.Y - Position.Y + 1) * deltaDistance.Y;
        }

        if (direction.Z < 0)
        {
            step.Z = -1;
            sideDistance.Z = (Position.Z- mapPosition.Z) * deltaDistance.Z;
        }
        else
        {
            step.Z = 1;
            sideDistance.Z = (mapPosition.Z - Position.Z + 1) * deltaDistance.Z;
        }

        float distance = 0;
        Vector3f normal = new Vector3f(0, 0, 0);

        while (true)
        {
            float minSideDistance = MathF.Min(MathF.Min(sideDistance.X, sideDistance.Y), sideDistance.Z);

            if(minSideDistance == sideDistance.X)
            {
                distance = sideDistance.X;
                sideDistance.X += deltaDistance.X;
                mapPosition.X += step.X;

                normal = new Vector3f(-1, 0, 0) * step.X;
            }
            else if(minSideDistance == sideDistance.Y)
            {
                distance = sideDistance.Y;
                sideDistance.Y += deltaDistance.Y;
                mapPosition.Y += step.Y;

                normal = new Vector3f(0, -1, 0) * step.Y;
            }
            else
            {
                distance = sideDistance.Z;
                sideDistance.Z += deltaDistance.Z;
                mapPosition.Z += step.Z;

                normal = new Vector3f(0, 0, -1) * step.Z;
            }

            if(distance > reachDistance)
                return null;

            Tile tile = map.GetTile(mapPosition);
            if (tile.HasWall)
            {
                Vector3f rayPosition = Position + direction * distance;  
                return new HitData(rayPosition, normal, distance, tile.TextureId, tile.IsMirror);
            }
        }
    }
}

struct HitData
{
    public Vector3f HitPosition;
    public Vector3f Normal;
    public float Distance;
    public int TextureId;
    public bool IsMirror;

    public HitData(Vector3f hitPosition, Vector3f normal, float distance, int textureId, bool isMirror)
    {
        (HitPosition, Normal, Distance, TextureId, IsMirror) = (hitPosition, normal, distance, textureId, isMirror);
    }
}
