namespace Messerli.ChangeCase;

public static partial class StringCaseExtensions
{
    private readonly struct SplitResult(int nextStartIndex, string result)
    {
        public string Result { get; } = result.ToLower();

        public int NextStartIndex { get; } = nextStartIndex;
    }
}
