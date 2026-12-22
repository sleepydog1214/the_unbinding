using System;
using System.Globalization;

namespace TheUnbinding.Core;

/// <summary>
/// Parses the Chapter 1 headless verify environment variables.
/// Normal play ignores these values.
/// </summary>
public static class VerifyOptions
{
    public const double DefaultTimeoutSeconds = 300.0;
    public const int DefaultScene1Choice = 1;
    public const string DefaultRoute = "trolley";
    public const string DrawbridgeRoute = "drawbridge";
    public const int DefaultScene4Choice = 0;
    public const int DefaultScene5Flavour = 0;
    public const int SuccessExitCode = 0;
    public const int MissingBeatExitCode = 1;
    public const int TimeoutExitCode = 2;

    public static bool IsEnabled(Func<string, string?> getEnv)
    {
        for (var scene = 1; scene <= 5; scene++)
        {
            if (IsSceneRequested(getEnv, scene))
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsSceneRequested(Func<string, string?> getEnv, int scene)
    {
        return getEnv($"UNBINDING_VERIFY_SCENE{scene}") == "1";
    }

    /// <summary>
    /// True when a later scene verify flag is set, so this scene should keep playing
    /// instead of quitting after its own last beat.
    /// </summary>
    public static bool ContinuesPast(Func<string, string?> getEnv, int scene)
    {
        for (var next = scene + 1; next <= 5; next++)
        {
            if (IsSceneRequested(getEnv, next))
            {
                return true;
            }
        }

        return false;
    }

    public static int ParseScene1Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultScene1Choice, 0, 2);
    }

    public static string ParseRoute(string? raw)
    {
        if (string.Equals(raw, DrawbridgeRoute, StringComparison.Ordinal))
        {
            return DrawbridgeRoute;
        }

        if (string.IsNullOrWhiteSpace(raw))
        {
            return DefaultRoute;
        }

        return raw.Trim();
    }

    public static bool IsDrawbridgeRoute(string? route)
    {
        return string.Equals(route, DrawbridgeRoute, StringComparison.Ordinal);
    }

    public static int ParseScene4Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultScene4Choice, 0, 1);
    }

    public static int ParseScene5Flavour(string? raw)
    {
        return ParseClampedInt(raw, DefaultScene5Flavour, 0, 1);
    }

    public static double ParseTimeoutSeconds(string? raw)
    {
        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var custom)
            && custom > 0.0)
        {
            return custom;
        }

        return DefaultTimeoutSeconds;
    }

    private static int ParseClampedInt(string? raw, int fallback, int min, int max)
    {
        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            return Math.Clamp(value, min, max);
        }

        return fallback;
    }
}
