using System.Numerics;
using System.Text;
using Content.Client.Resources;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Shared.Enums;
using Robust.Shared.Maths;
using Robust.Shared.Timing;

namespace Content.Client._Lust.NukeOps;

public sealed partial class NukeopsSpawnCutsceneOverlay : Overlay
{
    private const float Duration = 12.618f;
    private const float IntroDuration = 1.35f;
    private const float LetterboxDuration = 1.1f;
    private const float CharacterDuration = 1.45f;
    private const float FinalFrontDuration = 1.35f;
    private const float TextRevealDuration = 8f;

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IResourceCache _resourceCache = default!;
    [Dependency] private IUserInterfaceManager _userInterface = default!;
    [Dependency] private IEntityManager _entity = default!;

    private readonly Font _font;
    private readonly Font _fontBold;
    private readonly SpriteSystem _spriteSystem;
    private readonly Texture _shadowTexture;
    private readonly NetEntity _operative;
    private readonly string _roleLabel;
    private readonly string _roleName;
    private readonly string _operationName;
    private readonly string _title;
    private readonly string _message;
    private readonly TimeSpan _startTime;
    private EntityUid? _displayEntity;

    public override OverlaySpace Space => OverlaySpace.ScreenSpace;

    public TimeSpan EndTime => _startTime + TimeSpan.FromSeconds(Duration);

    public NukeopsSpawnCutsceneOverlay(
        NetEntity operative,
        string roleLabel,
        string roleName,
        string operationName,
        string title,
        string message,
        TimeSpan startTime)
    {
        IoCManager.InjectDependencies(this);

        _operative = operative;
        _roleLabel = roleLabel;
        _roleName = roleName;
        _operationName = operationName;
        _title = title;
        _message = message;
        _startTime = startTime;
        _font = _resourceCache.GetFont("/Fonts/RobotoMono/RobotoMono-Regular.ttf", size: 10);
        _fontBold = _resourceCache.GetFont("/Fonts/RobotoMono/RobotoMono-Bold.ttf", size: 10);
        _spriteSystem = _entity.System<SpriteSystem>();
        _shadowTexture = _resourceCache.GetTexture("/Textures/Effects/HeatBlur/soft_circle.png");
        _displayEntity = CreateDisplayEntity();
        ZIndex = 300;
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        return _timing.RealTime < EndTime;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        var elapsed = (float)(_timing.RealTime - _startTime).TotalSeconds;
        var intro = EaseOutCubic(Math.Clamp(elapsed / IntroDuration, 0f, 1f));
        var fadeOut = Math.Clamp((Duration - elapsed) / 0.45f, 0f, 1f);
        var alpha = intro * fadeOut;
        var uiScale = _userInterface.RootControl.UIScale;
        var bounds = args.ViewportBounds;
        var handle = args.ScreenHandle;

        DrawBackground(handle, bounds, elapsed, alpha, uiScale);
        DrawIntroFlash(handle, bounds, elapsed, uiScale);
        DrawLetterbox(handle, bounds, elapsed, alpha, uiScale);
        DrawConsoleLabels(handle, bounds, elapsed, alpha, uiScale);
        DrawBriefing(handle, bounds, elapsed, alpha, uiScale);
        DrawOperative(handle, bounds, elapsed, alpha, uiScale);
        DrawProgress(handle, bounds, elapsed, alpha, uiScale);
    }

