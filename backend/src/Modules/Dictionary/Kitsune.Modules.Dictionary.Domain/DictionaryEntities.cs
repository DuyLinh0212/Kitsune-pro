using Kitsune.Shared.Domain.Primitives;

namespace Kitsune.Modules.Dictionary.Domain.Entities;

public enum DictionaryCategory
{
    Vocabulary = 1,
    Kanji = 2,
    Grammar = 3
}

public sealed class VocabularyEntry : Entity<int>
{
    private VocabularyEntry() { }

    public int FolderId { get; private set; }
    public int LanguageId { get; private set; }
    public string Word { get; private set; } = string.Empty;
    public string? Pronunciation { get; private set; }
    public string Meaning { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
}

public sealed class KanjiEntry : Entity<int>
{
    private KanjiEntry() { }

    public int? RadicalId { get; private set; }
    public string Character { get; private set; } = string.Empty;
    public string? Onyomi { get; private set; }
    public string? Kunyomi { get; private set; }
    public string AmHanViet { get; private set; } = string.Empty;
    public string Meaning { get; private set; } = string.Empty;
    public int StrokeCount { get; private set; }
    public int? JlptLevel { get; private set; }
}

public sealed class GrammarPointEntry : Entity<long>
{
    private GrammarPointEntry() { }

    public string Title { get; private set; } = string.Empty;
    public string Meaning { get; private set; } = string.Empty;
    public string? Structure { get; private set; }
    public int? JlptLevel { get; private set; }
    public string? Explanation { get; private set; }
}
