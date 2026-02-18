using System.Numerics;
using SFML.System;

class BoxCollider
{
    Vector3f _size;
    private float _checkFloorDistance = 0.01f;
    
    public BoxCollider(Vector3f size)
    {
        _size = size; 
    }

    public bool IsGrounded(Vector3f position, Map map)
    {
        for(int x = -1; x <= 1; x++)
            for(int z = -1; z <= 1; z++)
                if(map.GetTile(position + new Vector3f(x * _size.X / 2, -_size.Y / 2 - _checkFloorDistance, z * _size.Z / 2)).HasCollision)
                    return true;

        return false;
    }

    private bool GetCollisionInPosition(Vector3f position, Vector3 side, Map map)
    {
        Vector3f shiftPos = new Vector3f(
            _size.X * side.X,
            _size.Y * side.Y,
            _size.Z * side.Z
        ) / 2;
        return map.GetTile(position + shiftPos).HasCollision;
    }    
    public bool HasCollision(Vector3f position, Map map)
    {
        for(int x = -1; x <= 1; x++)
            for(int y = -1; y <= 1; y++)
                for(int z = -1; z <= 1; z++)
                    if(GetCollisionInPosition(position, new Vector3(x, y, z), map))
                        return true;
        
        return false;
    }
}