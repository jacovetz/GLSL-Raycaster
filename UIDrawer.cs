using SFML.Graphics;
using SFML.System;

class UIDrawer
{
    RenderWindow _window;

    public UIDrawer(RenderWindow window)
    {
        _window = window;
    }

    private void Crosshair()
    {
        float crosshairSize = 3f;

        CircleShape crosshair = new CircleShape(crosshairSize);
        crosshair.Position = (Vector2f)_window.Size / 2;

        _window.Draw(crosshair);
    }

    public void DrawAll()
    {
        Crosshair();
    }
}