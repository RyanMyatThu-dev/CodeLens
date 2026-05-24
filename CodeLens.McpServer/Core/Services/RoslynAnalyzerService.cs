using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using CodeLens.McpServer.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CodeLens.McpServer.Core.Services
{
    public class RoslynAnalyzerService : IRoslynAnalyzerService
    {
        public SyntaxTree ParseCode(string code)
        {
            return CSharpSyntaxTree.ParseText(code ?? string.Empty);
        }

        public List<string> GetDiagnostics(SyntaxTree tree)
        {
            if (tree == null) return new List<string>();

            return tree.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error || d.Severity == DiagnosticSeverity.Warning)
                .Select(d => $"[{d.Severity}] Line {d.Location.GetLineSpan().StartLinePosition.Line + 1}: {d.GetMessage()}")
                .ToList();
        }

        public IEnumerable<UsingDirectiveSyntax> GetUsingDirectives(SyntaxNode root)
        {
            if (root == null) return Enumerable.Empty<UsingDirectiveSyntax>();
            return root.DescendantNodes().OfType<UsingDirectiveSyntax>();
        }

        public IEnumerable<BaseNamespaceDeclarationSyntax> GetNamespaces(SyntaxNode root)
        {
            if (root == null) return Enumerable.Empty<BaseNamespaceDeclarationSyntax>();
            return root.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>();
        }

        public IEnumerable<ClassDeclarationSyntax> GetClasses(SyntaxNode root)
        {
            if (root == null) return Enumerable.Empty<ClassDeclarationSyntax>();
            return root.DescendantNodes().OfType<ClassDeclarationSyntax>();
        }

        public IEnumerable<InterfaceDeclarationSyntax> GetInterfaces(SyntaxNode root)
        {
            if (root == null) return Enumerable.Empty<InterfaceDeclarationSyntax>();
            return root.DescendantNodes().OfType<InterfaceDeclarationSyntax>();
        }

        public IEnumerable<EnumDeclarationSyntax> GetEnums(SyntaxNode root)
        {
            if (root == null) return Enumerable.Empty<EnumDeclarationSyntax>();
            return root.DescendantNodes().OfType<EnumDeclarationSyntax>();
        }

        public int CalculateCyclomaticComplexity(MethodDeclarationSyntax methodNode)
        {
            if (methodNode == null || methodNode.Body == null && methodNode.ExpressionBody == null)
            {
                return 1;
            }

            int complexity = 1;

            // Define node types that represent decision/branching points
            var decisionNodes = methodNode.DescendantNodes().Where(node =>
                node is IfStatementSyntax ||
                node is WhileStatementSyntax ||
                node is DoStatementSyntax ||
                node is ForStatementSyntax ||
                node is ForEachStatementSyntax ||
                node is SwitchSectionSyntax ||
                node is CatchClauseSyntax ||
                node is ConditionalExpressionSyntax); // Ternary ?:

            complexity += decisionNodes.Count();

            // Count logical AND / OR operators (&&, ||) and null-coalescing operator (??) in expressions
            var logicalOperators = methodNode.DescendantNodes().OfType<BinaryExpressionSyntax>()
                .Where(binExpr => 
                    binExpr.IsKind(SyntaxKind.LogicalAndExpression) || 
                    binExpr.IsKind(SyntaxKind.LogicalOrExpression) ||
                    binExpr.IsKind(SyntaxKind.CoalesceExpression)); // ??

            complexity += logicalOperators.Count();

            return complexity;
        }

        public (int total, int code, int comment) CountLines(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return (0, 0, 0);
            }

            var lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            int total = lines.Length;
            int codeCount = 0;
            int commentCount = 0;

            bool inBlockComment = false;

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();

                if (string.IsNullOrEmpty(line))
                {
                    continue; // Empty lines don't count towards code or comment
                }

                if (inBlockComment)
                {
                    commentCount++;
                    if (line.Contains("*/"))
                    {
                        inBlockComment = false;
                    }
                    continue;
                }

                // Check for block comment start
                if (line.StartsWith("/*"))
                {
                    commentCount++;
                    if (!line.Contains("*/"))
                    {
                        inBlockComment = true;
                    }
                    continue;
                }

                // Check for single-line comments
                if (line.StartsWith("//"))
                {
                    commentCount++;
                    continue;
                }

                // It's a code line, but let's check if it also contains inline comments
                codeCount++;

                // If code line contains a comment, we can optionally increment comment count
                if (line.Contains("//"))
                {
                    // Basic heuristic: check if // isn't in a string literal
                    // For simplicity, we just count the line as code.
                }
            }

            return (total, codeCount, commentCount);
        }
    }
}
