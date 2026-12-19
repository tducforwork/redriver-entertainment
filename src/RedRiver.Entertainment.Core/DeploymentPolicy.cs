namespace RedRiver.Entertainment.Core;

public static class DeploymentPolicy
{
    public static bool PreventIndexing(string environmentName) =>
        !string.Equals(environmentName, "Production", StringComparison.OrdinalIgnoreCase);
}
