using Kitsune.Domain.Enums;

namespace Kitsune.Domain.Modules.Learning;

public static class KnowledgeSkillClassifier
{
    public const int MinimumAttemptsForClassification = 3;

    public static KnowledgeNodeStatus ClassifyNodeMastery(int attempts, int scorePercentage)
    {
        if (attempts < MinimumAttemptsForClassification)
        {
            return KnowledgeNodeStatus.Learning;
        }

        return scorePercentage switch
        {
            < 60 => KnowledgeNodeStatus.Weak,
            < 80 => KnowledgeNodeStatus.Growing,
            _ => KnowledgeNodeStatus.Strong
        };
    }
}