    private void DrawBackground(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float alpha,
        float uiScale)
    {
        handle.DrawRect(bounds, Color.Black);

        var vignetteWidth = bounds.Width * 0.025f;
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Left, bounds.Top, vignetteWidth, bounds.Height),
            Color.Red.WithAlpha(alpha * 0.08f));
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Right - vignetteWidth, bounds.Top, vignetteWidth, bounds.Height),
            Color.Red.WithAlpha(alpha * 0.08f));

        var lineSpacing = Math.Max(5f, 7f * uiScale);
        for (var y = bounds.Top; y < bounds.Bottom; y += lineSpacing)
        {
            handle.DrawRect(
                UIBox2.FromDimensions(bounds.Left, y, bounds.Width, Math.Max(1f, uiScale * 0.28f)),
                Color.Red.WithAlpha(alpha * 0.025f));
        }

        var grainAlpha = alpha * 0.035f;
        for (var i = 0; i < 18; i++)
        {
            var grainY = bounds.Top + bounds.Height * ((i * 0.117f + elapsed * 0.07f) % 1f);
            var grainX = bounds.Left + bounds.Width * ((i * 0.371f + elapsed * 0.02f) % 1f);
            handle.DrawRect(
                UIBox2.FromDimensions(grainX, grainY, bounds.Width * 0.018f, Math.Max(1f, uiScale)),
                Color.Red.WithAlpha(grainAlpha));
        }

        var beamY = bounds.Top + bounds.Height * ((elapsed * 0.17f) % 1f);
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Left, beamY, bounds.Width, Math.Max(2f, uiScale)),
            Color.Red.WithAlpha(alpha * 0.34f));

        var glitchOffset = MathF.Sin(elapsed * 17f) * bounds.Width * 0.018f;
        var glitchY = bounds.Top + bounds.Height * (0.16f + (elapsed * 0.31f % 0.68f));
        handle.DrawRect(
            UIBox2.FromDimensions(
                bounds.Left + bounds.Width * 0.57f + glitchOffset,
                glitchY,
                bounds.Width * 0.21f,
                Math.Max(1f, uiScale)),
            Color.Red.WithAlpha(alpha * 0.18f));

        var pulse = (MathF.Sin(elapsed * 2.6f) + 1f) * 0.5f;
        handle.DrawRect(
            UIBox2.FromDimensions(
                bounds.Left + bounds.Width * 0.08f,
                bounds.Top + bounds.Height * 0.13f,
                bounds.Width * 0.11f * pulse,
                Math.Max(2f, uiScale)),
            Color.Red.WithAlpha(alpha * 0.35f));
    }

    private void DrawIntroFlash(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float uiScale)
    {
        var flash = MathF.Exp(-elapsed * 4.8f) * (1f - Math.Clamp(elapsed / 0.55f, 0f, 1f));
        handle.DrawRect(bounds, Color.Red.WithAlpha(flash * 0.22f));

        var sweep = EaseOutCubic(Math.Clamp(elapsed / 0.72f, 0f, 1f));
        var sweepWidth = bounds.Width * sweep;
        var sweepPosition = bounds.Left + (bounds.Width - sweepWidth) * 0.5f;
        var centerY = bounds.Top + bounds.Height * 0.5f;
        handle.DrawRect(
            UIBox2.FromDimensions(
                sweepPosition,
                centerY,
                sweepWidth,
                Math.Max(2f, uiScale * 1.5f)),
            Color.Red.WithAlpha((1f - sweep) * 0.55f));
    }

    private void DrawLetterbox(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float alpha,
        float uiScale)
    {
        var barProgress = EaseOutCubic(Math.Clamp(elapsed / LetterboxDuration, 0f, 1f));
        var barHeight = bounds.Height * 0.055f * barProgress;
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Left, bounds.Top, bounds.Width, barHeight),
            Color.Black);
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Left, bounds.Bottom - barHeight, bounds.Width, barHeight),
            Color.Black);

        var lineColor = Color.Red.WithAlpha(alpha * 0.42f);
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Left, bounds.Top + barHeight, bounds.Width, Math.Max(1f, uiScale)),
            lineColor);
        handle.DrawRect(
            UIBox2.FromDimensions(bounds.Left, bounds.Bottom - barHeight, bounds.Width, Math.Max(1f, uiScale)),
            lineColor);

        var markerWidth = bounds.Width * 0.025f;
        var markerPosition = bounds.Left + bounds.Width * ((elapsed * 0.08f) % 1f);
        handle.DrawRect(
            UIBox2.FromDimensions(markerPosition, bounds.Top + barHeight * 0.45f, markerWidth, Math.Max(2f, uiScale)),
            lineColor);
    }

    private void DrawConsoleLabels(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float alpha,
        float uiScale)
    {
        var labelScale = uiScale * 0.68f;
        var labelColor = Color.Red.WithAlpha(alpha * 0.68f);

        handle.DrawString(
            _font,
            new Vector2(bounds.Left + bounds.Width * 0.08f, bounds.Top + bounds.Height * 0.085f),
            Loc.GetString("nukeops-cutscene-system"),
            labelScale,
            labelColor);

        var authText = Loc.GetString("nukeops-cutscene-auth");
        var authDimensions = handle.GetDimensions(_font, authText, labelScale);
        handle.DrawString(
            _font,
            new Vector2(
                bounds.Right - authDimensions.X - bounds.Width * 0.07f,
                bounds.Top + bounds.Height * 0.085f),
            authText,
            labelScale,
            labelColor);

        var roleText = Loc.GetString(
            "antag-cutscene-role",
            ("label", _roleLabel),
            ("role", _roleName));
        var roleScale = uiScale * 1.25f;
        var roleDimensions = handle.GetDimensions(_fontBold, roleText, roleScale);
        handle.DrawString(
            _fontBold,
            new Vector2(
                bounds.Right - roleDimensions.X - bounds.Width * 0.07f,
                bounds.Top + bounds.Height * 0.17f),
            roleText,
            roleScale,
            labelColor);

        var operationText = Loc.GetString("nukeops-cutscene-operation", ("operation", _operationName));
        var operationScale = uiScale * 0.82f;
        var operationDimensions = handle.GetDimensions(_font, operationText, operationScale);
        handle.DrawString(
            _font,
            new Vector2(
                bounds.Right - operationDimensions.X - bounds.Width * 0.07f,
                bounds.Bottom - bounds.Height * 0.09f),
            operationText,
            operationScale,
            labelColor);

        var packet = (int)(elapsed * 6f) % 100;
        var packetText = $"PKT:{packet:D2} // CRC:0x{(packet * 2654435761u) & 0xFFFF:X4}";
        handle.DrawString(
            _font,
            new Vector2(bounds.Left + bounds.Width * 0.08f, bounds.Top + bounds.Height * 0.135f),
            packetText,
            labelScale,
            labelColor);
    }

    private void DrawBriefing(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float alpha,
        float uiScale)
    {
        var textWidth = bounds.Width * 0.58f;
        var titleScale = uiScale * 2.15f;
        var title = WrapText(handle, _fontBold, _title, titleScale, textWidth);
        var visibleTitle = RevealText(title, elapsed / 1.2f * title.Length);
        var titleIntro = EaseOutCubic(Math.Clamp((elapsed - 0.35f) / 0.85f, 0f, 1f));
        var titlePosition = new Vector2(
            bounds.Left + bounds.Width * 0.08f,
            bounds.Top + bounds.Height * 0.22f + (1f - titleIntro) * 22f * uiScale);

        handle.DrawString(
            _fontBold,
            titlePosition,
            visibleTitle,
            titleScale,
            Color.Red.WithAlpha(alpha * titleIntro));

        var messageScale = uiScale * 1.12f;
        var message = WrapText(handle, _font, _message, messageScale, textWidth);
        var messageDimensions = handle.GetDimensions(_font, message, messageScale);
        var availableHeight = bounds.Height * 0.48f;
        if (messageDimensions.Y > availableHeight)
        {
            messageScale *= availableHeight / messageDimensions.Y;
            message = WrapText(handle, _font, _message, messageScale, textWidth);
        }

        var titleDimensions = handle.GetDimensions(_fontBold, title, titleScale);
        var messagePosition = new Vector2(
            bounds.Left + bounds.Width * 0.08f,
            titlePosition.Y + titleDimensions.Y + bounds.Height * 0.035f);
        var visibleMessage = RevealText(
            message,
            MathF.Max(0f, elapsed - 0.35f) / TextRevealDuration * message.Length);

        handle.DrawString(
            _font,
            messagePosition,
            visibleMessage,
            messageScale,
            Color.White.WithAlpha(alpha * 0.96f));

        DrawCursor(handle, messagePosition, visibleMessage, messageScale, elapsed, alpha);
    }

    private void DrawOperative(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float alpha,
        float uiScale)
    {
        if (_displayEntity is not { } displayEntity ||
            !_entity.TryGetComponent(displayEntity, out SpriteComponent? displaySprite))
        {
            _displayEntity = CreateDisplayEntity();
            return;
        }

        var entrance = EaseOutBack(Math.Clamp((elapsed - 0.25f) / CharacterDuration, 0f, 1f));
        var operativeSize = Math.Min(bounds.Height * 0.68f, bounds.Width * 0.32f);
        var targetX = bounds.Right - operativeSize - bounds.Width * 0.07f;
        var operativePosition = new Vector2(
            targetX + (1f - entrance) * bounds.Width * 0.18f,
            bounds.Bottom - operativeSize - bounds.Height * 0.08f);
        var operativeCenter = operativePosition + new Vector2(operativeSize * 0.5f);

        var shadowSize = operativeSize * 1.12f;
        var shadowPosition = operativeCenter - new Vector2(shadowSize * 0.5f, shadowSize * 0.18f);
        handle.DrawTextureRect(
            _shadowTexture,
            UIBox2.FromDimensions(shadowPosition, new Vector2(shadowSize, shadowSize * 0.38f)),
            Color.Black.WithAlpha(alpha * 0.82f));

        var scale = operativeSize / 32f * (0.82f + 0.18f * entrance);
        _spriteSystem.SetColor((displayEntity, displaySprite), Color.White.WithAlpha(alpha * entrance));
        handle.DrawEntity(
            displayEntity,
            operativeCenter,
            new Vector2(scale),
            Angle.Zero,
            overrideDirection: GetDirection(elapsed),
            sprite: displaySprite);

        var frame = UIBox2.FromDimensions(
            operativePosition - new Vector2(10f * uiScale),
            new Vector2(operativeSize + 20f * uiScale));
        handle.DrawRect(frame, Color.Red.WithAlpha(alpha * 0.24f), false);

        var cornerSize = 14f * uiScale;
        var cornerColor = Color.Red.WithAlpha(alpha * 0.58f);
        handle.DrawRect(
            UIBox2.FromDimensions(frame.Left, frame.Top, cornerSize, Math.Max(1f, uiScale)),
            cornerColor);
        handle.DrawRect(
            UIBox2.FromDimensions(frame.Left, frame.Top, Math.Max(1f, uiScale), cornerSize),
            cornerColor);
        handle.DrawRect(
            UIBox2.FromDimensions(frame.Right - cornerSize, frame.Bottom - Math.Max(1f, uiScale), cornerSize, Math.Max(1f, uiScale)),
            cornerColor);
        handle.DrawRect(
            UIBox2.FromDimensions(frame.Right - Math.Max(1f, uiScale), frame.Bottom - cornerSize, Math.Max(1f, uiScale), cornerSize),
            cornerColor);

        var targetY = operativePosition.Y + operativeSize * (0.24f + (elapsed * 0.16f % 0.52f));
        handle.DrawRect(
            UIBox2.FromDimensions(
                operativePosition.X,
                targetY,
                operativeSize,
                Math.Max(1f, uiScale)),
            Color.Red.WithAlpha(alpha * 0.38f));
    }

    private static Direction GetDirection(float elapsed)
    {
        if (elapsed >= Duration - FinalFrontDuration)
            return Direction.South;

        return ((int)(elapsed / 1.35f) % 4) switch
        {
            0 => Direction.South,
            1 => Direction.East,
            2 => Direction.North,
            _ => Direction.West,
        };
    }

    private void DrawProgress(
        DrawingHandleScreen handle,
        UIBox2 bounds,
        float elapsed,
        float alpha,
        float uiScale)
    {
        var progress = Math.Clamp(elapsed / Duration, 0f, 1f);
        var barWidth = bounds.Width * 0.84f;
        var barPosition = new Vector2(
            bounds.Left + bounds.Width * 0.08f,
            bounds.Bottom - bounds.Height * 0.045f);

        handle.DrawRect(
            UIBox2.FromDimensions(barPosition, new Vector2(barWidth, Math.Max(2f, uiScale))),
            Color.Red.WithAlpha(alpha * 0.14f));
        handle.DrawRect(
            UIBox2.FromDimensions(barPosition, new Vector2(barWidth * progress, Math.Max(2f, uiScale))),
            Color.Red.WithAlpha(alpha * 0.72f));
    }

    private void DrawCursor(
        DrawingHandleScreen handle,
        Vector2 position,
        string visibleText,
        float scale,
        float elapsed,
        float alpha)
    {
        if (visibleText.Length == 0)
            return;

        var dimensions = handle.GetDimensions(_font, visibleText, scale);
        var lastLine = visibleText[(visibleText.LastIndexOf('\n') + 1)..];
        var lastLineWidth = handle.GetDimensions(_font, lastLine, scale).X;
        var cursorPosition = position + new Vector2(
            lastLineWidth,
            dimensions.Y - _font.GetLineHeight(scale));
        var cursorAlpha = (MathF.Sin(elapsed * 12f) + 1f) * 0.5f;
        handle.DrawRect(
            UIBox2.FromDimensions(
                cursorPosition,
                new Vector2(Math.Max(2f, scale), _font.GetLineHeight(scale) * 0.8f)),
            Color.Red.WithAlpha(alpha * cursorAlpha));
    }

    private static string RevealText(string text, float characters)
    {
        var visibleCharacters = Math.Clamp((int) characters, 0, text.Length);
        return text[..visibleCharacters];
    }

    private static float EaseOutCubic(float value)
    {
        var inverse = 1f - value;
        return 1f - inverse * inverse * inverse;
    }

    private static float EaseOutBack(float value)
    {
        const float overshoot = 1.70158f;
        var shifted = value - 1f;
        return 1f + shifted * shifted * ((overshoot + 1f) * shifted + overshoot);
    }

    private static string WrapText(
        DrawingHandleScreen handle,
        Font font,
        string text,
        float scale,
        float maxWidth)
    {
        var lines = new List<string>();

        foreach (var paragraph in text.Split('\n'))
        {
            var line = new StringBuilder();

            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = line.Length == 0 ? word : $"{line} {word}";
                if (line.Length > 0 && handle.GetDimensions(font, candidate, scale).X > maxWidth)
                {
                    lines.Add(line.ToString());
                    line.Clear();
                }

                if (line.Length == 0)
                    line.Append(word);
                else
                    line.Append(' ').Append(word);
            }

            if (line.Length > 0)
                lines.Add(line.ToString());
        }

        return string.Join('\n', lines);
    }

    private EntityUid? CreateDisplayEntity()
    {
        var operative = _entity.GetEntity(_operative);
        if (!_entity.TryGetComponent(operative, out SpriteComponent? sourceSprite))
            return null;

        var displayEntity = _entity.Spawn();
        var displaySprite = _entity.AddComponent<SpriteComponent>(displayEntity);
        _spriteSystem.CopySprite((operative, sourceSprite), (displayEntity, displaySprite));
        _spriteSystem.SetOffset((displayEntity, displaySprite), Vector2.Zero);
        return displayEntity;
    }

    protected override void DisposeBehavior()
    {
        base.DisposeBehavior();

        if (_displayEntity is { } displayEntity && _entity.EntityExists(displayEntity))
            _entity.DeleteEntity(displayEntity);
    }
}
