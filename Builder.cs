using SFML.Graphics;
using SFML.System;
using SFML.Window;

class Builder
{
    private Tile _buildTile;
    private Camera _camera;
    private Map _map;

    public Builder(RenderWindow window, Camera camera, Map map, Tile tile)
    {
        _buildTile = tile;
        _camera = camera;
        _map = map;

        window.MouseButtonPressed += (sender, e) =>
        {
            if(e.Button == Mouse.Button.Left)
            {
                DeleteTile();
            }
            if(e.Button == Mouse.Button.Right)
            {
                BuildTile();
            }
            if(e.Button == Mouse.Button.Middle)
            {
                SetTileBrush();
            }
        };
    }

    private void BuildTile()
    {
        HitData? cameraHitNullable = _camera.GetHitInLook(_map);

        if(cameraHitNullable != null)
        {
            HitData cameraHit = (HitData) cameraHitNullable;
            Vector3f tilePos = cameraHit.HitPosition + cameraHit.Normal / 2;

            _map.SetTile(tilePos, _buildTile);
        }
    }
    private void DeleteTile()
    {
        HitData? cameraHitNullable = _camera.GetHitInLook(_map);

        if(cameraHitNullable != null)
        {
            HitData cameraHit = (HitData) cameraHitNullable;
            Vector3f tilePos = cameraHit.HitPosition - cameraHit.Normal / 2;

            _map.DeleteTile(tilePos);
        }
    }
    private void SetTileBrush()
    {
        HitData? cameraHitNullable = _camera.GetHitInLook(_map);

        if(cameraHitNullable != null)
        {
            HitData cameraHit = (HitData) cameraHitNullable;
            _buildTile = new Tile(true, true, cameraHit.TextureId, cameraHit.IsMirror);
        }
    }
}