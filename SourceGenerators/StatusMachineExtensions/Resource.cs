using System;
using System.Reflection;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

public static class Resource
{
    private const string statusMachineTemplate = "GodotSharp.SourceGenerators.StatusMachineExtensions.";
    public static readonly string StatusMachineTemplate = Assembly.GetExecutingAssembly().GetEmbeddedResource(statusMachineTemplate);
}
