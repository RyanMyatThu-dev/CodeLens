using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation
{
    public class ExplanationResult
    {
        public string Summary { get; set; } = string.Empty;
        public string Language { get; set; } = "C#";
        public List<NamespaceSummary> Namespaces { get; set; } = new();
        public List<UsingDirectiveSummary> Usings { get; set; } = new();
        public List<ClassSummary> Classes { get; set; } = new();
        public List<InterfaceSummary> Interfaces { get; set; } = new();
        public List<EnumSummary> Enums { get; set; } = new();
        public CodeMetricsSummary Metrics { get; set; } = new();
        public List<string> SyntaxDiagnostics { get; set; } = new();
    }

    public class NamespaceSummary
    {
        public string Name { get; set; } = string.Empty;
        public List<string> DeclaredTypes { get; set; } = new();
    }

    public class UsingDirectiveSummary
    {
        public string Name { get; set; } = string.Empty;
        public bool IsStatic { get; set; }
        public string? Alias { get; set; }
    }

    public class ClassSummary
    {
        public string Name { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public string? BaseClass { get; set; }
        public List<string> ImplementedInterfaces { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public List<FieldSummary> Fields { get; set; } = new();
        public List<PropertySummary> Properties { get; set; } = new();
        public List<MethodSummary> Methods { get; set; } = new();
        public bool IsStatic { get; set; }
        public bool IsAbstract { get; set; }
        public bool IsSealed { get; set; }
        public int LineCount { get; set; }
    }

    public class InterfaceSummary
    {
        public string Name { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public List<string> BaseInterfaces { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public List<PropertySummary> Properties { get; set; } = new();
        public List<MethodSummary> Methods { get; set; } = new();
    }

    public class EnumSummary
    {
        public string Name { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public string Description { get; set; } = string.Empty;
        public List<string> Members { get; set; } = new();
    }

    public class FieldSummary
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public bool IsReadOnly { get; set; }
        public bool IsStatic { get; set; }
    }

    public class PropertySummary
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "public";
        public bool HasGetter { get; set; }
        public bool HasSetter { get; set; }
        public bool IsStatic { get; set; }
    }

    public class MethodSummary
    {
        public string Name { get; set; } = string.Empty;
        public string ReturnType { get; set; } = "void";
        public string AccessModifier { get; set; } = "private";
        public string Signature { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<ParameterSummary> Parameters { get; set; } = new();
        public List<string> ExceptionsThrown { get; set; } = new();
        public bool IsStatic { get; set; }
        public bool IsVirtual { get; set; }
        public bool IsOverride { get; set; }
        public bool IsAbstract { get; set; }
        public int CyclomaticComplexity { get; set; }
    }

    public class ParameterSummary
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? DefaultValue { get; set; }
        public string Modifiers { get; set; } = string.Empty;
    }

    public class CodeMetricsSummary
    {
        public int TotalLines { get; set; }
        public int CodeLines { get; set; }
        public int CommentLines { get; set; }
        public double CommentRatio { get; set; }
    }
}
