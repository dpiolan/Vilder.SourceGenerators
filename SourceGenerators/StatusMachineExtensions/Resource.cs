using System;
using System.Reflection;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

public static class Resource
{
    private const string statusMachineTemplate = "GodotSharp.SourceGenerators.StatusMachineExtensions.StatusMachineTemplate.sbncs";

    private const string statusMachineFieldTemplate = "GodotSharp.SourceGenerators.StatusMachineExtensions.StatusMachineFieldTemplate.sbncs";

    public static readonly string StatusMachineTemplate = Assembly.GetExecutingAssembly().GetEmbeddedResource(statusMachineTemplate);

    public static readonly string StatusMachineFieldTemplate = Assembly.GetExecutingAssembly().GetEmbeddedResource(statusMachineFieldTemplate);
}
