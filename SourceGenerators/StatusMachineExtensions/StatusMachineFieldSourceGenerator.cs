using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Scriban;
using Godot;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

[Generator]
internal class StatusMachineFieldSourceGenerator : SourceGeneratorForDeclaredFieldWithAttribute<StatusMachineAttribute>
{
    private static Template StatusMachineTemplate => field ??= Template.Parse(Resource.StatusMachineTemplate);

    protected override (string GeneratedCode, DiagnosticDetail Error) GenerateCode(Compilation compilation, SyntaxNode node, IFieldSymbol symbol, AttributeData attribute, AnalyzerConfigOptions options)
    {
        string output = null;
        if (symbol.Type.TypeKind == TypeKind.Enum && symbol.Type is INamedTypeSymbol enumSymbol)
        {
            var model = new StatusMachineFieldDataModel(symbol, node, enumSymbol);
            Log.Debug($"--- MODEL ---\n{model}\n");
            output = StatusMachineTemplate.Render(model, Shared.Utils);
            Log.Debug($"--- OUTPUT ---\n{output}<END>\n");
        }
        return (output, null);
    }
}
