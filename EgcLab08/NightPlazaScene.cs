
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightPlazaScene : Scene
{
    public override string Name => "Piațetă nocturnă";

    private const string ToggleLamps = "felinare: aprindere/stingere";

    private Material _nightMaterial = null!;

    private readonly Tween[] _lampTweens = new Tween[4];
    private readonly SceneObject[] _bulbs = new SceneObject[4];

    private readonly Vector3[] _lampPositions =
    {
        new(-5.0f, 3.2f, -4.0f),
        new( 5.0f, 3.2f, -4.0f),
        new(-5.0f, 3.2f,  4.0f),
        new( 5.0f, 3.2f,  4.0f)
    };

    private bool _lampsOn = true;

    public override string Status =>
        $"Felinare: {(_lampsOn ? "aprinse" : "stinse")} | F = aprindere/stingere";

    public override IEnumerable<string> ActionNames =>
        new[] { ToggleLamps };

    protected override void Load(Input input)
    {
        // Camera inițială a scenei.
        CameraPosition = new Vector3(0.0f, 7.0f, 14.0f);
        CameraTarget = new Vector3(0.0f, 1.0f, 0.0f);

        // Tasta scenei.
        input.Bind(ToggleLamps, Keys.F);

        // Shaderul special al scenei nocturne.
        _nightMaterial = AddMaterial(
            "Phong nocturn",
            "night.vert",
            "night.frag"
        );

        // Parametri reglabili cu sistemul comun de săgeți.
        _nightMaterial
            .Param("uMoonStrength", 0.0f, 2.0f, 0.45f)
            .Param("uSpotAngle", 5.0f, 40.0f, 18.0f);

        // Materialele și luminile.
        _nightMaterial.Uniforms.Set(
            "uAmbient",
            new Vector3(0.035f, 0.045f, 0.09f)
        );

        _nightMaterial.Uniforms.Set(
            "uMoonDir",
            new Vector3(0.3f, -1.0f, 0.2f).Normalized()
        );

        _nightMaterial.Uniforms.Set(
            "uMoonColor",
            new Vector3(0.45f, 0.55f, 0.9f)
        );

        _nightMaterial.Uniforms.Set(
            "uLampColor",
            new Vector3(1.0f, 0.65f, 0.28f)
        );

        _nightMaterial.Uniforms.Set(
            "uSpotPower",
            1.0f
        );

        _nightMaterial.Uniforms.Set(
            "uKs",
            0.45f
        );

        _nightMaterial.Uniforms.Set(
            "uShininess",
            48.0f
        );

        // Geometrie comună: cubul este reutilizat de mai multe obiecte.
        Mesh cube = AddMesh(Shapes.Cube());

        // Piațeta.
        AddBox(
            "Platformă",
            cube,
            _nightMaterial,
            new Vector3(0.0f, -0.25f, 0.0f),
            new Vector3(16.0f, 0.5f, 13.0f),
            new Color4(0.30f, 0.34f, 0.42f, 1.0f)
        );

        // Clădirea din fundal.
        AddBox(
            "Clădire",
            cube,
            _nightMaterial,
            new Vector3(0.0f, 2.0f, -7.0f),
            new Vector3(12.0f, 4.0f, 1.0f),
            new Color4(0.28f, 0.30f, 0.38f, 1.0f)
        );

        // Acoperiș.
        AddBox(
            "Acoperiș",
            cube,
            _nightMaterial,
            new Vector3(0.0f, 4.2f, -7.0f),
            new Vector3(13.0f, 0.4f, 1.5f),
            new Color4(0.16f, 0.18f, 0.25f, 1.0f)
        );

        // Câteva ferestre luminoase.
        Material windows = new Material(
            "Ferestre",
            Shaders.Get("basic.vert", "basic.frag")
        );

        Materials.Add(windows);

        for (int i = 0; i < 5; i++)
        {
            AddBox(
                $"Fereastră {i + 1}",
                cube,
                windows,
                new Vector3(-4.5f + i * 2.25f, 2.2f, -6.43f),
                new Vector3(0.9f, 1.2f, 0.08f),
                new Color4(1.4f, 0.85f, 0.32f, 1.0f)
            );
        }

        // Cele patru felinare.
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = _lampPositions[i];

            // Stâlp.
            AddBox(
                $"Stâlp felinar {i + 1}",
                cube,
                _nightMaterial,
                new Vector3(p.X, 1.5f, p.Z),
                new Vector3(0.18f, 3.0f, 0.18f),
                new Color4(0.20f, 0.22f, 0.28f, 1.0f)
            );

            // Corpul felinarului.
            AddBox(
                $"Corp felinar {i + 1}",
                cube,
                _nightMaterial,
                p,
                new Vector3(0.65f, 0.35f, 0.65f),
                new Color4(0.35f, 0.30f, 0.22f, 1.0f)
            );

            // Bec vizibil, desenat fără iluminarea scenei.
            _bulbs[i] = AddBox(
                $"Bec {i + 1}",
                cube,
                Basic,
                p + new Vector3(0.0f, -0.05f, 0.0f),
                new Vector3(0.35f, 0.20f, 0.35f),
                new Color4(1.5f, 1.0f, 0.35f, 1.0f)
            );

            // Tween pentru intensitatea fiecărui felinar.
            _lampTweens[i] = Tween.Float(
                1.0f,
                1.0f,
                1.5f,
                Easing.EaseInOut
            );

            _nightMaterial.Uniforms.Set(
                $"uLampPos[{i}]",
                p
            );

            _nightMaterial.Uniforms.Set(
                $"uLampPower[{i}]",
                1.0f
            );
        }

        // Poziția și direcția spotului se actualizează în Update.
        _nightMaterial.Uniforms.Set(
            "uSpotPos",
            CameraPosition
        );

        _nightMaterial.Uniforms.Set(
            "uSpotDir",
            (CameraTarget - CameraPosition).Normalized()
        );

        // Desenarea normalelor este activată pentru obiectele geometrice.
        foreach (SceneObject obj in Objects)
        {
            obj.ShowNormals = false;
        }
    }

    private SceneObject AddBox(
        string name,
        Mesh mesh,
        Material material,
        Vector3 position,
        Vector3 scale,
        Color4 tint)
    {
        SceneObject obj = AddObject(name, mesh, material);

        obj.Transform.Position = position;
        obj.Transform.Scale = scale;
        obj.Tint = tint;

        return obj;
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        // Aprinderea/stingerea tuturor felinarelor.
        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;

            float target = _lampsOn ? 1.0f : 0.0f;

            foreach (Tween tween in _lampTweens)
            {
                tween.GoTo(target, 1.5f);
            }
        }

        // Actualizarea animațiilor cu timpul de joc.
        for (int i = 0; i < 4; i++)
        {
            _lampTweens[i].Update(dt);

            float power = _lampTweens[i].Scalar;

            _nightMaterial.Uniforms.Set(
                $"uLampPower[{i}]",
                power
            );

            // Becul vizibil își schimbă intensitatea odată cu lumina.
            _bulbs[i].Tint = new Color4(
                1.5f * power,
                1.0f * power,
                0.35f * power,
                1.0f
            );
        }

        // Spotlight-ul urmărește camera.
        Vector3 direction = Camera.Target - Camera.Position;

        if (direction.LengthSquared > 0.0001f)
        {
            direction.Normalize();
        }
        else
        {
            direction = -Vector3.UnitZ;
        }

        _nightMaterial.Uniforms.Set(
            "uSpotPos",
            Camera.Position
        );

        _nightMaterial.Uniforms.Set(
            "uSpotDir",
            direction
        );
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe())
        {
            yield return line;
        }

        yield return "Scena          : Piațetă nocturnă";
        yield return $"Felinare       : {(_lampsOn ? "aprinse" : "stinse")}";
        yield return "Iluminare      : lună + 4 punctuale + spotlight";
        yield return "Animație       : Tween / timpul jocului";
        yield return "Reglaje        : uMoonStrength, uSpotAngle";
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        base.SetFrameUniforms(frame);
    }
}
