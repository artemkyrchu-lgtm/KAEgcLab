// Varianta A: o scenă de noapte
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc.Teme;

public class NightScene : Scene
{
    private const string ToggleLamps = "aprinde / stinge felinarele pe rând (Tween)";
    private const string ToggleFlashlight = "aprinde / stinge lanterna camerei (Tween)";
    private const string ToggleWindows = "comută luminile din ferestre (emisie)";

    private Material _matteMat = null!;
    private Material _goldMat = null!;
    private Material _windowMat = null!;

    private readonly SceneObject[] _bulbs = new SceneObject[4];
    private readonly Tween[] _lampTweens = new Tween[4];
    private Tween _flashlightTween = null!;

    private bool _lampsOn = true;
    private bool _flashlightOn = true;
    private bool _windowsOn = true;
    private float _elapsed;

    private readonly Vector3[] _lampPositions =
    {
        new(-4.2f, 0f,  1.8f),
        new(-3.4f, 0f, -2.6f),
        new( 3.4f, 0f, -2.6f),
        new( 4.2f, 0f,  1.8f)
    };
    private const float LampHeight = 2.6f;

    public override string Name => "Varianta A: Scena de Noapte";

    public override string Status =>
        $"Felinare[1]: {(_lampsOn ? "ON" : "OFF")} | Lanterna[2]: {(_flashlightOn ? "ON" : "OFF")} | Ferestre[3]: {(_windowsOn ? "ON" : "OFF")}";

