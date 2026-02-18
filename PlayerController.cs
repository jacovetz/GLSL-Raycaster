using System.Reflection.Metadata;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

class PlayerController
{
    private RigidbodyObject _player;
    private Camera _camera;

    private float _sensivity;
    private float _moveSpeed;
    private float _jumpForce;

    private RenderWindow _window;

    private bool _mouseLocked;

    public PlayerController(Camera camera, RigidbodyObject player, RenderWindow window, float moveSpeed, float sensivity, float jumpForce)
    {
        _camera = camera;
        _player = player;

        _moveSpeed = moveSpeed;
        _sensivity = sensivity;
        _jumpForce = jumpForce;

        _window = window;

        _window.KeyPressed += (sender, e) =>
        {
            if(e.Code == Keyboard.Key.Escape)
            {
                ToggleMouseLock();
            }
        };

        ToggleMouseLock();
    }

    private void Move(Vector2f input)
    {
        Vector3f forward = new Vector3f(
            MathF.Sin(_camera.Yaw),
            0f,
            MathF.Cos(_camera.Yaw)
        ) * input.Y;

        Vector3f right = new Vector3f(
            MathF.Sin(_camera.Yaw + MathF.PI / 2),
            0f,
            MathF.Cos(_camera.Yaw + MathF.PI / 2)
        ) * input.X;
        
        _player.Move((forward + right ).Normalized() * _moveSpeed);
    }
    private void Rotate(Vector2i input)
    {
        _camera.Yaw += input.X * _sensivity;
        _camera.Pitch += input.Y * _sensivity;

        _camera.Pitch = MathF.Max(MathF.Min(_camera.Pitch, MathF.PI / 2), MathF.PI / -2);
    }
    private void TryJump()
    {
        if(_player.IsGrounded)
            _player.AddYForce(_jumpForce);
    }


    private void ToggleMouseLock()
    {
        Mouse.SetPosition((Vector2i)_window.Size / 2, _window);

        _mouseLocked = !_mouseLocked;

        _window.SetMouseCursorVisible(!_mouseLocked);

    }

    public void ReadInput()
    {
        Vector2f moveInput = new Vector2f(0, 0);

        if (_mouseLocked)
        {
            Vector2i mouseDelta = Mouse.GetPosition(_window) - (Vector2i)_window.Size / 2;
            Mouse.SetPosition((Vector2i)_window.Size / 2, _window);
            Rotate(mouseDelta);
        }

        if(Keyboard.IsKeyPressed(Keyboard.Key.W)) moveInput.Y = 1;
        else if(Keyboard.IsKeyPressed(Keyboard.Key.S)) moveInput.Y = -1;

        if(Keyboard.IsKeyPressed(Keyboard.Key.D)) moveInput.X = 1;
        else if(Keyboard.IsKeyPressed(Keyboard.Key.A)) moveInput.X = -1;

        if(Keyboard.IsKeyPressed(Keyboard.Key.Space)) TryJump();

        if(moveInput != new Vector2f(0, 0))
            Move(moveInput);
    }
}