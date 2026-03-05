using System;
using GodotSharp.SourceGenerators.GodotNotifyExtensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

[Generator]
internal class StatusMachineSourceGenerator : SourceGeneratorForDeclaredPropertyWithAttribute<StatusMachineAttribute>
{

    
    protected override (string GeneratedCode, DiagnosticDetail Error) GenerateCode(Compilation compilation, SyntaxNode node, IPropertySymbol symbol, AttributeData attribute, AnalyzerConfigOptions options)
    {
        
        return (null, null);
    }
}
