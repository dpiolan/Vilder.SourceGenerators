using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotSharp.SourceGenerators.GodotNotifyExtensions;

internal class GodotNotifyDataModel : MemberDataModel
{
    public string Type { get; }
    public string Name { get; }
    public string Modifiers { get; }
    public string GetAccess { get; }
    public string SetAccess { get; }

    public GodotNotifyDataModel(IPropertySymbol symbol, SyntaxNode node)
        : base(symbol)
    {
        Type = symbol.Type.ToString();
        Name = symbol.Name;
        Modifiers = $"{((PropertyDeclarationSyntax)node).Modifiers}";
        var @default = symbol.GetDeclaredAccessibility();
        GetAccess = GetAccessibility(symbol.GetMethod, @default);
        SetAccess = GetAccessibility(symbol.SetMethod, @default);
        static string GetAccessibility(IMethodSymbol accessor, string @default)
        {
            var accessibility = accessor?.GetDeclaredAccessibility();
            return accessibility is null ? null
                : accessibility == @default ? ""
                : $"{accessibility} ";
        }
    }

    protected override string Str()
    {
        return string.Join(", ", Parts());

        IEnumerable<string> Parts()
        {
            yield return $"MemberType: {Type}";
            yield return $"MemberName: {Name}";
            yield return $"Modifiers: {Modifiers} ({string.Join("/", GetSet())})";

            IEnumerable<string> GetSet()
            {
                if (GetAccess is not null) yield return $"{GetAccess}get";
                if (SetAccess is not null) yield return $"{SetAccess}set";
            }
        }
    }
}
