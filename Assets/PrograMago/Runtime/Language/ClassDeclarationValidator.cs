using System;
using System.Collections.Generic;
using PrograMago.Domain;

namespace PrograMago.Language
{
    public sealed class ClassDeclarationValidator
    {
        private static readonly TokenKind[] ExpectedKinds =
        {
            TokenKind.PublicKeyword,
            TokenKind.ClassKeyword,
            TokenKind.Identifier,
            TokenKind.LeftBrace,
            TokenKind.RightBrace
        };

        public ClassDeclarationValidationResult Validate(
            IReadOnlyList<Token> tokens,
            ExerciseDefinition exercise)
        {
            if (tokens == null)
            {
                throw new ArgumentNullException(nameof(tokens));
            }

            if (exercise == null)
            {
                throw new ArgumentNullException(nameof(exercise));
            }

            string[] expectedMessages =
            {
                "Comece a classe com 'public'.",
                "Falta 'class' depois de 'public'.",
                "Informe o nome da classe depois de 'class'.",
                "Falta '{' para abrir a classe.",
                "Falta '}' para fechar a classe."
            };
            for (int index = 0; index < ExpectedKinds.Length; index++)
            {
                if (index >= tokens.Count || tokens[index].Kind != ExpectedKinds[index])
                {
                    SourcePosition position = index < tokens.Count ? tokens[index].Position
                        : tokens.Count == 0 ? new SourcePosition(0, 1, 1)
                        : new SourcePosition(tokens[tokens.Count - 1].Position.Offset + tokens[tokens.Count - 1].Lexeme.Length,
                            tokens[tokens.Count - 1].Position.Line,
                            tokens[tokens.Count - 1].Position.Column + tokens[tokens.Count - 1].Lexeme.Length);
                    return ClassDeclarationValidationResult.Failure(new Diagnostic(
                        "SYN001",
                        position,
                        index == 4 && index < tokens.Count
                            ? "Nesta fase, deixe o corpo da classe vazio." : expectedMessages[index]));
                }
            }

            if (tokens.Count > ExpectedKinds.Length)
                return ClassDeclarationValidationResult.Failure(new Diagnostic(
                    "SYN001", tokens[ExpectedKinds.Length].Position,
                    "Remova o conteúdo após a classe nesta fase."));

            Token className = tokens[2];
            if (!string.Equals(className.Lexeme, exercise.ExpectedClassName, StringComparison.Ordinal))
            {
                return ClassDeclarationValidationResult.Failure(new Diagnostic(
                    "CLASS001",
                    className.Position,
                    exercise.ExpectedClassName));
            }

            return ClassDeclarationValidationResult.Success(
                new ValidatedClassDeclaration(className.Lexeme));
        }

    }
}