    public override IEnumerable<string> ActionNames =>
    [
        ToggleLamps,
        ToggleFlashlight,
        ToggleWindows
    ];

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 4.8f, 10.0f);
        CameraTarget = new Vector3(0.0f, 1.2f, -1.5f);

        input.Bind(ToggleLamps, Keys.D1);
        input.Bind(ToggleFlashlight, Keys.D2);
        input.Bind(ToggleWindows, Keys.D3);

        Mesh groundMesh = AddMesh(Shapes.HeightField(24f, 32, (_, _) => 0f));
        Mesh cubeMesh = AddMesh(Shapes.Cube());
        Mesh cylinderMesh = AddMesh(Shapes.Cylinder(1f, 1f, 20));
        Mesh sphereMesh = AddMesh(Shapes.Sphere(1f, 24, 16));
        Mesh torusMesh = AddMesh(Shapes.Torus(0.85f, 0.28f, 32, 20));

        _matteMat = AddMaterial("Piatra / Tencuiala", "noaptea.vert", "noaptea.frag")
            .Param("uMoonIntensity", 0.0f, 1.0f, 0.25f)
            .Param("uFlashlightAngle", 8.0f, 40.0f, 18.0f)
            .Param("uLampPower", 0.5f, 5.0f, 2.4f);
        _goldMat = AddMaterial("Bronz / Aur statuie", "noaptea.vert", "noaptea.frag");
        _windowMat = AddMaterial("Ferestre luminate", "noaptea.vert", "noaptea.frag");

        ConfigureMaterial(_matteMat, new Vector3(0.22f), 16f, Vector3.Zero);
        ConfigureMaterial(_goldMat, new Vector3(1.0f, 0.85f, 0.45f), 64f, Vector3.Zero);
        ConfigureMaterial(_windowMat, new Vector3(0.5f), 32f, new Vector3(0.95f, 0.78f, 0.35f));

        var ground = AddObject("Pavaj", groundMesh, _matteMat);
        ground.Tint = new Color4(0.32f, 0.32f, 0.36f, 1.0f);

        var pedestal = AddObject("Soclu", cubeMesh, _matteMat);
        pedestal.Transform.Position = new Vector3(0f, 0.45f, -1.2f);
        pedestal.Transform.Scale = new Vector3(1.35f, 0.9f, 1.35f);
        pedestal.Tint = new Color4(0.55f, 0.55f, 0.58f, 1.0f);

        var statue = AddObject("Statuie", torusMesh, _goldMat);
        statue.Transform.Position = new Vector3(0f, 2.05f, -1.2f);
        statue.Transform.Rotation = new Vector3(90f, 0f, 0f);
        statue.Tint = new Color4(0.92f, 0.68f, 0.22f, 1.0f);
        statue.Spin = new Vector3(0f, 25f, 0f);

        var buildings = new[]
        {
            (pos: new Vector3(-5.4f, 1.1f, -5.6f), scale: new Vector3(2.0f, 2.2f, 2.0f), col: new Color4(0.80f, 0.62f, 0.50f, 1f), roof: new Color4(0.45f, 0.16f, 0.12f, 1f), cols: 2, rows: 2, chimney: true),
            (pos: new Vector3(-2.0f, 2.4f, -6.6f), scale: new Vector3(2.2f, 4.8f, 2.2f), col: new Color4(0.55f, 0.60f, 0.72f, 1f), roof: new Color4(0.20f, 0.22f, 0.28f, 1f), cols: 2, rows: 4, chimney: false),
            (pos: new Vector3( 1.9f, 1.7f, -5.9f), scale: new Vector3(2.8f, 3.4f, 2.4f), col: new Color4(0.86f, 0.82f, 0.62f, 1f), roof: new Color4(0.30f, 0.30f, 0.34f, 1f), cols: 3, rows: 3, chimney: false),
            (pos: new Vector3( 5.5f, 1.3f, -5.4f), scale: new Vector3(2.2f, 2.6f, 2.6f), col: new Color4(0.58f, 0.74f, 0.58f, 1f), roof: new Color4(0.38f, 0.22f, 0.12f, 1f), cols: 2, rows: 2, chimney: true)
        };

        for (int b = 0; b < buildings.Length; b++)
        {
            var (pos, scale, col, roofCol, cols, rows, chimney) = buildings[b];

            var house = AddObject($"Cladire_{b}", cubeMesh, _matteMat);
            house.Transform.Position = pos;
            house.Transform.Scale = scale;
            house.Tint = col;

            var roof = AddObject($"Acoperis_{b}", cubeMesh, _matteMat);
            roof.Transform.Position = pos + new Vector3(0f, scale.Y * 0.5f + 0.14f, 0f);
            roof.Transform.Scale = new Vector3(scale.X + 0.35f, 0.28f, scale.Z + 0.35f);
            roof.Tint = roofCol;

            var cornice = AddObject($"Brau_{b}", cubeMesh, _matteMat);
            cornice.Transform.Position = pos + new Vector3(0f, scale.Y * 0.5f - 0.12f, 0f);
            cornice.Transform.Scale = new Vector3(scale.X + 0.12f, 0.1f, scale.Z + 0.12f);
            cornice.Tint = new Color4(col.R * 0.7f, col.G * 0.7f, col.B * 0.7f, 1f);

            var door = AddObject($"Usa_{b}", cubeMesh, _matteMat);
            door.Transform.Position = new Vector3(pos.X, pos.Y - scale.Y * 0.5f + 0.4f, pos.Z + scale.Z * 0.5f + 0.02f);
            door.Transform.Scale = new Vector3(0.5f, 0.8f, 0.05f);
            door.Tint = new Color4(0.28f, 0.17f, 0.09f, 1f);

            if (chimney)
            {
                var stack = AddObject($"Cos_{b}", cubeMesh, _matteMat);
                stack.Transform.Position = pos + new Vector3(scale.X * 0.3f, scale.Y * 0.5f + 0.5f, -scale.Z * 0.15f);
                stack.Transform.Scale = new Vector3(0.28f, 0.7f, 0.28f);
                stack.Tint = new Color4(0.36f, 0.22f, 0.18f, 1f);
            }

            AddWindows(cubeMesh, pos, scale, b, cols, rows);
        }

        Vector3[] trees = { new(-6.2f, 0f, 1.2f), new(-4.8f, 0f, 3.8f), new(5.8f, 0f, 2.2f) };
        for (int t = 0; t < trees.Length; t++)
        {
            var trunk = AddObject($"Trunchi_{t}", cylinderMesh, _matteMat);
            trunk.Transform.Position = trees[t] + new Vector3(0f, 0.65f, 0f);
            trunk.Transform.Scale = new Vector3(0.22f, 1.3f, 0.22f);
            trunk.Tint = new Color4(0.26f, 0.16f, 0.08f, 1f);

            var crown = AddObject($"Coroana_{t}", sphereMesh, _matteMat);
            crown.Transform.Position = trees[t] + new Vector3(0f, 2.15f, 0f);
            crown.Transform.Scale = new Vector3(1.05f, 1.25f, 1.05f);
            crown.Tint = new Color4(0.10f, 0.32f, 0.14f, 1f);
        }

        for (int i = 0; i < 4; i++)
        {
            var pole = AddObject($"Stalp_{i}", cylinderMesh, _matteMat);
            pole.Transform.Position = _lampPositions[i] + new Vector3(0f, LampHeight * 0.5f, 0f);
            pole.Transform.Scale = new Vector3(0.08f, LampHeight, 0.08f);
            pole.Tint = new Color4(0.12f, 0.12f, 0.14f, 1f);

            var bulb = AddObject($"Bec_{i}", sphereMesh, Basic);
            bulb.Transform.Position = _lampPositions[i] + new Vector3(0f, LampHeight + 0.08f, 0f);
            bulb.Transform.Scale = new Vector3(0.18f);
            bulb.ShowNormals = false;
            _bulbs[i] = bulb;

            _lampTweens[i] = Tween.Float(1.0f, 1.0f, 0.001f, Easing.EaseInOut);
        }

        _flashlightTween = Tween.Float(1.0f, 1.0f, 0.001f, Easing.EaseInOut);
        SyncLightUniforms();
    }

    private void AddWindows(Mesh cubeMesh, Vector3 bPos, Vector3 bScale, int buildingIdx, int cols, int rows)
    {
        float frontZ = bPos.Z + bScale.Z * 0.5f + 0.02f;
        float stepX = bScale.X * 0.7f / cols;
        float stepY = bScale.Y * 0.55f / rows;
        float winW = MathF.Min(0.36f, stepX * 0.65f);

        for (int ix = 0; ix < cols; ix++)
        {
            for (int iy = 0; iy < rows; iy++)
            {
                float ox = (ix - (cols - 1) / 2f) * stepX;
                float oy = ((rows - 1) / 2f - iy) * stepY + bScale.Y * 0.14f;

                var win = AddObject($"Fereastra_{buildingIdx}_{ix}_{iy}", cubeMesh, _windowMat);
                win.Transform.Position = new Vector3(bPos.X + ox, bPos.Y + oy, frontZ);
                win.Transform.Scale = new Vector3(winW, 0.46f, 0.04f);
                win.Tint = new Color4(0.95f, 0.78f, 0.35f, 1f);
            }
        }
    }

    private static void ConfigureMaterial(Material mat, Vector3 specColor, float shininess, Vector3 emissive)
    {
        mat.Uniforms.Set("uSpecularColor", specColor);
        mat.Uniforms.Set("uShininess", shininess);
        mat.Uniforms.Set("uAmbientStrength", 0.14f);
        mat.Uniforms.Set("uEmissiveColor", emissive);
        mat.Uniforms.Set("uUnlit", 0);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);
        _elapsed += dt;

        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;
            float target = _lampsOn ? 1.0f : 0.0f;
            for (int i = 0; i < 4; i++)
            {
                _lampTweens[i].GoTo(target, 0.5f + i * 0.35f);
            }
            ConsolePanel.PrintMessage($"felinare: {(_lampsOn ? "aprinse" : "stinse")}");
        }

        if (input.WasPressed(ToggleFlashlight))
        {
            _flashlightOn = !_flashlightOn;
            _flashlightTween.GoTo(_flashlightOn ? 1.0f : 0.0f, 0.35f);
            ConsolePanel.PrintMessage($"lanterna: {(_flashlightOn ? "pornită" : "oprită")}");
        }

        if (input.WasPressed(ToggleWindows))
        {
            _windowsOn = !_windowsOn;
            ConsolePanel.PrintMessage($"ferestre: {(_windowsOn ? "aprinse" : "stinse")}");
        }

        for (int i = 0; i < 4; i++)
        {
            _lampTweens[i].Update(dt);
        }
        _flashlightTween.Update(dt);

        SyncLightUniforms();
    }

    private float GetLampRelativeIntensity(int i)
    {
        float baseVal = _lampTweens[i].Scalar;
        if (baseVal <= 0.001f) return 0f;

        float flicker = 1.0f + 0.06f * MathF.Sin(_elapsed * (3.1f + i * 1.37f) + i)
                             + 0.03f * MathF.Cos(_elapsed * (7.3f + i * 2.11f));
        return baseVal * flicker;
    }

    private void SyncLightUniforms()
    {
        Vector3 moonDir = Vector3.Normalize(new Vector3(-0.45f, -1.0f, -0.35f));
        Vector3 moonColor = new(0.45f, 0.60f, 0.95f);
        Vector3 lampColor = new(1.0f, 0.76f, 0.35f);

        float moonIntensity = _matteMat.Uniforms.Get<float>("uMoonIntensity");
        float flashlightAngleDeg = _matteMat.Uniforms.Get<float>("uFlashlightAngle");
        float lampPower = _matteMat.Uniforms.Get<float>("uLampPower");

        Vector3 spotPos = Camera?.Position ?? CameraPosition;
        Vector3 spotTarget = Camera?.Target ?? CameraTarget;
        Vector3 toTarget = spotTarget - spotPos;
        Vector3 spotDir = toTarget.LengthSquared > 1e-6f ? Vector3.Normalize(toTarget) : -Vector3.UnitZ;

        foreach (Material mat in new[] { _matteMat, _goldMat, _windowMat })
        {
            mat.Uniforms.Set("uMoonDir", moonDir);
            mat.Uniforms.Set("uMoonColor", moonColor);
            mat.Uniforms.Set("uMoonIntensity", moonIntensity);

            mat.Uniforms.Set("uLampColor", lampColor);
            mat.Uniforms.Set("uLampPower", lampPower);
            for (int i = 0; i < 4; i++)
            {
                Vector3 bulbPos = _lampPositions[i] + new Vector3(0f, LampHeight + 0.08f, 0f);
                mat.Uniforms.Set($"uLampPos[{i}]", bulbPos);
                mat.Uniforms.Set($"uLampIntensity[{i}]", GetLampRelativeIntensity(i));
            }

            mat.Uniforms.Set("uSpotPos", spotPos);
            mat.Uniforms.Set("uSpotDir", spotDir);
            mat.Uniforms.Set("uSpotColor", new Vector3(1.0f, 0.97f, 0.90f));
            mat.Uniforms.Set("uSpotIntensity", _flashlightTween.Scalar * 2.2f);
            mat.Uniforms.Set("uFlashlightAngle", flashlightAngleDeg);
        }

        _windowMat.Uniforms.Set("uEmissiveColor", _windowsOn ? new Vector3(0.95f, 0.78f, 0.35f) : Vector3.Zero);

        for (int i = 0; i < 4; i++)
        {
            float glow = Math.Clamp(GetLampRelativeIntensity(i), 0f, 1.2f);
            Vector3 c = Vector3.Lerp(new Vector3(0.18f, 0.16f, 0.14f), new Vector3(1.0f, 0.88f, 0.45f), glow);
            _bulbs[i].Tint = new Color4(c.X, c.Y, c.Z, 1.0f);
        }
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
    }

    public override IEnumerable<string> Describe()
    {
        float moonIntensity = _matteMat.Uniforms.Get<float>("uMoonIntensity");
        float flashlightAngleDeg = _matteMat.Uniforms.Get<float>("uFlashlightAngle");
        float lampPower = _matteMat.Uniforms.Get<float>("uLampPower");

        yield return $"Obiecte        : {Objects.Count}   materiale: {Materials.Count}";
        yield return $"Luna           : intensitate {moonIntensity:0.00} (direcțională, albăstruie)";
        yield return $"Felinare [1]   : {(_lampsOn ? "aprinse" : "stinse")} (4 lumini punctiforme, putere {lampPower:0.00})";
        yield return $"Lanterna [2]   : {(_flashlightOn ? "pornită" : "oprită")} (spot pe cameră, unghi {flashlightAngleDeg:0.0} deg)";
    }
}