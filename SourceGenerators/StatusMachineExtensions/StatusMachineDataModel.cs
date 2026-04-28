using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

internal class StatusMachineDataModel : MemberDataModel
{

    public string Type { get; }

    public string Name { get; }

    public string Modifiers { get; }

    public string[] EnumMembers { get; }

    public StatusMachineDataModel(IPropertySymbol symbol, SyntaxNode node, INamedTypeSymbol enumTypeSymbol) : base(symbol)
    {
        Type = symbol.Type.ToString();
        Name = symbol.Name;
        Modifiers = $"{((PropertyDeclarationSyntax)node).Modifiers}";
        var @default = symbol.GetDeclaredAccessibility();
        if (enumTypeSymbol.TypeKind == TypeKind.Enum)
        {
            EnumMembers = enumTypeSymbol.GetMembers().OfType<IFieldSymbol>().Where(_ => _.HasConstantValue).Select(_ => _.Name).ToArray();
        }
    }

    static string GetAccessibility(IMethodSymbol accessor, string @default)
    {
        var accessibility = accessor?.GetDeclaredAccessibility();
        return accessibility is null ? null
            : accessibility == @default ? ""
            : $"{accessibility} ";
    }

    protected override string Str()
    {
        return String.Join(", ", Parts());
        IEnumerable<string> Parts()
        {
            yield return $"MemberType: {Type}";
            yield return $"MemberName: {Name}";
            yield return $"Modifiers: {Modifiers}";
            yield return $"EnumMembers: {EnumMembers.Join("|")}";
        }
    }
}

