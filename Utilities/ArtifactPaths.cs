namespace PlaywrightCSharpFramework.Utilities;

public static class ArtifactPaths
{
    private static readonly string Root =
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "artifacts");

    public static string Screenshots =>
        Ensure(Path.Combine(Root, "screenshots"));

    public static string Traces =>
        Ensure(Path.Combine(Root, "traces"));

    public static string Videos =>
        Ensure(Path.Combine(Root, "videos"));

    public static string Logs =>
        Ensure(Path.Combine(Root, "logs"));

    public static string AllureResults =>
        Ensure(Path.Combine(Root, "allure-results"));

    public static string Extent =>
        Ensure(Path.Combine(Root, "extent"));

    private static string Ensure(string path)
    {
        Directory.CreateDirectory(path);
        return path;
    }
}