using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using CodeLens.McpServer.Shared.Roslyn;
using CodeLens.McpServer.Shared.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CodeLens.McpServer.Features.CodeExplanation.Models;

namespace CodeLens.McpServer.Features.CodeExplanation
{
    public class CodeExplainerService : ICodeExplainerService
    {
        private readonly IRoslynAnalyzerService _analyzerService;

        public CodeExplainerService(IRoslynAnalyzerService analyzerService)
        {
            _analyzerService = analyzerService ?? throw new ArgumentNullException(nameof(analyzerService));
        }

        public ExplanationResult Explain(string code, string detailLevel = "detailed")
        {
            var result = new ExplanationResult();
            if (string.IsNullOrWhiteSpace(code))
            {
                result.Summary = "No code provided to explain.";
                return result;
            }

            try
            {
                // 1. Line and comment metrics
                var (totalLines, codeLines, commentLines) = _analyzerService.CountLines(code);
                result.Metrics.TotalLines = totalLines;
                result.Metrics.CodeLines = codeLines;
                result.Metrics.CommentLines = commentLines;
                result.Metrics.CommentRatio = totalLines > 0 ? Math.Round((double)commentLines / totalLines, 3) : 0.0;

                // 2. Roslyn AST parsing
                var tree = _analyzerService.ParseCode(code);
                var root = tree.GetRoot();

                // 3. Diagnostics
                result.SyntaxDiagnostics = _analyzerService.GetDiagnostics(tree);

                // 4. Usings
                var usingNodes = _analyzerService.GetUsingDirectives(root);
                foreach (var u in usingNodes)
                {
                    result.Usings.Add(new UsingDirectiveSummary
                    {
                        Name = u.Name?.ToString() ?? string.Empty,
                        IsStatic = u.StaticKeyword.IsKind(SyntaxKind.StaticKeyword),
                        Alias = u.Alias?.Name?.Identifier.Text
                    });
                }

                // 5. Namespaces
                var nsNodes = _analyzerService.GetNamespaces(root);
                foreach (var ns in nsNodes)
                {
                    var nsSummary = new NamespaceSummary
                    {
                        Name = ns.Name.ToString()
                    };

                    // Types declared directly inside this namespace
                    foreach (var member in ns.Members)
                    {
                        if (member is TypeDeclarationSyntax typeDecl)
                        {
                            nsSummary.DeclaredTypes.Add(typeDecl.Identifier.Text);
                        }
                        else if (member is EnumDeclarationSyntax enumDecl)
                        {
                            nsSummary.DeclaredTypes.Add(enumDecl.Identifier.Text);
                        }
                    }

                    result.Namespaces.Add(nsSummary);
                }

                // If deep or detailed levels are requested, extract complete class definitions
                var classNodes = _analyzerService.GetClasses(root);
                foreach (var c in classNodes)
                {
                    var classSummary = new ClassSummary
                    {
                        Name = c.Identifier.Text,
                        AccessModifier = GetAccessModifier(c.Modifiers),
                        IsStatic = c.Modifiers.Any(SyntaxKind.StaticKeyword),
                        IsAbstract = c.Modifiers.Any(SyntaxKind.AbstractKeyword),
                        IsSealed = c.Modifiers.Any(SyntaxKind.SealedKeyword),
                        Description = ExtractDocComment(c),
                        LineCount = c.GetLocation().GetLineSpan().EndLinePosition.Line - c.GetLocation().GetLineSpan().StartLinePosition.Line + 1
                    };

                    // Base classes & interfaces
                    if (c.BaseList != null)
                    {
                        bool first = true;
                        foreach (var baseType in c.BaseList.Types)
                        {
                            var typeStr = baseType.Type.ToString();
                            // Typically, the first item in the base list can be a class, the rest are interfaces (though not strictly guaranteed without semantic model).
                            // A common convention is that interfaces start with 'I'.
                            if (first && !typeStr.StartsWith("I"))
                            {
                                classSummary.BaseClass = typeStr;
                                first = false;
                            }
                            else
                            {
                                classSummary.ImplementedInterfaces.Add(typeStr);
                            }
                        }
                    }

                    // Fields (Only populated in "deep" level)
                    if (detailLevel.Equals("deep", StringComparison.OrdinalIgnoreCase))
                    {
                        var fields = c.Members.OfType<FieldDeclarationSyntax>();
                        foreach (var f in fields)
                        {
                            var typeStr = f.Declaration.Type.ToString();
                            var access = GetAccessModifier(f.Modifiers);
                            var isReadonly = f.Modifiers.Any(SyntaxKind.ReadOnlyKeyword);
                            var isStatic = f.Modifiers.Any(SyntaxKind.StaticKeyword);

                            foreach (var variable in f.Declaration.Variables)
                            {
                                classSummary.Fields.Add(new FieldSummary
                                {
                                    Name = variable.Identifier.Text,
                                    Type = typeStr,
                                    AccessModifier = access,
                                    IsReadOnly = isReadonly,
                                    IsStatic = isStatic
                                });
                            }
                        }
                    }

                    // Properties (Populated in "detailed" and "deep" levels)
                    if (!detailLevel.Equals("summary", StringComparison.OrdinalIgnoreCase))
                    {
                        var props = c.Members.OfType<PropertyDeclarationSyntax>();
                        foreach (var p in props)
                        {
                            classSummary.Properties.Add(new PropertySummary
                            {
                                Name = p.Identifier.Text,
                                Type = p.Type.ToString(),
                                AccessModifier = GetAccessModifier(p.Modifiers),
                                IsStatic = p.Modifiers.Any(SyntaxKind.StaticKeyword),
                                HasGetter = p.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration)) ?? true,
                                HasSetter = p.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration) || a.IsKind(SyntaxKind.InitAccessorDeclaration)) ?? false
                            });
                        }
                    }

