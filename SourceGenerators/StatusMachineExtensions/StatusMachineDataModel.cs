using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

internal class StatusMachineDataModel(INamedTypeSymbol symbol) : MemberDataModel(symbol)
{
    

    protected override string Str() => throw new NotImplementedException();
}
