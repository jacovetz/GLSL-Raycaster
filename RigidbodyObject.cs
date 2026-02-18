using SFML.System;

class RigidbodyObject
{
    private BoxCollider _collider;
    private Vector3f _position;
    private Map _map;

    private float _gravity = 0.01f;
    private float _stepDeGravitySize = 0.02f;
    private float _velocityY;

    public Vector3f Position => _position;
    public bool IsGrounded => _collider.IsGrounded(_position, _map);

    public RigidbodyObject(BoxCollider collider, Map map, Vector3f position)
    {
        _position = position;
        _collider = collider;
        _map = map;
    }

    public void Move(Vector3f shift)
    {
        _position.X += shift.X;

        if(_collider.HasCollision(_position, _map))
            _position.X -= shift.X;

        _position.Z += shift.Z;

        if(_collider.HasCollision(_position, _map))
            _position.Z -= shift.Z;
    }

    public void AddYForce(float force)
    {
        _velocityY = force;
    }

    public void Update()
    {
        if(IsGrounded && _velocityY < 0)
            _velocityY = 0;

        _position.Y += _velocityY;

        if(_collider.HasCollision(_position, _map))
        {
            float direction = _velocityY > 0 ? 1 : -1;

            while (_collider.HasCollision(_position, _map))
            {
                _position.Y += _stepDeGravitySize * -direction;
            }

            _velocityY = 0;
        }
        _velocityY -= _gravity;
    }
}