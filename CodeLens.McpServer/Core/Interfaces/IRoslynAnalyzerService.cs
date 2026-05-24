using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;

namespace CodeLens.McpServer.Core.Interfaces
{
    public interface IRoslynAnalyzerService
    {
        /// <summary>
        /// Parses a C# code string into a SyntaxTree.
        /// </summary>
        SyntaxTree ParseCode(string code);

        /// <summary>
        /// Extracts compilation/syntax diagnostics (errors, warnings) from the tree.
        /// </summary>
        List<string> GetDiagnostics(SyntaxTree tree);

        /// <summary>
        /// Extracts all using directive nodes from the tree root.
        /// </summary>
        IEnumerable<UsingDirectiveSyntax> GetUsingDirectives(SyntaxNode root);

        /// <summary>
        /// Extracts all namespace declaration nodes from the tree root.
        /// </summary>
        IEnumerable<BaseNamespaceDeclarationSyntax> GetNamespaces(SyntaxNode root);

        /// <summary>
        /// Extracts all class declaration nodes from the tree root.
        /// </summary>
        IEnumerable<ClassDeclarationSyntax> GetClasses(SyntaxNode root);

        /// <summary>
        /// Extracts all interface declaration nodes from the tree root.
        /// </summary>
        IEnumerable<InterfaceDeclarationSyntax> GetInterfaces(SyntaxNode root);

        /// <summary>
        /// Extracts all enum declaration nodes from the tree root.
        /// </summary>
        IEnumerable<EnumDeclarationSyntax> GetEnums(SyntaxNode root);

        /// <summary>
        /// Calculates cyclomatic complexity for a given method declaration node.
        /// </summary>
        int CalculateCyclomaticComplexity(MethodDeclarationSyntax methodNode);

        /// <summary>
        /// Counts lines (total, code-only, comment-only) in the code.
        /// </summary>
        (int total, int code, int comment) CountLines(string code);
    }
}