                    // Methods
                    var methods = c.Members.OfType<MethodDeclarationSyntax>();
                    foreach (var m in methods)
                    {
                        var methodSummary = new MethodSummary
                        {
                            Name = m.Identifier.Text,
                            ReturnType = m.ReturnType.ToString(),
                            AccessModifier = GetAccessModifier(m.Modifiers),
                            IsStatic = m.Modifiers.Any(SyntaxKind.StaticKeyword),
                            IsVirtual = m.Modifiers.Any(SyntaxKind.VirtualKeyword),
                            IsOverride = m.Modifiers.Any(SyntaxKind.OverrideKeyword),
                            IsAbstract = m.Modifiers.Any(SyntaxKind.AbstractKeyword),
                            CyclomaticComplexity = _analyzerService.CalculateCyclomaticComplexity(m),
                            Description = ExtractDocComment(m),
                            Signature = $"{GetAccessModifier(m.Modifiers)} {(m.Modifiers.Any(SyntaxKind.StaticKeyword) ? "static " : "")}{m.ReturnType} {m.Identifier.Text}{m.ParameterList}"
                        };

                        // Parameters
                        foreach (var param in m.ParameterList.Parameters)
                        {
                            methodSummary.Parameters.Add(new ParameterSummary
                            {
                                Name = param.Identifier.Text,
                                Type = param.Type?.ToString() ?? "var",
                                DefaultValue = param.Default?.Value?.ToString(),
                                Modifiers = string.Join(" ", param.Modifiers.Select(tok => tok.Text))
                            });
                        }

                        classSummary.Methods.Add(methodSummary);
                    }

