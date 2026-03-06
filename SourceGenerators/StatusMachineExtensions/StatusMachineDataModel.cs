using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotSharp.SourceGenerators.StatusMachineExtensions;

internal class StatusMachineDataModel : MemberDataModel
{

    public string Type { get; }

    public string Name { get; }

    public string Field { get; }

    public string Modifiers { get; }

    public string GetAccess { get; }

    public string SetAccess { get; }

    public string[] EnumMembers { get; }

    public string DefaultValue { get; }

    public StatusMachineDataModel(IPropertySymbol symbol, SyntaxNode node, INamedTypeSymbol enumTypeSymbol) : base(symbol)
    {
        Type = symbol.Type.ToString();
        Name = symbol.Name;
        Field = $"{char.ToLower(Name[0])}{Name[1..]}";
        Modifiers = $"{((PropertyDeclarationSyntax)node).Modifiers}";
        var @default = symbol.GetDeclaredAccessibility();
        GetAccess = GetAccessibility(symbol.GetMethod, @default);
        SetAccess = GetAccessibility(symbol.SetMethod, @default);
        if (enumTypeSymbol.TypeKind == TypeKind.Enum)
        {
            EnumMembers = enumTypeSymbol.GetMembers().OfType<IFieldSymbol>().Where(_ => _.HasConstantValue && _.IsStatic && _.IsReadOnly).Select(_ => _.Name).ToArray();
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
            yield return $"FieldName: {Field}";
            yield return $"Modifiers: {Modifiers} ({string.Join("/", GetSet())})";
            yield return $"EnumMembers: {EnumMembers.Join("|")}";
        }
        IEnumerable<string> GetSet()
        {
            if (GetAccess is not null) yield return $"{GetAccess}get";
            if (SetAccess is not null) yield return $"{SetAccess}set";
        }
    }
}

