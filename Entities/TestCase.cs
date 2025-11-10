namespace Dashboard.Entities
{
    public class TestCase
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public required TestResult TestResult { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public enum TestResult
    {
        Pass,
        Fail,
        Skip
    }
}