                    result.Classes.Add(classSummary);
                }

                // Interfaces
                var interfaceNodes = _analyzerService.GetInterfaces(root);
                foreach (var i in interfaceNodes)
                {
                    var intSummary = new InterfaceSummary
                    {
                        Name = i.Identifier.Text,
                        AccessModifier = GetAccessModifier(i.Modifiers),
                        Description = ExtractDocComment(i)
                    };

                    if (i.BaseList != null)
                    {
                        intSummary.BaseInterfaces.AddRange(i.BaseList.Types.Select(t => t.Type.ToString()));
                    }

                    if (!detailLevel.Equals("summary", StringComparison.OrdinalIgnoreCase))
                    {
                        // Properties
                        var props = i.Members.OfType<PropertyDeclarationSyntax>();
                        foreach (var p in props)
                        {
                            intSummary.Properties.Add(new PropertySummary
                            {
                                Name = p.Identifier.Text,
                                Type = p.Type.ToString(),
                                AccessModifier = GetAccessModifier(p.Modifiers),
                                HasGetter = p.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration)) ?? true,
                                HasSetter = p.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration)) ?? false
                            });
                        }

                        // Methods
                        var methods = i.Members.OfType<MethodDeclarationSyntax>();
                        foreach (var m in methods)
                        {
                            intSummary.Methods.Add(new MethodSummary
                            {
                                Name = m.Identifier.Text,
                                ReturnType = m.ReturnType.ToString(),
                                AccessModifier = GetAccessModifier(m.Modifiers),
                                Signature = $"{m.ReturnType} {m.Identifier.Text}{m.ParameterList}",
                                Description = ExtractDocComment(m)
                            });
                        }
                    }

                    result.Interfaces.Add(intSummary);
                }

                // Enums
                var enumNodes = _analyzerService.GetEnums(root);
                foreach (var e in enumNodes)
                {
                    var enumSummary = new EnumSummary
                    {
                        Name = e.Identifier.Text,
                        AccessModifier = GetAccessModifier(e.Modifiers),
                        Description = ExtractDocComment(e)
                    };

                    foreach (var member in e.Members)
                    {
                        enumSummary.Members.Add(member.Identifier.Text);
                    }

                    result.Enums.Add(enumSummary);
                }

                // 6. Natural Language Summary Synthesis
                result.Summary = SynthesizeSummary(result);
            }
            catch (Exception ex)
            {
                result.Summary = $"Analysis failed due to an unexpected error: {ex.Message}";
                result.SyntaxDiagnostics.Add($"[Error] {ex.Message}");
            }

            return result;
        }

        public async Task<ExplanationResult> ExplainFileAsync(string filePath, IPathValidationService pathValidationService, string detailLevel = "detailed")
        {
            if (pathValidationService == null) throw new ArgumentNullException(nameof(pathValidationService));

            if (!pathValidationService.IsPathSafe(filePath, out string resolvedFullPath))
            {
                throw new UnauthorizedAccessException($"Access to path '{filePath}' is denied. The path is outside the authorized workspace boundaries.");
            }

            if (!File.Exists(resolvedFullPath))
            {
                throw new FileNotFoundException($"The requested file could not be found.", resolvedFullPath);
            }

            string code = await File.ReadAllTextAsync(resolvedFullPath);
            var result = Explain(code, detailLevel);
            return result;
        }

        private string GetAccessModifier(SyntaxTokenList modifiers)
        {
            if (modifiers.Any(SyntaxKind.PublicKeyword)) return "public";
            if (modifiers.Any(SyntaxKind.ProtectedKeyword)) return modifiers.Any(SyntaxKind.InternalKeyword) ? "protected internal" : "protected";
            if (modifiers.Any(SyntaxKind.InternalKeyword)) return "internal";
            if (modifiers.Any(SyntaxKind.PrivateKeyword)) return "private";
            return "private";
        }

        private string ExtractDocComment(SyntaxNode node)
        {
            var leadingTrivia = node.GetLeadingTrivia();
            foreach (var trivia in leadingTrivia)
            {
                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                {
                    var fullText = trivia.ToFullString().Trim();
                    // Clean C# XML doc comments
                    var lines = fullText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(line =>
                        {
                            var cleaned = line.Trim();
                            if (cleaned.StartsWith("///")) cleaned = cleaned.Substring(3).Trim();
                            cleaned = cleaned.Replace("<summary>", "").Replace("</summary>", "").Replace("<remarks>", "").Replace("</remarks>", "");
                            return cleaned.Trim();
                        })
                        .Where(line => !string.IsNullOrEmpty(line));

                    return string.Join(" ", lines);
                }
            }
            return string.Empty;
        }

        private string SynthesizeSummary(ExplanationResult res)
        {
            if (res.Classes.Count == 0 && res.Interfaces.Count == 0 && res.Enums.Count == 0)
            {
                return $"The provided code file defines a set of {res.Usings.Count} imports. No classes, interfaces, or enums were detected in this snippet.";
            }

            var typeNames = new List<string>();
            typeNames.AddRange(res.Classes.Select(c => $"class '{c.Name}'"));
            typeNames.AddRange(res.Interfaces.Select(i => $"interface '{i.Name}'"));
            typeNames.AddRange(res.Enums.Select(e => $"enum '{e.Name}'"));

            var typesList = string.Join(", ", typeNames);

            int methodCount = res.Classes.Sum(c => c.Methods.Count) + res.Interfaces.Sum(i => i.Methods.Count);
            int complexitySum = res.Classes.Sum(c => c.Methods.Sum(m => m.CyclomaticComplexity));
            double avgComplexity = methodCount > 0 ? Math.Round((double)complexitySum / methodCount, 2) : 1.0;

            var summaryText = $"This is a C# source file containing {res.Metrics.TotalLines} lines of code (with {res.Metrics.CommentLines} lines of comments, comment ratio: {res.Metrics.CommentRatio:P0}). " +
                $"It declares {typeNames.Count} types: {typesList}. " +
                $"Across these types, it defines {methodCount} methods with an average estimated cyclomatic complexity of {avgComplexity:F1}.";

            if (res.SyntaxDiagnostics.Count > 0)
            {
                summaryText += $" Note: There are {res.SyntaxDiagnostics.Count} syntax diagnostics/warnings detected in the file.";
            }

            return summaryText;
        }
    }
}
