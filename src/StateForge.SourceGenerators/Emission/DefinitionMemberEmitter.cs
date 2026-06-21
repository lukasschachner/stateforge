using System.Text;

namespace StateForge.SourceGenerators.Emission;

public static class DefinitionMemberEmitter
{
    private static readonly string[] LineSeparators = ["\r\n", "\n"];

    public static string EmitMembers(string stateTypeName, string eventTypeName, string createBody, string indent)
    {
        var definitionType = "global::StateForge.Core.Definitions.StateMachineDefinition<" + stateTypeName +
                             ", " + eventTypeName + ">";
        var sb = new StringBuilder();

        sb.Append(indent).Append("private static readonly global::System.Lazy<").Append(definitionType)
            .Append("> __generatedDefinition = new global::System.Lazy<").Append(definitionType)
            .AppendLine(">(() => CreateDefinition());");
        sb.AppendLine();
        sb.Append(indent).Append("public static ").Append(definitionType)
            .AppendLine(" Definition => __generatedDefinition.Value;");
        sb.AppendLine();
        sb.Append(indent).Append("public static ").Append(definitionType).AppendLine(" CreateDefinition()");
        sb.Append(indent).AppendLine("{");
        foreach (var line in createBody.Split(LineSeparators, StringSplitOptions.None))
        {
            if (line.Length == 0) continue;

            sb.Append(indent).Append("    ").AppendLine(line);
        }

        sb.Append(indent).AppendLine("}");
        return sb.ToString();
    }
}